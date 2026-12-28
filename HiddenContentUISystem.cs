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

            // Внешняя рамка (скругление 2px)
            spriteBatch.Draw(px, new Rectangle(x + 2, y, w - 4, 2), borderColor);
            spriteBatch.Draw(px, new Rectangle(x + 2, y + h - 2, w - 4, 2), borderColor);
            spriteBatch.Draw(px, new Rectangle(x, y + 2, 2, h - 4), borderColor);
            spriteBatch.Draw(px, new Rectangle(x + w - 2, y + 2, 2, h - 4), borderColor);

            // Внутренние пиксели скругления
            spriteBatch.Draw(px, new Rectangle(x + 2, y + 2, 2, 2), borderColor);
            spriteBatch.Draw(px, new Rectangle(x + w - 4, y + 2, 2, 2), borderColor);
            spriteBatch.Draw(px, new Rectangle(x + 2, y + h - 4, 2, 2), borderColor);
            spriteBatch.Draw(px, new Rectangle(x + w - 4, y + h - 4, 2, 2), borderColor);

            // Основная заливка
            spriteBatch.Draw(px, new Rectangle(x + 4, y + 2, w - 8, h - 4), bgColor);
            spriteBatch.Draw(px, new Rectangle(x + 2, y + 4, 2, h - 8), bgColor);
            spriteBatch.Draw(px, new Rectangle(x + w - 4, y + 4, 2, h - 8), bgColor);

            // Верхний пиксельный блик
            if (topHighlight.A > 0)
            {
                spriteBatch.Draw(px, new Rectangle(x + 4, y + 2, w - 8, 2), topHighlight);
            }
        }

        public static void DrawPixelDivider(SpriteBatch spriteBatch, int x, int y, int width, Color color)
        {
            if (width <= 0) return;
            Texture2D px = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(px, new Rectangle(x, y, width, 2), color);
        }
    }

    public class HiddenContentUIState : UIState
    {
        private UIPanel _panel;
        private UIText _headerTitle;
        private UIElement _toggleButton;
        private UIElement _tabsContainer;
        private UIElement _gridContainer;
        private UIElement _scrollContent;
        private UIText _emptyLabel;
        private readonly List<CategoryTabButton> _tabButtons = new();

        private HiddenItemCategory _activeCategory = HiddenItemCategory.Unobtainable;

        private bool _isCollapsed;
        private float _animProgress = 1f;

        private float _scrollOffset;
        private float _contentHeight;
        private bool _isDraggingScrollbar;

        private const int Columns = 8;
        private const float SlotSize = 44f;
        private const float SlotGap = 4f;
        private const float GridWidth = Columns * SlotSize + (Columns - 1) * SlotGap; // 380px

        private const float SectionHeaderHeight = 22f;
        private const float SectionHeaderBottomGap = 5f;
        private const float ComingSoonHeight = 24f;
        private const float SectionBottomGap = 10f;

        private const float ViewportHeight = 216f;
        private const float ScrollStep = 44f;

        private const float PanelWidth = 416f;
        private const float ExpandedHeight = 296f;
        private const float CollapsedHeight = 36f;

        private float MaxScroll => Math.Max(0f, _contentHeight - ViewportHeight);

        public override void OnInitialize()
        {
            _panel = new UIPanel();
            _panel.SetPadding(10);
            _panel.Left.Set(600f, 0f);
            _panel.Top.Set(20f, 0f);
            _panel.Width.Set(PanelWidth, 0f);
            _panel.Height.Set(ExpandedHeight, 0f);
            _panel.OverflowHidden = true;
            _panel.BackgroundColor = new Color(33, 43, 79, 228);
            _panel.BorderColor = new Color(18, 22, 42, 242);

            _panel.OnScrollWheel += (evt, element) =>
            {
                if (_isCollapsed || MaxScroll <= 0f) return;

                float delta = evt.ScrollWheelValue > 0 ? -ScrollStep : ScrollStep;
                float next = Math.Clamp(_scrollOffset + delta, 0f, MaxScroll);
                if (Math.Abs(next - _scrollOffset) > 0.1f)
                {
                    _scrollOffset = next;
                    ApplyScrollOffset();
                    SoundEngine.PlaySound(SoundID.MenuTick);
                }
            };

            // Шапка
            _headerTitle = new UIText(Language.GetText("Mods.hiddencontent.UI.Title"), 0.78f);
            _headerTitle.Left.Set(2f, 0f);
            _headerTitle.Top.Set(1f, 0f);
            _panel.Append(_headerTitle);

            // Кнопка сворачивания
            _toggleButton = new UIElement();
            _toggleButton.Width.Set(22f, 0f);
            _toggleButton.Height.Set(22f, 0f);
            _toggleButton.HAlign = 1f;
            _toggleButton.Top.Set(-3f, 0f);

            _toggleButton.OnLeftClick += (evt, element) =>
            {
                _isCollapsed = !_isCollapsed;
                _isDraggingScrollbar = false;
                SoundEngine.PlaySound(SoundID.MenuTick);
            };
            _panel.Append(_toggleButton);

            // Вкладки основных категорий
            _tabsContainer = new UIElement();
            _tabsContainer.Left.Set(0f, 0f);
            _tabsContainer.Top.Set(25f, 0f);
            _tabsContainer.Width.Set(394f, 0f);
            _tabsContainer.Height.Set(24f, 0f);
            _panel.Append(_tabsContainer);

            AddCategoryTab(HiddenItemCategory.Unobtainable, "Mods.hiddencontent.UI.Categories.Unobtainable", 0);
            AddCategoryTab(HiddenItemCategory.Unimplemented, "Mods.hiddencontent.UI.Categories.Unimplemented", 1);
            AddCategoryTab(HiddenItemCategory.Removed, "Mods.hiddencontent.UI.Categories.Removed", 2);

            // Область просмотра с обрезкой
            _gridContainer = new UIElement();
            _gridContainer.Left.Set(0f, 0f);
            _gridContainer.Top.Set(58f, 0f);
            _gridContainer.Width.Set(GridWidth, 0f);
            _gridContainer.Height.Set(ViewportHeight, 0f);
            _gridContainer.OverflowHidden = true;
            _panel.Append(_gridContainer);

            _scrollContent = new UIElement();
            _scrollContent.Left.Set(0f, 0f);
            _scrollContent.Top.Set(0f, 0f);
            _scrollContent.Width.Set(GridWidth, 0f);
            _scrollContent.MaxHeight.Set(100000f, 0f);
            _gridContainer.Append(_scrollContent);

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
            _scrollContent.RemoveAllChildren();
            _scrollOffset = 0f;
            _isDraggingScrollbar = false;

            IReadOnlyList<HiddenItemSection> sections = HiddenItemsSystem.GetSectionsByCategory(category);
            if (sections.Count == 0)
            {
                _contentHeight = ViewportHeight;
                _scrollContent.Height.Set(ViewportHeight, 0f);
                _scrollContent.Append(_emptyLabel);
                ApplyScrollOffset();
                return;
            }

            float cursorY = 0f;

            for (int s = 0; s < sections.Count; s++)
            {
                HiddenItemSection section = sections[s];
                int count = section.ItemIds.Length;

                // Заголовок подкатегории
                var header = new SubcategoryHeader(
                    Language.GetText($"Mods.hiddencontent.UI.Subcategories.{section.Subcategory}"),
                    count,
                    _gridContainer
                );
                header.Left.Set(0f, 0f);
                header.Top.Set(cursorY, 0f);
                header.Width.Set(GridWidth, 0f);
                header.Height.Set(SectionHeaderHeight, 0f);
                _scrollContent.Append(header);

                cursorY += SectionHeaderHeight + SectionHeaderBottomGap;

                if (count == 0)
                {
                    // Заглушка "Скоро..." для пустых подкатегорий
                    var placeholder = new ComingSoonPlaque(
                        Language.GetText("Mods.hiddencontent.UI.ComingSoon"),
                        _gridContainer
                    );
                    placeholder.Left.Set(0f, 0f);
                    placeholder.Top.Set(cursorY, 0f);
                    placeholder.Width.Set(GridWidth, 0f);
                    placeholder.Height.Set(ComingSoonHeight, 0f);
                    _scrollContent.Append(placeholder);

                    cursorY += ComingSoonHeight;
                }
                else
                {
                    int rows = (int)Math.Ceiling(count / (float)Columns);
                    for (int i = 0; i < count; i++)
                    {
                        int col = i % Columns;
                        int row = i / Columns;

                        var slot = new HiddenItemSlot(section.ItemIds[i], _gridContainer);
                        slot.Left.Set(col * (SlotSize + SlotGap), 0f);
                        slot.Top.Set(cursorY + row * (SlotSize + SlotGap), 0f);
                        _scrollContent.Append(slot);
                    }

                    cursorY += rows * SlotSize + Math.Max(0, rows - 1) * SlotGap;
                }

                if (s < sections.Count - 1)
                    cursorY += SectionBottomGap;
            }

            _contentHeight = Math.Max(ViewportHeight, cursorY + 4f);
            _scrollContent.MaxHeight.Set(_contentHeight, 0f);
            _scrollContent.Height.Set(_contentHeight, 0f);
            ApplyScrollOffset();
        }

        private void ApplyScrollOffset()
        {
            _scrollContent.Top.Set(-MathF.Round(_scrollOffset), 0f);
            _gridContainer.Recalculate();
        }

        private Rectangle GetScrollbarTrackRect()
        {
            CalculatedStyle gridDims = _gridContainer.GetDimensions();
            return new Rectangle(
                (int)(gridDims.X + gridDims.Width + 6f),
                (int)gridDims.Y,
                6,
                (int)gridDims.Height
            );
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

            // Перетаскивание ползунка скроллбара мышкой
            if (!_isCollapsed && _animProgress > 0.9f && MaxScroll > 0f)
            {
                Rectangle track = GetScrollbarTrackRect();
                Rectangle hitArea = new(track.X - 3, track.Y, track.Width + 6, track.Height);

                if (Main.mouseLeft)
                {
                    if (!_isDraggingScrollbar && Main.mouseLeftRelease == false && hitArea.Contains((int)Main.MouseScreen.X, (int)Main.MouseScreen.Y))
                    {
                        _isDraggingScrollbar = true;
                    }

                    if (_isDraggingScrollbar)
                    {
                        float ratio = Math.Clamp((Main.MouseScreen.Y - track.Y) / Math.Max(1f, track.Height), 0f, 1f);
                        _scrollOffset = ratio * MaxScroll;
                        ApplyScrollOffset();
                    }
                }
                else
                {
                    _isDraggingScrollbar = false;
                }
            }
            else
            {
                _isDraggingScrollbar = false;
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

            // Пиксельный разделитель между вкладками и областью подкатегорий
            if (!_isCollapsed && _animProgress > 0.5f)
            {
                CalculatedStyle tabsDims = _tabsContainer.GetDimensions();
                PixelUIHelper.DrawPixelDivider(
                    spriteBatch,
                    (int)tabsDims.X,
                    (int)(tabsDims.Y + tabsDims.Height + 4),
                    (int)tabsDims.Width,
                    new Color(18, 22, 42, 220)
                );
            }

            // Пиксельный скроллбар справа от сетки
            if (!_isCollapsed && _animProgress > 0.85f && MaxScroll > 0f)
            {
                Rectangle track = GetScrollbarTrackRect();
                spriteBatch.Draw(px, track, new Color(18, 22, 42, 210));

                float visibleRatio = ViewportHeight / _contentHeight;
                int thumbH = Math.Max(20, (int)(track.Height * visibleRatio));
                float scrollRatio = _scrollOffset / MaxScroll;
                int thumbY = track.Y + (int)((track.Height - thumbH) * scrollRatio);

                bool barHover = _isDraggingScrollbar || track.Contains((int)Main.MouseScreen.X, (int)Main.MouseScreen.Y);
                Color thumbCol = barHover ? new Color(145, 200, 255, 245) : new Color(102, 154, 235, 230);

                spriteBatch.Draw(px, new Rectangle(track.X, thumbY, track.Width, thumbH), thumbCol);
                spriteBatch.Draw(px, new Rectangle(track.X, thumbY, track.Width, 2), Color.White * 0.22f);
            }

            // Кнопка сворачивания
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

    public class SubcategoryHeader : UIElement
    {
        private readonly UIElement _viewport;
        private readonly bool _isEmpty;

        public SubcategoryHeader(LocalizedText title, int itemCount, UIElement viewport)
        {
            IgnoresMouseInteraction = true;
            _viewport = viewport;
            _isEmpty = itemCount == 0;

            var label = new UIText(title, 0.68f);
            label.Left.Set(8f, 0f);
            label.VAlign = 0.5f;
            label.TextColor = _isEmpty ? new Color(150, 164, 198) : new Color(232, 240, 255);
            Append(label);

            var countText = new UIText(itemCount.ToString(), 0.62f);
            countText.HAlign = 1f;
            countText.Left.Set(-8f, 0f);
            countText.VAlign = 0.5f;
            countText.TextColor = _isEmpty ? new Color(115, 130, 165) : new Color(165, 195, 240);
            Append(countText);
        }

        private bool IsInViewport()
        {
            CalculatedStyle view = _viewport.GetDimensions();
            CalculatedStyle dims = GetDimensions();
            return dims.Y + dims.Height > view.Y && dims.Y < view.Y + view.Height;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (!IsInViewport()) return;

            CalculatedStyle dims = GetDimensions();
            Rectangle rect = new((int)dims.X, (int)dims.Y, (int)dims.Width, (int)dims.Height);

            Color bg = _isEmpty ? new Color(24, 31, 58, 175) : new Color(28, 37, 70, 225);
            Color border = _isEmpty ? new Color(16, 20, 40, 195) : new Color(16, 20, 40, 235);
            Color highlight = _isEmpty ? Color.Transparent : Color.White * 0.04f;

            PixelUIHelper.DrawPixelPlaque(spriteBatch, rect, bg, border, highlight);
        }
    }

    public class ComingSoonPlaque : UIElement
    {
        private readonly UIElement _viewport;

        public ComingSoonPlaque(LocalizedText text, UIElement viewport)
        {
            IgnoresMouseInteraction = true;
            _viewport = viewport;

            var label = new UIText(text, 0.64f);
            label.HAlign = 0.5f;
            label.VAlign = 0.5f;
            label.TextColor = new Color(148, 162, 196);
            Append(label);
        }

        private bool IsInViewport()
        {
            CalculatedStyle view = _viewport.GetDimensions();
            CalculatedStyle dims = GetDimensions();
            return dims.Y + dims.Height > view.Y && dims.Y < view.Y + view.Height;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (!IsInViewport()) return;

            CalculatedStyle dims = GetDimensions();
            Rectangle rect = new((int)dims.X, (int)dims.Y, (int)dims.Width, (int)dims.Height);

            PixelUIHelper.DrawPixelPlaque(
                spriteBatch,
                rect,
                new Color(22, 29, 56, 155),
                new Color(16, 20, 40, 190),
                Color.Transparent
            );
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
        private readonly UIElement _viewport;
        private Item _displayItem;
        private int _rightClickTimer;

        public HiddenItemSlot(int itemType, UIElement viewport)
        {
            _itemType = itemType;
            _viewport = viewport;
            Width.Set(44f, 0f);
            Height.Set(44f, 0f);
        }

        private bool IsInViewport()
        {
            CalculatedStyle view = _viewport.GetDimensions();
            CalculatedStyle dims = GetDimensions();
            return dims.Y + dims.Height > view.Y && dims.Y < view.Y + view.Height;
        }

        private bool IsInteractable() => IsInViewport() && _viewport.ContainsPoint(Main.MouseScreen);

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
            if (!IsInteractable()) return;

            TakeToCursor(GetDisplayItem().maxStack);
        }

        public override void RightMouseDown(UIMouseEvent evt)
        {
            base.RightMouseDown(evt);
            if (!IsInteractable()) return;

            TakeToCursor(1);
            _rightClickTimer = 22;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            if (!IsInteractable() || !ContainsPoint(Main.MouseScreen) || !Main.mouseRight)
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
                if (Main.mouseItem.IsAir) return;

                int maxStack = Math.Max(1, Main.mouseItem.maxStack);
                Main.mouseItem.stack = Math.Clamp(amount, 1, maxStack);
                SoundEngine.PlaySound(SoundID.Grab);
            }
            else if (Main.mouseItem.type == _itemType && Main.mouseItem.stack < Main.mouseItem.maxStack)
            {
                int space = Main.mouseItem.maxStack - Main.mouseItem.stack;
                int add = Math.Clamp(amount, 1, Math.Max(1, space));
                Main.mouseItem.stack += add;
                SoundEngine.PlaySound(SoundID.Grab);
            }
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (!IsInViewport()) return;

            CalculatedStyle dims = GetDimensions();
            bool isHovered = IsInteractable() && ContainsPoint(Main.MouseScreen);

            Texture2D slotTex = TextureAssets.InventoryBack.Value;
            float slotScale = dims.Width / slotTex.Width;
            Color slotColor = isHovered ? Color.White : new Color(225, 232, 255, 235);
            spriteBatch.Draw(slotTex, new Vector2(dims.X, dims.Y), null, slotColor, 0f, Vector2.Zero, slotScale, SpriteEffects.None, 0f);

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
