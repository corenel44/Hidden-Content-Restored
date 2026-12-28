using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Utilities;
using hiddencontent.Content.Items.Removed;
using hiddencontent.Content.Projectiles.Removed;
using hiddencontent.Content.Items;

namespace hiddencontent
{
    public enum HiddenItemCategory
    {
        Unobtainable,
        Unimplemented,
        Removed
    }

    public enum HiddenItemSubcategory
    {
        Weapons,
        Ammo,
        Tools,
        Armor,
        Vanity,
        Accessories,
        Consumables,
        TreasureBags,
        Materials,
        Pets,
        Banners,
        Placeables,
        Misc
    }

    public readonly struct HiddenItemSection
    {
        public HiddenItemSubcategory Subcategory { get; }
        public int[] ItemIds { get; }

        public HiddenItemSection(HiddenItemSubcategory subcategory, int[] itemIds)
        {
            Subcategory = subcategory;
            ItemIds = itemIds;
        }
    }

    public class HiddenItemsSystem : ModSystem
    {
        private static readonly FieldInfo ModPlayersField = FindModPlayersField();

        // Недоступные предметы (только актуальные подкатегории)
        private static readonly HiddenItemSection[] UnobtainableSections =
        {
            new(HiddenItemSubcategory.Weapons, new int[]
            {
                ItemID.FirstFractal,
                ItemID.SkeletonBow
            }),
            new(HiddenItemSubcategory.Tools, new int[]
            {
                // Vortex
                ItemID.VortexAxe,
                ItemID.VortexChainsaw,
                ItemID.VortexHammer,

                // Nebula
                ItemID.NebulaAxe,
                ItemID.NebulaChainsaw,
                ItemID.NebulaHammer,

                // Solar Flare
                ItemID.SolarFlareAxe,
                ItemID.SolarFlareChainsaw,
                ItemID.SolarFlareHammer,

                // Stardust
                ItemID.StardustAxe,
                ItemID.StardustChainsaw,
                ItemID.StardustHammer
            }),
            new(HiddenItemSubcategory.TreasureBags, new int[]
            {
                ItemID.CultistBossBag
            }),
            new(HiddenItemSubcategory.Banners, new int[]
            {
                ItemID.BlueCultistFighterBanner,
                ItemID.WhiteCultistArcherBanner,
                ItemID.WhiteCultistCasterBanner,
                ItemID.WhiteCultistFighterBanner,
                ItemID.SeveredHandBanner,
                ItemID.PoisonousSporeBanner
            }),
            new(HiddenItemSubcategory.Misc, new int[]
            {
                ItemID.ColorOnlyDye,
                ItemID.BoneBlock
            })
        };

        private static HiddenItemSection[] UnimplementedSections = Array.Empty<HiddenItemSection>();
        private static HiddenItemSection[] RemovedSections = Array.Empty<HiddenItemSection>();

        public static readonly int[] UnobtainableItemIds = FlattenSections(UnobtainableSections);
        public static int[] UnimplementedItemIds { get; private set; } = Array.Empty<int>();
        public static int[] RemovedItemIds { get; private set; } = Array.Empty<int>();
        public static int[] RestoredItemIds { get; private set; } = Array.Empty<int>();
        public static HashSet<int> RestoredItemSet { get; private set; } = new();

        private static int[] FlattenSections(IReadOnlyList<HiddenItemSection> sections)
        {
            int total = 0;
            for (int i = 0; i < sections.Count; i++)
                total += sections[i].ItemIds.Length;

            int[] result = new int[total];
            int offset = 0;
            for (int i = 0; i < sections.Count; i++)
            {
                int[] ids = sections[i].ItemIds;
                Array.Copy(ids, 0, result, offset, ids.Length);
                offset += ids.Length;
            }
            return result;
        }

        private static int[] BuildAllRestoredItemIds()
        {
            var all = new List<int>(UnobtainableItemIds.Length + UnimplementedItemIds.Length + RemovedItemIds.Length);
            all.AddRange(UnobtainableItemIds);
            all.AddRange(UnimplementedItemIds);
            all.AddRange(RemovedItemIds);
            return all.ToArray();
        }

        public static int[] GetItemsByCategory(HiddenItemCategory category) => category switch
        {
            HiddenItemCategory.Unobtainable => UnobtainableItemIds,
            HiddenItemCategory.Unimplemented => UnimplementedItemIds,
            HiddenItemCategory.Removed => RemovedItemIds,
            _ => UnobtainableItemIds
        };

