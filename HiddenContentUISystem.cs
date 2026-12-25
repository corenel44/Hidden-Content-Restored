using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace hiddencontent
{
    public class HiddenContentUISystem : ModSystem
    {
        private UserInterface _userInterface;
        private HiddenContentUIState _uiState;
        private GameTime _lastUpdateUiGameTime;

        public override void Load()
        {
            if (Main.dedServ) return;

            _uiState = new HiddenContentUIState();
            _uiState.Activate();
            _userInterface = new UserInterface();
            _userInterface.SetState(_uiState);
        }

        public override void Unload()
        {
            _uiState = null;
            _userInterface = null;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            _lastUpdateUiGameTime = gameTime;
            if (Main.playerInventory && ModContent.GetInstance<HiddenContentConfig>().ShowModMenu && _userInterface?.CurrentState != null)
            {
                _userInterface.Update(gameTime);
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int inventoryIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
            if (inventoryIndex != -1)
            {
                layers.Insert(inventoryIndex + 1, new LegacyGameInterfaceLayer(
                    "hiddencontent: UI",
                    delegate
                    {
                        if (Main.playerInventory && ModContent.GetInstance<HiddenContentConfig>().ShowModMenu && _lastUpdateUiGameTime != null && _userInterface?.CurrentState != null)
                        {
                            _userInterface.Draw(Main.spriteBatch, _lastUpdateUiGameTime);
                        }
                        return true;
                    },
                    InterfaceScaleType.UI)
                );
            }
        }
    }

    internal static class PixelUIHelper
    {
        /// <summary>
        /// Рисует пиксельную плашку со скруглёнными углами (шаг 2px) и лёгким верхним бликом в стиле Terraria.
        /// </summary>
        public static void DrawPixelPlaque(SpriteBatch spriteBatch, Rectangle rect, Color bgColor, Color borderColor, Color topHighlight)
        {
            Texture2D px = TextureAssets.MagicPixel.Value;
            int x = rect.X;
            int y = rect.Y;
            int w = rect.Width;
            int h = rect.Height;

            if (w < 8 || h < 8) return;

            // Внешняя рамка (скругление 2px: углы 2x2 срезаны)
            spriteBatch.Draw(px, new Rectangle(x + 2, y, w - 4, 2), borderColor);             // верх
            spriteBatch.Draw(px, new Rectangle(x + 2, y + h - 2, w - 4, 2), borderColor);     // низ
            spriteBatch.Draw(px, new Rectangle(x, y + 2, 2, h - 4), borderColor);             // лево
            spriteBatch.Draw(px, new Rectangle(x + w - 2, y + 2, 2, h - 4), borderColor);     // право

            // Внутренние пиксели скругления (делают угол мягче в 2px-сетке)
            spriteBatch.Draw(px, new Rectangle(x + 2, y + 2, 2, 2), borderColor);
            spriteBatch.Draw(px, new Rectangle(x + w - 4, y + 2, 2, 2), borderColor);
            spriteBatch.Draw(px, new Rectangle(x + 2, y + h - 4, 2, 2), borderColor);
            spriteBatch.Draw(px, new Rectangle(x + w - 4, y + h - 4, 2, 2), borderColor);

            // Основная заливка внутри рамки
            spriteBatch.Draw(px, new Rectangle(x + 4, y + 2, w - 8, h - 4), bgColor);
            spriteBatch.Draw(px, new Rectangle(x + 2, y + 4, 2, h - 8), bgColor);
            spriteBatch.Draw(px, new Rectangle(x + w - 4, y + 4, 2, h - 8), bgColor);

            // Верхний пиксельный блик (эффект объёмной плашки)
            if (topHighlight.A > 0)
            {
                spriteBatch.Draw(px, new Rectangle(x + 4, y + 2, w - 8, 2), topHighlight);
            }
        }
    }

    public class HiddenContentUIState : UIState
    {
        private UIPanel _panel;
        private UIText _headerTitle;
        private UIElement _toggleButton;
        private UIElement _tabsContainer;
        private UIElement _gridContainer;
        private UIText _emptyLabel;
        private readonly List<CategoryTabButton> _tabButtons = new();
        private readonly List<HiddenItemSlot> _slots = new();

        private HiddenItemCategory _activeCategory = HiddenItemCategory.Unobtainable;

        private bool _isCollapsed;
        private float _animProgress = 1f;

        private int _scrollRowOffset;
        private int _totalRows;

        private const int Columns = 8;
        private const int VisibleRows = 3;
        private const float SlotSize = 44f;
        private const float SlotGap = 4f;

        private const float ExpandedHeight = 224f;
        private const float CollapsedHeight = 36f;

        public override void OnInitialize()
        {
            _panel = new UIPanel();
            _panel.SetPadding(10);
            _panel.Left.Set(600f, 0f);
            _panel.Top.Set(20f, 0f);
            _panel.Width.Set(414f, 0f);
            _panel.Height.Set(ExpandedHeight, 0f);
            _panel.OverflowHidden = true;
            _panel.BackgroundColor = new Color(33, 43, 79, 225);
            _panel.BorderColor = new Color(18, 22, 42, 240);

            _panel.OnScrollWheel += (evt, element) =>
            {
                if (_isCollapsed || _totalRows <= VisibleRows) return;

                int maxOffset = Math.Max(0, _totalRows - VisibleRows);
                int delta = evt.ScrollWheelValue > 0 ? -1 : 1;
                int next = Math.Clamp(_scrollRowOffset + delta, 0, maxOffset);
                if (next != _scrollRowOffset)
                {
                    _scrollRowOffset = next;
                    UpdateSlotPositions();
                    SoundEngine.PlaySound(SoundID.MenuTick);
                }
            };

            // Шапка (локализованная)
            _headerTitle = new UIText(Language.GetText("Mods.hiddencontent.UI.Title"), 0.78f);
            _headerTitle.Left.Set(2f, 0f);
            _headerTitle.Top.Set(1f, 0f);
            _panel.Append(_headerTitle);

            // Кнопка сворачивания - пиксельная скруглённая кнопка с шевроном
            _toggleButton = new UIElement();
            _toggleButton.Width.Set(22f, 0f);
            _toggleButton.Height.Set(22f, 0f);
            _toggleButton.HAlign = 1f;
            _toggleButton.Top.Set(-3f, 0f);

            _toggleButton.OnLeftClick += (evt, element) =>
            {
                _isCollapsed = !_isCollapsed;
                SoundEngine.PlaySound(SoundID.MenuTick);
            };
            _panel.Append(_toggleButton);

            // Панель вкладок категорий
            _tabsContainer = new UIElement();
            _tabsContainer.Left.Set(0f, 0f);
            _tabsContainer.Top.Set(25f, 0f);
            _tabsContainer.Width.Set(394f, 0f);
            _tabsContainer.Height.Set(24f, 0f);
            _panel.Append(_tabsContainer);

            AddCategoryTab(HiddenItemCategory.Unobtainable, "Mods.hiddencontent.UI.Categories.Unobtainable", 0);
            AddCategoryTab(HiddenItemCategory.Unimplemented, "Mods.hiddencontent.UI.Categories.Unimplemented", 1);
            AddCategoryTab(HiddenItemCategory.Removed, "Mods.hiddencontent.UI.Categories.Removed", 2);

            // Область сетки с обрезкой выходящих за пределы рядов
            _gridContainer = new UIElement();
            _gridContainer.Left.Set(0f, 0f);
            _gridContainer.Top.Set(55f, 0f);
            _gridContainer.Width.Set(Columns * (SlotSize + SlotGap), 0f);
            _gridContainer.Height.Set(VisibleRows * (SlotSize + SlotGap), 0f);
            _gridContainer.OverflowHidden = true;
            _panel.Append(_gridContainer);

            // Текст для пустой категории
            _emptyLabel = new UIText(Language.GetText("Mods.hiddencontent.UI.EmptyCategory"), 0.78f);
            _emptyLabel.HAlign = 0.5f;
            _emptyLabel.VAlign = 0.5f;
            _emptyLabel.TextColor = new Color(180, 195, 230);

            RebuildGridForCategory(_activeCategory);

            Append(_panel);
            Recalculate();
        }

        private void AddCategoryTab(HiddenItemCategory category, string localizationKey, int index)
        {
            const float tabWidth = 128f;
            const float tabGap = 5f;

            var tab = new CategoryTabButton(category, Language.GetText(localizationKey));
            tab.Left.Set(index * (tabWidth + tabGap), 0f);
            tab.Top.Set(0f, 0f);
            tab.Width.Set(tabWidth, 0f);
            tab.Height.Set(24f, 0f);
            tab.IsActive = category == _activeCategory;

            tab.OnLeftClick += (evt, element) =>
            {
                if (_activeCategory == category) return;
                _activeCategory = category;
                UpdateTabStates();
                RebuildGridForCategory(_activeCategory);
                SoundEngine.PlaySound(SoundID.MenuTick);
            };

            _tabButtons.Add(tab);
            _tabsContainer.Append(tab);
        }

        private void UpdateTabStates()
        {
            foreach (var tab in _tabButtons)
            {
                tab.IsActive = tab.Category == _activeCategory;
            }
        }

        private void RebuildGridForCategory(HiddenItemCategory category)
        {
            _gridContainer.RemoveAllChildren();
            _slots.Clear();
            _scrollRowOffset = 0;

            int[] ids = HiddenItemsSystem.GetItemsByCategory(category);
            _totalRows = (int)Math.Ceiling(ids.Length / (float)Columns);

            if (ids.Length == 0)
            {
                _gridContainer.Append(_emptyLabel);
                _gridContainer.Recalculate();
                return;
            }

            for (int i = 0; i < ids.Length; i++)
            {
                var slot = new HiddenItemSlot(ids[i]);
                _slots.Add(slot);
                _gridContainer.Append(slot);
            }

            UpdateSlotPositions();
        }

        private void UpdateSlotPositions()
        {
            for (int i = 0; i < _slots.Count; i++)
            {
                int col = i % Columns;
                int row = i / Columns - _scrollRowOffset;

                _slots[i].Left.Set(col * (SlotSize + SlotGap), 0f);
                _slots[i].Top.Set(row * (SlotSize + SlotGap), 0f);
                _slots[i].IsVisibleRow = row >= 0 && row < VisibleRows;
            }
            _gridContainer.Recalculate();
        }

        public override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float target = _isCollapsed ? 0f : 1f;
            float speed = 10f;

            float prevProgress = _animProgress;
            _animProgress = MathHelper.Lerp(_animProgress, target, Math.Clamp(dt * speed, 0f, 1f));
            if (Math.Abs(_animProgress - target) < 0.002f)
                _animProgress = target;

            if (Math.Abs(_animProgress - prevProgress) > 0.0001f)
            {
                float eased = 1f - (1f - _animProgress) * (1f - _animProgress);
                float currentHeight = MathHelper.Lerp(CollapsedHeight, ExpandedHeight, eased);
                _panel.Height.Set(currentHeight, 0f);
                Recalculate();
            }

            if (!_isCollapsed || _animProgress > 0.05f)
                base.Update(gameTime);
            else
                _toggleButton.Update(gameTime);

            if (_panel.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);

            Texture2D px = TextureAssets.MagicPixel.Value;

            // Полоса прокрутки справа от сетки, если рядов больше 3
            if (!_isCollapsed && _animProgress > 0.85f && _totalRows > VisibleRows)
            {
                CalculatedStyle gridDims = _gridContainer.GetDimensions();
                int trackX = (int)(gridDims.X + gridDims.Width + 4f);
                int trackY = (int)gridDims.Y + 2;
                int trackW = 4;
                int trackH = (int)gridDims.Height - 6;

                spriteBatch.Draw(px, new Rectangle(trackX, trackY, trackW, trackH), new Color(18, 22, 42, 200));

                float visibleRatio = VisibleRows / (float)_totalRows;
                int thumbH = Math.Max(16, (int)(trackH * visibleRatio));
                int maxOffset = _totalRows - VisibleRows;
                float scrollRatio = maxOffset > 0 ? _scrollRowOffset / (float)maxOffset : 0f;
                int thumbY = trackY + (int)((trackH - thumbH) * scrollRatio);

                spriteBatch.Draw(px, new Rectangle(trackX, thumbY, trackW, thumbH), new Color(110, 165, 245, 230));
            }

            // Кнопка сворачивания - пиксельная скруглённая плашка
            CalculatedStyle btnDims = _toggleButton.GetDimensions();
            bool hovered = _toggleButton.ContainsPoint(Main.MouseScreen);

            Rectangle btnRect = new((int)btnDims.X, (int)btnDims.Y, 22, 22);
            Color bgCol = hovered ? new Color(72, 95, 160, 225) : new Color(40, 52, 92, 200);
            Color borderCol = hovered ? new Color(135, 198, 255, 235) : new Color(18, 22, 42, 235);
            Color highlightCol = hovered ? Color.White * 0.12f : Color.White * 0.06f;

            PixelUIHelper.DrawPixelPlaque(spriteBatch, btnRect, bgCol, borderCol, highlightCol);

            int cx = (int)(btnDims.X + btnDims.Width / 2f);
            int cy = (int)(btnDims.Y + btnDims.Height / 2f);
            Color iconCol = hovered ? Color.White : new Color(205, 220, 255);

            bool pointingUp = !_isCollapsed;
            int dir = pointingUp ? 1 : -1;
            int startY = pointingUp ? cy - 2 : cy + 2;

            spriteBatch.Draw(px, new Rectangle(cx - 1, startY, 2, 2), iconCol);
            spriteBatch.Draw(px, new Rectangle(cx - 3, startY + 2 * dir, 2, 2), iconCol);
            spriteBatch.Draw(px, new Rectangle(cx + 1, startY + 2 * dir, 2, 2), iconCol);
            spriteBatch.Draw(px, new Rectangle(cx - 5, startY + 4 * dir, 2, 2), iconCol);
            spriteBatch.Draw(px, new Rectangle(cx + 3, startY + 4 * dir, 2, 2), iconCol);
        }
    }

    public class CategoryTabButton : UIElement
    {
        public HiddenItemCategory Category { get; }
        public bool IsActive { get; set; }

        private readonly UIText _label;

        public CategoryTabButton(HiddenItemCategory category, LocalizedText text)
        {
            Category = category;

            _label = new UIText(text, 0.65f);
            _label.HAlign = 0.5f;
            _label.VAlign = 0.5f;
            Append(_label);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dims = GetDimensions();
            bool hovered = ContainsPoint(Main.MouseScreen);

            Rectangle rect = new((int)dims.X, (int)dims.Y, (int)dims.Width, (int)dims.Height);

            Color bgColor;
            Color borderColor;
            Color highlightColor;

            if (IsActive)
            {
                bgColor = new Color(68, 94, 165, 240);
                borderColor = new Color(135, 198, 255, 245);
                highlightColor = Color.White * 0.14f;
                _label.TextColor = Color.White;
            }
            else if (hovered)
            {
                bgColor = new Color(54, 72, 128, 225);
                borderColor = new Color(95, 138, 205, 230);
                highlightColor = Color.White * 0.09f;
                _label.TextColor = new Color(235, 242, 255);
            }
            else
            {
                bgColor = new Color(28, 37, 70, 220);
                borderColor = new Color(16, 20, 40, 235);
                highlightColor = Color.White * 0.04f;
                _label.TextColor = new Color(175, 190, 225);
            }

            PixelUIHelper.DrawPixelPlaque(spriteBatch, rect, bgColor, borderColor, highlightColor);
        }
    }

    public class HiddenItemSlot : UIElement
    {
        private readonly int _itemType;
        private Item _displayItem;
        private int _rightClickTimer;

        public bool IsVisibleRow { get; set; } = true;

        public HiddenItemSlot(int itemType)
        {
            _itemType = itemType;
            Width.Set(44f, 0f);
            Height.Set(44f, 0f);
        }

        private Item GetDisplayItem()
        {
            if (_displayItem == null || _displayItem.IsAir || _displayItem.type != _itemType)
            {
                _displayItem = new Item();
                _displayItem.SetDefaults(_itemType);
            }
            return _displayItem;
        }

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            base.LeftMouseDown(evt);
            if (!IsVisibleRow) return;

            TakeToCursor(GetDisplayItem().maxStack);
        }

        public override void RightMouseDown(UIMouseEvent evt)
        {
            base.RightMouseDown(evt);
            if (!IsVisibleRow) return;

            TakeToCursor(1);
            _rightClickTimer = 22;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            // Автодобор по 1 шт. при удержании ПКМ
            if (!IsVisibleRow || !ContainsPoint(Main.MouseScreen) || !Main.mouseRight)
            {
                _rightClickTimer = 0;
                return;
            }

            if (_rightClickTimer > 0)
            {
                _rightClickTimer--;
                if (_rightClickTimer == 0)
                {
                    TakeToCursor(1);
                    _rightClickTimer = 5;
                }
            }
        }

        private void TakeToCursor(int amount)
        {
            if (Main.mouseItem.IsAir)
            {
                Main.mouseItem.SetDefaults(_itemType);
                Main.mouseItem.stack = Math.Clamp(amount, 1, Main.mouseItem.maxStack);
                SoundEngine.PlaySound(SoundID.Grab);
            }
            else if (Main.mouseItem.type == _itemType && Main.mouseItem.stack < Main.mouseItem.maxStack)
            {
                int space = Main.mouseItem.maxStack - Main.mouseItem.stack;
                int add = Math.Clamp(amount, 1, space);
                Main.mouseItem.stack += add;
                SoundEngine.PlaySound(SoundID.Grab);
            }
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (!IsVisibleRow) return;

            CalculatedStyle dims = GetDimensions();
            bool isHovered = ContainsPoint(Main.MouseScreen);

            // Нативная ванильная текстура слота инвентаря Terraria (44 / 52 = ~0.846f)
            Texture2D slotTex = TextureAssets.InventoryBack.Value;
            float slotScale = dims.Width / slotTex.Width;
            Color slotColor = isHovered ? new Color(255, 255, 255, 255) : new Color(225, 232, 255, 235);
            spriteBatch.Draw(slotTex, new Vector2(dims.X, dims.Y), null, slotColor, 0f, Vector2.Zero, slotScale, SpriteEffects.None, 0f);

            // Иконка предмета по центру слота
            Main.instance.LoadItem(_itemType);
            Texture2D tex = TextureAssets.Item[_itemType].Value;
            Rectangle frame = Main.itemAnimations[_itemType] != null
                ? Main.itemAnimations[_itemType].GetFrame(tex)
                : tex.Frame();

            float scale = 1f;
            float maxDim = 30f;
            if (frame.Width > maxDim || frame.Height > maxDim)
            {
                scale = Math.Min(maxDim / frame.Width, maxDim / frame.Height);
            }

            Vector2 origin = frame.Size() / 2f;
            Vector2 center = new(dims.X + dims.Width / 2f, dims.Y + dims.Height / 2f);
            spriteBatch.Draw(tex, center, frame, Color.White, 0f, origin, scale, SpriteEffects.None, 0f);

            if (isHovered)
            {
                Item hover = GetDisplayItem().Clone();
                Main.HoverItem = hover;
                Main.hoverItemName = hover.Name;
                Main.LocalPlayer.cursorItemIconEnabled = false;
                Main.LocalPlayer.mouseInterface = true;
            }
        }
    }
}