        public static IReadOnlyList<HiddenItemSection> GetSectionsByCategory(HiddenItemCategory category) => category switch
        {
            HiddenItemCategory.Unobtainable => UnobtainableSections,
            HiddenItemCategory.Unimplemented => UnimplementedSections,
            HiddenItemCategory.Removed => RemovedSections,
            _ => UnobtainableSections
        };

        private static FieldInfo FindModPlayersField()
        {
            FieldInfo fallback = null;
            foreach (FieldInfo field in typeof(Player).GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            {
                if (field.FieldType == typeof(ModPlayer[]))
                {
                    if (field.Name.Equals("modPlayers", StringComparison.OrdinalIgnoreCase))
                        return field;

                    fallback ??= field;
                }
            }
            return fallback;
        }

        public override void Load()
        {
            if (Main.dedServ) return;

            On_Player.ResetEffects += FixFirstFractalVisualClone;

            EquipLoader.AddEquipTexture(Mod, "hiddencontent/Content/Items/Unimplemented/GoblinMask_Head", EquipType.Head, name: "GoblinMask");
            EquipLoader.AddEquipTexture(Mod, "hiddencontent/Content/Items/Unimplemented/OgreMask_Head", EquipType.Head, name: "OgreMask");
            EquipLoader.AddEquipTexture(Mod, "hiddencontent/Content/Items/Unimplemented/GoblinBomberCap_Head", EquipType.Head, name: "GoblinBomberCap");
            EquipLoader.AddEquipTexture(Mod, "hiddencontent/Content/Items/Unimplemented/KoboldDynamiteBackpack_Back", EquipType.Back, name: "KoboldDynamiteBackpack");
        }

        public override void Unload()
        {
            On_Player.ResetEffects -= FixFirstFractalVisualClone;
        }

        private static void FixFirstFractalVisualClone(On_Player.orig_ResetEffects orig, Player self)
        {
            // Визуальный клон игрока, который Terraria создаёт для Первого фрактала в DrawSuperSpecialProjectiles,
            // создаётся с пустым массивом modPlayers - из-за этого падают ResetEffects, ResetVisibleAccessories,
            // UpdateDyes, PlayerFrame и DrawPlayer. Заполняем modPlayers клона копиями от LocalPlayer.
            if (Main.netMode != NetmodeID.Server && ModPlayersField != null && Main.player != null)
            {
                Player templatePlayer = Main.LocalPlayer;
                if (templatePlayer != null && self != templatePlayer)
                {
                    ReadOnlySpan<ModPlayer> templateModPlayers = templatePlayer.ModPlayers;
                    if (templateModPlayers.Length > 0 && self.ModPlayers.Length != templateModPlayers.Length)
                    {
                        var cloneModPlayers = new ModPlayer[templateModPlayers.Length];
                        for (int i = 0; i < templateModPlayers.Length; i++)
                        {
                            cloneModPlayers[i] = templateModPlayers[i].NewInstance(self);
                        }
                        ModPlayersField.SetValue(self, cloneModPlayers);
                    }
                }
            }

            orig(self);
        }

        public override void SetStaticDefaults()
        {
            // Нереализованные (только актуальные подкатегории)
            UnimplementedSections = new HiddenItemSection[]
            {
                new(HiddenItemSubcategory.Weapons, new int[]
                {
                    ItemID.EtherianJavelin,
                    ItemID.BoringBow,
                    ItemID.PhasicWarpEjector
                }),
                new(HiddenItemSubcategory.Vanity, new int[]
                {
                    ItemID.GoblinMask,
                    ItemID.OgreMask,
                    ItemID.GoblinBomberCap,
                    ItemID.KoboldDynamiteBackpack
                }),
                new(HiddenItemSubcategory.TreasureBags, new int[]
                {
                    ItemID.BossBagDarkMage,
                    ItemID.BossBagOgre
                }),
                new(HiddenItemSubcategory.Consumables, new int[]
                {
                    ItemID.ApplePieSlice
                }),
                new(HiddenItemSubcategory.Placeables, new int[]
                {
                    ModContent.ItemType<TrappedLockedGoldChest>(),
                    ModContent.ItemType<TrappedLockedShadowChest>(),
                    ModContent.ItemType<TrappedBarrel>(),
                    ModContent.ItemType<TrappedTrashCan>(),
                    ModContent.ItemType<TrappedLockedJungleChest>(),
                    ModContent.ItemType<TrappedLockedCorruptionChest>(),
                    ModContent.ItemType<TrappedLockedCrimsonChest>(),
                    ModContent.ItemType<TrappedLockedHallowedChest>(),
                    ModContent.ItemType<TrappedLockedIceChest>(),
                    ModContent.ItemType<TrappedDeadMansChest>(),
                    ModContent.ItemType<TrappedLockedDesertChest>()
                })
            };

            // Удалённые (включая пустые подкатегории с заглушкой "Скоро...")
            RemovedSections = new HiddenItemSection[]
            {
                new(HiddenItemSubcategory.Weapons, new int[]
                {
                    ModContent.ItemType<SoulScythe>(),
                    ModContent.ItemType<Scythe>(),
                    ModContent.ItemType<Icemourne>(),
                    ModContent.ItemType<EggCannon>(),
                    ModContent.ItemType<RomanCandle>(),
                    ModContent.ItemType<VulcanRepeater>(),
                    ModContent.ItemType<Sharanga>(),
                    ModContent.ItemType<HolyHandGrenade>(),
                    ModContent.ItemType<Tizona>(),
                    ModContent.ItemType<Tonbogiri>(),
                    ModContent.ItemType<Zapinator>()
                }),
                new(HiddenItemSubcategory.Ammo, new int[]
                {
                    ModContent.ItemType<VulcanBolt>(),
                    ModContent.ItemType<SpectralArrow>(),
                    ModContent.ItemType<HeartArrow>()
                }),
                new(HiddenItemSubcategory.Armor, new int[]
                {
                    ModContent.ItemType<DragonMask>(),
                    ModContent.ItemType<DragonBreastplate>(),
                    ModContent.ItemType<DragonGreaves>(),
                    ModContent.ItemType<TitanHelmet>(),
                    ModContent.ItemType<TitanMail>(),
                    ModContent.ItemType<TitanLeggings>(),
                    ModContent.ItemType<SpectralHeadgear>(),
                    ModContent.ItemType<SpectralArmor>(),
                    ModContent.ItemType<SpectralSubligar>()
                }),
                new(HiddenItemSubcategory.Vanity, new int[]
                {
                    ModContent.ItemType<GeorgesHat>(),
                    ModContent.ItemType<GeorgesTuxedoShirt>(),
                    ModContent.ItemType<GeorgesTuxedoPants>(),
                    ModContent.ItemType<FabulousRibbon>(),
                    ModContent.ItemType<FabulousDress>(),
                    ModContent.ItemType<FabulousSlippers>(),
                    ModContent.ItemType<AlpineHat>(),
                    ModContent.ItemType<Lederweste>(),
                    ModContent.ItemType<Lederhosen>(),
                    ModContent.ItemType<OktoberLocks>(),
                    ModContent.ItemType<DirndlBlouse>(),
                    ModContent.ItemType<DirndlSkirt>()
                }),
                new(HiddenItemSubcategory.Materials, new int[]
                {
                    ModContent.ItemType<SoulOfBlight>(),
                    ModContent.ItemType<JungleKeyMold>(),
                    ModContent.ItemType<CorruptionKeyMold>(),
                    ModContent.ItemType<CrimsonKeyMold>(),
                    ModContent.ItemType<HallowedKeyMold>(),
                    ModContent.ItemType<FrozenKeyMold>()
                }),
                new(HiddenItemSubcategory.Accessories, Array.Empty<int>()),
                new(HiddenItemSubcategory.Consumables, Array.Empty<int>()),
                new(HiddenItemSubcategory.Pets, Array.Empty<int>()),
                new(HiddenItemSubcategory.Placeables, Array.Empty<int>())
            };

            UnimplementedItemIds = FlattenSections(UnimplementedSections);
            RemovedItemIds = FlattenSections(RemovedSections);

            RestoredItemIds = BuildAllRestoredItemIds();
            RestoredItemSet = new HashSet<int>(RestoredItemIds);

            foreach (int id in RestoredItemIds)
            {
                if (id >= 0 && id < ItemID.Sets.Deprecated.Length)
                {
                    ItemID.Sets.Deprecated[id] = false;
                }
            }
        }
    }

    public class RestoredContentGlobalItem : GlobalItem
    {
        public override bool AppliesToEntity(Item entity, bool lateInstantiation)
            => HiddenItemsSystem.RestoredItemSet.Contains(entity.type);

        public override void SetDefaults(Item item)
        {
            // Скрытые мешки с сокровищами
            if (item.type is ItemID.CultistBossBag or ItemID.BossBagDarkMage or ItemID.BossBagOgre)
            {
                item.maxStack = Item.CommonMaxStack;
                item.consumable = true;
                item.rare = ItemRarityID.Expert;
                item.expert = true;
            }
            // Кусочек яблочного пирога
            else if (item.type == ItemID.ApplePieSlice)
            {
                item.DefaultToFood(22, 20, BuffID.WellFed2, 14400);
                item.value = Item.sellPrice(silver: 20);
                item.rare = ItemRarityID.Green;
            }
            // Этерийское метательное копьё (3850)
            else if (item.type == ItemID.EtherianJavelin)
            {
                item.damage = 28;
                item.DamageType = DamageClass.Ranged;
                item.width = 18;
                item.height = 42;
                item.useTime = 20;
                item.useAnimation = 20;
                item.useStyle = ItemUseStyleID.Swing;
                item.noMelee = true;
                item.noUseGraphic = true;
                item.knockBack = 4.5f;
                item.value = Item.sellPrice(copper: 50);
                item.rare = ItemRarityID.Blue;
                item.UseSound = SoundID.Item1;
                item.autoReuse = true;
                item.consumable = false;
                item.shoot = ModContent.ProjectileType<EtherianJavelinProjectile>();
                item.shootSpeed = 12f;
            }
            // Скучный лук (3853)
            else if (item.type == ItemID.BoringBow)
            {
                item.damage = 25;
                item.DamageType = DamageClass.Ranged;
                item.width = 16;
                item.height = 32;
                item.useTime = 24;
                item.useAnimation = 24;
                item.useStyle = ItemUseStyleID.Shoot;
                item.noMelee = true;
                item.knockBack = 2f;
                item.value = Item.sellPrice(silver: 50);
                item.rare = ItemRarityID.Blue;
                item.UseSound = SoundID.Item5;
                item.autoReuse = true;
                item.shoot = ProjectileID.WoodenArrowFriendly;
                item.shootSpeed = 8f;
                item.useAmmo = AmmoID.Arrow;
            }
            // Недоступные маски (гоблина, огра) и шапка гоблина-подрывника
            else if (item.type is ItemID.GoblinMask or ItemID.OgreMask or ItemID.GoblinBomberCap)
            {
                item.width = 22;
                item.height = 22;
                item.vanity = true;
                item.rare = ItemRarityID.Blue;
                item.value = Item.sellPrice(silver: 75);

                if (item.type == ItemID.GoblinMask)
                    item.headSlot = EquipLoader.GetEquipSlot(Mod, "GoblinMask", EquipType.Head);
                else if (item.type == ItemID.OgreMask)
                    item.headSlot = EquipLoader.GetEquipSlot(Mod, "OgreMask", EquipType.Head);
                else if (item.type == ItemID.GoblinBomberCap)
                    item.headSlot = EquipLoader.GetEquipSlot(Mod, "GoblinBomberCap", EquipType.Head);
            }
            // Рюкзак с динамитом кобольда
            else if (item.type == ItemID.KoboldDynamiteBackpack)
            {
                item.width = 24;
                item.height = 28;
                item.accessory = true;
                item.vanity = true;
                item.rare = ItemRarityID.Blue;
                item.value = Item.sellPrice(silver: 50);
                item.backSlot = EquipLoader.GetEquipSlot(Mod, "KoboldDynamiteBackpack", EquipType.Back);
            }
            // Фазовый искривляющий отражатель (2881) - Марсианское безумие (пост-Голем)
            else if (item.type == ItemID.PhasicWarpEjector)
            {
                item.damage = 84;
                item.DamageType = DamageClass.Magic;
                item.mana = 12;
                item.width = 40;
                item.height = 24;
                item.useTime = 24;
                item.useAnimation = 24;
                item.useStyle = ItemUseStyleID.Shoot;
                item.noMelee = true;
                item.knockBack = 5f;
                item.value = Item.sellPrice(gold: 10);
                item.rare = ItemRarityID.Yellow;
                item.UseSound = SoundID.Item91;
                item.autoReuse = true;
                item.shoot = ProjectileID.PhasicWarpDisc;
                item.shootSpeed = 16f;
            }

            if (item.type < ItemID.Count)
            {
                string internalName = ItemID.Search.GetName(item.type);
                string locKey = $"Mods.hiddencontent.ItemNames.{internalName}";
                if (Language.Exists(locKey))
                {
                    item.SetNameOverride(Language.GetTextValue(locKey));
                }
            }
        }

        public override bool CanRightClick(Item item)
        {
            if (item.type is ItemID.CultistBossBag or ItemID.BossBagDarkMage or ItemID.BossBagOgre)
                return true;

            return base.CanRightClick(item);
        }

        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == ItemID.CultistBossBag)
            {
                // 1 из 7 (~14.29%) шанс на маску Культиста-лунатика
                itemLoot.Add(ItemDropRule.Common(ItemID.BossMaskCultist, 7));
                // 100% шанс на 25 золотых монет
                itemLoot.Add(ItemDropRule.Common(ItemID.GoldCoin, 1, 25, 25));
            }
            else if (item.type == ItemID.BossBagDarkMage)
            {
                itemLoot.Add(ItemDropRule.Common(ItemID.GoldCoin, 1, 5, 5));
                itemLoot.Add(ItemDropRule.Common(ItemID.BossMaskDarkMage, 7));
                itemLoot.Add(ItemDropRule.OneFromOptions(1,
                    ItemID.DD2PetGato,
                    ItemID.DD2PetDragon,
                    ItemID.SquireShield,
                    ItemID.ApprenticeScarf,
                    ItemID.WarTable));
            }
            else if (item.type == ItemID.BossBagOgre)
            {
                itemLoot.Add(ItemDropRule.Common(ItemID.GoldCoin, 1, 10, 10));
                itemLoot.Add(ItemDropRule.Common(ItemID.BossMaskOgre, 7));
                itemLoot.Add(ItemDropRule.OneFromOptions(1,
                    ItemID.DD2SquireDemonSword,
                    ItemID.MonkStaffT1,
                    ItemID.MonkStaffT2,
                    ItemID.DD2PhoenixBow,
                    ItemID.BookStaff,
                    ItemID.HuntressBuckler,
                    ItemID.MonkBelt,
                    ItemID.DD2PetGhost));
            }
        }

        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            if (item.type == ItemID.PhasicWarpEjector)
            {
                tooltips.Add(new TooltipLine(Mod, "PhasicWarpTooltip", Language.GetTextValue("Mods.hiddencontent.Tooltips.PhasicWarpEjector")));
                return;
            }

            string targetKey = item.type switch
            {
                ItemID.BlueCultistFighterBanner => "Mods.hiddencontent.BannerTargets.BlueCultistFighter",
                ItemID.WhiteCultistArcherBanner => "Mods.hiddencontent.BannerTargets.WhiteCultistArcher",
                ItemID.WhiteCultistCasterBanner => "Mods.hiddencontent.BannerTargets.WhiteCultistCaster",
                ItemID.WhiteCultistFighterBanner => "Mods.hiddencontent.BannerTargets.WhiteCultistFighter",
                ItemID.SeveredHandBanner => "Mods.hiddencontent.BannerTargets.SeveredHand",
                ItemID.PoisonousSporeBanner => "Mods.hiddencontent.BannerTargets.PoisonousSpore",
                _ => null
            };

            if (targetKey == null) return;

            string targetName = Language.GetTextValue(targetKey);
            for (int i = 0; i < tooltips.Count; i++)
            {
                if (tooltips[i].Name.StartsWith("Tooltip") &&
                    (tooltips[i].Text.Contains("None") || tooltips[i].Text.Contains("Нет")))
                {
                    tooltips[i].Text = Language.GetTextValue("Mods.hiddencontent.Tooltips.BannerBonus", targetName);
                    return;
                }
            }
        }

        public override bool CanReforge(Item item)
        {
            if (item.type is ItemID.CultistBossBag or ItemID.BossBagDarkMage or ItemID.BossBagOgre)
                return false;

            return true;
        }

        public override bool? PrefixChance(Item item, int pre, UnifiedRandom rand)
        {
            if (item.type is ItemID.CultistBossBag or ItemID.BossBagDarkMage or ItemID.BossBagOgre)
                return false;

            return true;
        }
    }

    public class RestoredContentGlobalProjectile : GlobalProjectile
    {
        private const int MaxPhaseWarps = 3;

        public override bool AppliesToEntity(Projectile entity, bool lateInstantiation)
            => entity.type is ProjectileID.PhasicWarpDisc or ProjectileID.FirstFractal;

        public override void SetDefaults(Projectile projectile)
        {
            if (projectile.type == ProjectileID.PhasicWarpDisc)
            {
                projectile.width = 30;
                projectile.height = 30;
                projectile.friendly = true;
                projectile.hostile = false;
                projectile.DamageType = DamageClass.Magic;
                projectile.penetrate = MaxPhaseWarps + 1; // 1 первичный удар + 3 фазовых скачка
                projectile.timeLeft = 180;
                projectile.tileCollide = false; // Проходит сквозь блоки
                projectile.ignoreWater = true;
                projectile.aiStyle = -1;
                projectile.usesLocalNPCImmunity = true;
                projectile.localNPCHitCooldown = 12;
            }
        }

        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.type == ProjectileID.FirstFractal && projectile.owner == Main.myPlayer)
            {
                projectile.netUpdate = true;
            }
        }

        public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
        {
            if (projectile.type == ProjectileID.FirstFractal)
            {
                binaryWriter.Write(projectile.localAI[0]);
                binaryWriter.Write(projectile.localAI[1]);
                binaryWriter.Write(projectile.rotation);
                binaryWriter.Write((sbyte)projectile.spriteDirection);
            }
        }

        public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
        {
            if (projectile.type == ProjectileID.FirstFractal)
            {
                projectile.localAI[0] = binaryReader.ReadSingle();
                projectile.localAI[1] = binaryReader.ReadSingle();
                projectile.rotation = binaryReader.ReadSingle();
                projectile.spriteDirection = binaryReader.ReadSByte();
            }
        }

        public override void AI(Projectile projectile)
        {
            // Мультиплеерный фикс для Первого фрактала: форсируем синк первых тиков инициализации
            if (projectile.type == ProjectileID.FirstFractal)
            {
                if (projectile.owner == Main.myPlayer && projectile.ai[0] <= 2f)
                {
                    projectile.netUpdate = true;
                }
                return;
            }

            if (projectile.type == ProjectileID.PhasicWarpDisc)
            {
                RunPhasicWarpDiscAI(projectile);
            }
        }

        public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (projectile.type != ProjectileID.PhasicWarpDisc)
                return;

            // В мультиплеере расчёт телепортации делает только владелец снаряда, затем синхронизирует через netUpdate
            if (projectile.owner == Main.myPlayer && projectile.ai[1] < MaxPhaseWarps && projectile.penetrate > 1)
            {
                PerformPhaseWarp(projectile, preferredExcludeNpc: target.whoAmI);
            }
        }

        public override void OnKill(Projectile projectile, int timeLeft)
        {
            if (projectile.type == ProjectileID.PhasicWarpDisc && Main.netMode != NetmodeID.Server)
            {
                SpawnWarpBurst(projectile.Center, 16);
            }
        }

        private static void RunPhasicWarpDiscAI(Projectile projectile)
        {
            // Синхронизированный визуальный и звуковой эффект телепорта на всех клиентах
            if (projectile.localAI[1] != projectile.ai[1])
            {
                projectile.localAI[1] = projectile.ai[1];
                if (Main.netMode != NetmodeID.Server)
                {
                    SpawnWarpBurst(projectile.Center, 14);
                    SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.7f, Pitch = 0.35f }, projectile.Center);
                }
            }

            // Вращение и марсианское свечение
            projectile.rotation += 0.38f * (projectile.velocity.X >= 0 ? 1f : -1f);
            Lighting.AddLight(projectile.Center, 0.15f, 0.75f, 0.95f);

            // Фазовый шлейф из частиц (только на клиентах)
            if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2))
            {
                int dustType = Main.rand.NextBool(3) ? DustID.ShadowbeamStaff : DustID.Electric;
                Dust d = Dust.NewDustDirect(projectile.position, projectile.width, projectile.height, dustType, 0f, 0f, 100, default, 0.95f);
                d.noGravity = true;
                d.velocity *= 0.25f;
            }

            // Таймер до авто-варпа, если диск летит мимо врагов
            projectile.ai[0]++;
            if (projectile.ai[0] >= 28f && projectile.owner == Main.myPlayer)
            {
                if (projectile.ai[1] < MaxPhaseWarps)
                {
                    if (!PerformPhaseWarp(projectile, preferredExcludeNpc: -1))
                    {
                        // Врагов рядом нет - возвращаемся к игроку как фазовый бумеранг
                        ReturnToOwner(projectile);
                    }
                }
                else
                {
                    ReturnToOwner(projectile);
                }
            }
        }

        private static bool PerformPhaseWarp(Projectile projectile, int preferredExcludeNpc)
        {
            NPC target = FindNearestTarget(projectile.Center, 560f, preferredExcludeNpc);

            // Если других врагов рядом нет (например, соло-босс), бьём того же самого с обратной стороны
            if (target == null && preferredExcludeNpc >= 0 && preferredExcludeNpc < Main.maxNPCs)
            {
                NPC same = Main.npc[preferredExcludeNpc];
                if (same.active && same.CanBeChasedBy())
                {
                    target = same;
                }
            }

            if (target == null)
                return false;

            if (Main.netMode != NetmodeID.Server)
            {
                SpawnWarpBurst(projectile.Center, 10);
            }

            // Появляемся за спиной цели (или с противоположного случайного угла) и пробиваем её насквозь
            float behindAngle = target.velocity.LengthSquared() > 0.25f
                ? target.velocity.ToRotation() + MathHelper.Pi + Main.rand.NextFloat(-0.45f, 0.45f)
                : Main.rand.NextFloat(MathHelper.TwoPi);

            Vector2 warpOffset = behindAngle.ToRotationVector2() * 125f;
            projectile.Center = target.Center + warpOffset;

            Vector2 dashDir = (target.Center - projectile.Center).SafeNormalize(Vector2.UnitX);
            projectile.velocity = dashDir * 19f;

            projectile.ai[0] = 0f;
            projectile.ai[1]++;
            projectile.netUpdate = true;
            return true;
        }

        private static void ReturnToOwner(Projectile projectile)
        {
            Player owner = Main.player[projectile.owner];
            if (!owner.active || owner.dead)
            {
                projectile.Kill();
                return;
            }

            Vector2 toOwner = owner.Center - projectile.Center;
            float dist = toOwner.Length();
            if (dist < 28f)
            {
                projectile.Kill();
                return;
            }

            Vector2 desiredVelocity = toOwner.SafeNormalize(Vector2.UnitX) * 20f;
            projectile.velocity = Vector2.Lerp(projectile.velocity, desiredVelocity, 0.18f);
        }

        private static NPC FindNearestTarget(Vector2 origin, float maxRange, int excludeNpcIndex)
        {
            NPC closest = null;
            float bestDistSq = maxRange * maxRange;

            for (int i = 0; i < Main.maxNPCs; i++)
            {
                if (i == excludeNpcIndex)
                    continue;

                NPC npc = Main.npc[i];
                if (!npc.active || !npc.CanBeChasedBy())
                    continue;

                float distSq = Vector2.DistanceSquared(origin, npc.Center);
                if (distSq < bestDistSq)
                {
                    bestDistSq = distSq;
                    closest = npc;
                }
            }

            return closest;
        }

        private static void SpawnWarpBurst(Vector2 center, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 vel = Main.rand.NextVector2CircularEdge(4.5f, 4.5f) * Main.rand.NextFloat(0.6f, 1.3f);
                int dustType = i % 3 == 0 ? DustID.ShadowbeamStaff : DustID.Electric;
                Dust d = Dust.NewDustPerfect(center, dustType, vel, 100, default, 1.25f);
                d.noGravity = true;
            }
        }
    }

    public class ZapinatorDropGlobalNPC : GlobalNPC
    {
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type == NPCID.Plantera)
            {
                // В классике падает напрямую с босса (1/80 = 1.25%)
                npcLoot.Add(ItemDropRule.ByCondition(
                    new Conditions.NotExpert(),
                    ModContent.ItemType<Zapinator>(),
                    80
                ));
            }
        }
    }

    public class ZapinatorBagGlobalItem : GlobalItem
    {
        public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
        {
            if (item.type == ItemID.PlanteraBossBag)
            {
                // В эксперте/мастере падает из мешка Плантеры (1/80 = 1.25%)
                itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<Zapinator>(), 80));
            }
        }
    }

    // Нереализованные сундуки-ловушки (в ванилле существуют только как стили тайлов 441 и 468 без ItemID)
    public abstract class UnimplementedTrappedChestItem : ModItem
    {
        protected abstract int TileType { get; }
        protected abstract int PlaceStyle { get; }
        protected abstract int VanillaIconItemId { get; }

        public override string Texture => $"Terraria/Images/Item_{VanillaIconItemId}";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(TileType, PlaceStyle);
            Item.width = 26;
            Item.height = 22;
            Item.value = Item.sellPrice(silver: 1);
            Item.rare = ItemRarityID.White;
        }
    }

    public class TrappedLockedGoldChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 2;
        protected override int VanillaIconItemId => ItemID.GoldChest;
    }

    public class TrappedLockedShadowChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 4;
        protected override int VanillaIconItemId => ItemID.ShadowChest;
    }

    public class TrappedBarrel : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 5;
        protected override int VanillaIconItemId => ItemID.Barrel;
    }

    public class TrappedTrashCan : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 6;
        protected override int VanillaIconItemId => ItemID.TrashCan;
    }

    public class TrappedLockedJungleChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 23;
        protected override int VanillaIconItemId => ItemID.JungleChest;
    }

    public class TrappedLockedCorruptionChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 24;
        protected override int VanillaIconItemId => ItemID.CorruptionChest;
    }

    public class TrappedLockedCrimsonChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 25;
        protected override int VanillaIconItemId => ItemID.CrimsonChest;
    }

    public class TrappedLockedHallowedChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 26;
        protected override int VanillaIconItemId => ItemID.HallowedChest;
    }

    public class TrappedLockedIceChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers; // 441
        protected override int PlaceStyle => 27;
        protected override int VanillaIconItemId => ItemID.IceChest;
    }

    public class TrappedDeadMansChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers2; // 468
        protected override int PlaceStyle => 4;
        protected override int VanillaIconItemId => ItemID.DeadMansChest;
    }

    public class TrappedLockedDesertChest : UnimplementedTrappedChestItem
    {
        protected override int TileType => TileID.FakeContainers2; // 468
        protected override int PlaceStyle => 13;
        protected override int VanillaIconItemId => ItemID.DesertChest;
    }

    public class UnimplementedTrappedChestGlobalTile : GlobalTile
    {
        public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
        {
            if (fail || effectOnly || noItem || Main.netMode == NetmodeID.MultiplayerClient)
                return;

            if (type != TileID.FakeContainers && type != TileID.FakeContainers2)
                return;

            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX % 36 != 0 || tile.TileFrameY != 0)
                return;

            int style = tile.TileFrameX / 36;
            int dropItem = 0;

            if (type == TileID.FakeContainers)
            {
                dropItem = style switch
                {
                    2 => ModContent.ItemType<TrappedLockedGoldChest>(),
                    4 => ModContent.ItemType<TrappedLockedShadowChest>(),
                    5 => ModContent.ItemType<TrappedBarrel>(),
                    6 => ModContent.ItemType<TrappedTrashCan>(),
                    23 => ModContent.ItemType<TrappedLockedJungleChest>(),
                    24 => ModContent.ItemType<TrappedLockedCorruptionChest>(),
                    25 => ModContent.ItemType<TrappedLockedCrimsonChest>(),
                    26 => ModContent.ItemType<TrappedLockedHallowedChest>(),
                    27 => ModContent.ItemType<TrappedLockedIceChest>(),
                    _ => 0
                };
            }
            else if (type == TileID.FakeContainers2)
            {
                dropItem = style switch
                {
                    4 => ModContent.ItemType<TrappedDeadMansChest>(),
                    13 => ModContent.ItemType<TrappedLockedDesertChest>(),
                    _ => 0
                };
            }

            if (dropItem > 0)
            {
                noItem = true;
                Item.NewItem(new EntitySource_TileBreak(i, j), i * 16, j * 16, 32, 32, dropItem);
            }
        }
    }
}
