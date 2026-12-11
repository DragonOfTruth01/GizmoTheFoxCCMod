using Nickel;
using Nickel.Common;
using HarmonyLib;
using DragonOfTruth01.GizmoTheFoxCCMod.Cards;
using DragonOfTruth01.GizmoTheFoxCCMod.Artifacts;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using System;
using System.Collections.Generic;

namespace DragonOfTruth01.GizmoTheFoxCCMod;

public sealed class ModEntry : SimpleMod
{
    internal static ModEntry Instance { get; private set; } = null!;
    internal IKokoroApi.IV2 KokoroApi { get; }
    internal readonly Harmony Harmony;
    internal ILocalizationProvider<IReadOnlyList<string>> AnyLocalizations { get; }
    internal ILocaleBoundNonNullLocalizationProvider<IReadOnlyList<string>> Localizations { get; }

    // Card Frames
    internal ISpriteEntry GizmoTheFoxCCMod_Character_CardFrame { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_CardOverlaySpellCommon { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_CardOverlaySpellUncommon { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_CardOverlaySpellRare { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_CardOverlaySpellCantrip { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Potion_CardOverlay { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ShimmeringPotion_CardOverlay { get; }

    // Character Panel
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Panel { get; }

    // Custom Card Arts
    internal ISpriteEntry GizmoTheFoxCCMod_Character_DefaultCardBG { get; }

    // Common Cards
    internal ISpriteEntry GizmoTheFoxCCMod_CardEvocationBG { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardPrestidigitationBGTop { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardPrestidigitationBGBottom { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardPrestidigitationBGTopCondensed { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardPrestidigitationBGBottomCondensed { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardCreateManaBladesBG { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardDiametricDecoctionBG { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardDiametricDecoctionBGTop { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardDiametricDecoctionBGBottom { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardDiametricDecoctionBGTopSplit { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_CardDiametricDecoctionBGBottomSplit { get; }

    // Potion Cards
    internal ISpriteEntry GizmoTheFoxCCMod_CardSpaceGradeSealantBG { get; }

    // Starter Artifacts
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactResiduumPouch { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactResiduumPouchDisabled { get; }

    // Common Artifacts
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactArcanePrism { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactRestorativeSolute { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactRestorativeSoluteDisabled { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactBismuthCrown { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactElementalRadiometer { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactPlasmaGlobe { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactWandOfChaos { get; }

    // Boss Artifacts
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactResiduumSatchel { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactResiduumSatchelDisabled { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactPotionBelt { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ArtifactSorcerersDynamo { get; }

    // Animation Sprites
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Neutral_0 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Neutral_1 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Neutral_2 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Neutral_3 { get; }

    internal ISpriteEntry GizmoTheFoxCCMod_Character_Mini_0 { get; }

    internal ISpriteEntry GizmoTheFoxCCMod_Character_Squint_0 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Squint_1 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Squint_2 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Squint_3 { get; }

    internal ISpriteEntry GizmoTheFoxCCMod_Character_GameOver_0 { get; }

    internal ISpriteEntry GizmoTheFoxCCMod_Character_SideEye_0 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_SideEye_1 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_SideEye_2 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_SideEye_3 { get; }

    internal ISpriteEntry GizmoTheFoxCCMod_Character_Smirk_0 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Smirk_1 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Smirk_2 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Smirk_3 { get; }

    internal ISpriteEntry GizmoTheFoxCCMod_Character_Smug_0 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Smug_1 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Smug_2 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Character_Smug_3 { get; }

    // Custom Action Icons
    internal ISpriteEntry GizmoTheFoxCCMod_Earth { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Wind { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Fire { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Water { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneEarth { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneWind { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneFire { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneWater { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneRandom { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneEarthAndWater { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneWaterAndEarth { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneWindAndFire { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AttuneFireAndWind { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AddCantrip2 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AddCantrip4 { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AddCantripA { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AddCantripB { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AddCantripRandom { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_AddCantripRandomB { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_stoneConstructSmall { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_imbuedStoneConstructSmall { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Potion { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_ShimmeringPotion { get; }

    // Custom Midrow Icons
    internal ISpriteEntry GizmoTheFoxCCMod_stoneConstruct { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_imbuedStoneConstruct { get; }

    // Custom Status Icons
    internal ISpriteEntry GizmoTheFoxCCMod_Attunement { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Absorb { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Accumulate { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_Zephyr { get; }
    internal ISpriteEntry GizmoTheFoxCCMod_EnemyMissingHull { get; }

    // Custom Trait Icons
    internal ISpriteEntry GizmoTheFoxCCMod_Immutable { get; }

    // Custom Decks
    internal IDeckEntry GizmoTheFoxCCMod_Character_Deck { get; }
    internal IDeckEntry GizmoTheFoxCCMod_Potion_Deck { get; }

    // Custom Statuses
    internal IStatusEntry Attunement { get; }
    internal IStatusEntry Absorb { get; }
    internal IStatusEntry Accumulate { get; }
    internal IStatusEntry Zephyr { get; }
    internal IStatusEntry AttunementCount { get; }
    internal IStatusEntry EnemyMissingHull { get; }

    // Custom Traits
    internal ICardTraitEntry Immutable { get; }

    // Card List Definitions
    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_Character_GeneratedCard_Types { get; } = [
        typeof(CardTremor),
        typeof(CardGust),
        typeof(CardFlare),
        typeof(CardWhirlpool),
        typeof(CardManaBladeFire),
        typeof(CardManaBladeIce),
        typeof(CardDischargedCapacitor),
        typeof(CardMaceOfSeasonsWinter),
        typeof(CardMaceOfSeasonsSpring),
        typeof(CardMaceOfSeasonsSummer),
        typeof(CardMaceOfSeasonsAutumn)
    ];

    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_Character_CommonCard_Types { get; } = [
        typeof(CardHomunculus),
        typeof(CardAbsorbElements),
        typeof(CardCreateManaBlades),
        typeof(CardDiametricDecoction),
        typeof(CardEvocation),
        typeof(CardSteamEngine),
        typeof(CardFlutter),
        typeof(CardMagicMissile),
        typeof(CardPrestidigitation),
        typeof(CardSeaQuake)
    ];

    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_Character_UncommonCard_Types { get; } = [
        typeof(CardDimensionalStorage),
        typeof(CardArcaneCapacitor),
        typeof(CardChromaticOrb),
        typeof(CardFermentedTincture),
        typeof(CardForage),
        typeof(CardImbue),
        typeof(CardQuickBrew),
        typeof(CardWildMagic)
    ];

    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_Character_RareCard_Types { get; } = [
        typeof(CardConjureMaceOfSeasons),
        typeof(CardDarkLightning),
        typeof(CardLeylineTapping),
        typeof(CardPrismaticWall),
        typeof(CardSeizeTime),
        typeof(CardShimmeringSolution)
    ];

    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_Potion_Types { get; } = [
        typeof(CardAlchemistsFire),
        typeof(CardAlchemistsFrost),
        typeof(CardBarrierPotion),
        typeof(CardBerserkerPotion),
        typeof(CardFlashbang),
        typeof(CardPotionOfAether),
        typeof(CardPotionOfAgility),
        typeof(CardPotionOfHaste),
        typeof(CardPotionOfLeaping),
        typeof(CardPotionOfStrength),
        typeof(CardPotionOfSwiftness),
        typeof(CardPotionOfThorns),
        typeof(CardReflexPotion),
        typeof(CardSpaceGradeSealant),
        typeof(CardTimeImmurement)
    ];

    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_Shimmering_Potion_Types { get; } = [
        typeof(CardAlchemistsDecay),
        typeof(CardCausticBrew),
        typeof(CardDuplicationPotion),
        typeof(CardElixirOfCacophony),
        typeof(CardElixirOfMight),
        typeof(CardPotionOfChaos),
        typeof(CardPotionOfFireBreath),
        typeof(CardPotionOfForesight),
        typeof(CardPotionOfFortification),
        typeof(CardPotionOfThePhoenix),
        typeof(CardPotionOfInvincibility),
        typeof(CardDisplacerPotion),
        typeof(CardIlluminatorPotion),
        typeof(CardQuickstepElixir),
        typeof(CardVolatileCatalyst)
    ];

    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_Character_ExeCard_Types { get; } = [
        typeof(CardGizmoEXE)
    ];

    // Combine all the lists into a single object for reference
    internal static IEnumerable<Type> GizmoTheFoxCCMod_AllCard_Types = [
        .. GizmoTheFoxCCMod_Character_GeneratedCard_Types,
        .. GizmoTheFoxCCMod_Character_CommonCard_Types,
        .. GizmoTheFoxCCMod_Character_UncommonCard_Types,
        .. GizmoTheFoxCCMod_Character_RareCard_Types,
        .. GizmoTheFoxCCMod_Potion_Types,
        .. GizmoTheFoxCCMod_Shimmering_Potion_Types,
        .. GizmoTheFoxCCMod_Character_ExeCard_Types
    ];

    // Define our artifact lists
    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_StarterArtifact_Types { get; } = [
        typeof(ArtifactPotionBelt),
        typeof(ArtifactResiduumPouch),
        typeof(ArtifactSorcerersDynamo)
    ];

    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_CommonArtifact_Types { get; } = [
        typeof(ArtifactArcanePrism),
        typeof(ArtifactBismuthCrown),
        typeof(ArtifactElementalRadiometer),
        typeof(ArtifactPlasmaGlobe),
        typeof(ArtifactRestorativeSolute),
        typeof(ArtifactWandOfChaos)
    ];

    internal static IReadOnlyList<Type> GizmoTheFoxCCMod_BossArtifact_Types { get; } = [
        typeof(ArtifactResiduumSatchel)
    ];

    // Combine all the artifacts into a single list
    internal static IEnumerable<Type> GizmoTheFoxCCMod_AllArtifact_Types = [
        .. GizmoTheFoxCCMod_StarterArtifact_Types,
        .. GizmoTheFoxCCMod_CommonArtifact_Types,
        .. GizmoTheFoxCCMod_BossArtifact_Types
    ];


    public ModEntry(IPluginPackage<IModManifest> package, IModHelper helper, ILogger logger) : base(package, helper, logger)
    {
        Instance = this;

        KokoroApi = helper.ModRegistry.GetApi<IKokoroApi>("Shockah.Kokoro")!.V2;

        Harmony = new Harmony("DragonOfTruth01.GizmoTheFoxCCMod");

        // This can be done in place of all Instance.Harmony.Patch() calls in class constructors.
        // However, this will case your IDE/text editor to think the function is unused (since 
        // the patch hasn't been given visibility via constructor). This is expected behavior.
        Harmony.PatchAll();

        // Setup localization support
        AnyLocalizations = new JsonLocalizationProvider(
            tokenExtractor: new SimpleLocalizationTokenExtractor(),
            localeStreamFunction: locale => package.PackageRoot.GetRelativeFile($"i18n/{locale}.json").OpenRead()
        );
        Localizations = new MissingPlaceholderLocalizationProvider<IReadOnlyList<string>>(
            new CurrentLocaleOrEnglishLocalizationProvider<IReadOnlyList<string>>(AnyLocalizations)
        );

        // Card Frames
        GizmoTheFoxCCMod_Character_CardFrame = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_cardframe.png"));
        GizmoTheFoxCCMod_Character_CardOverlaySpellCommon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_cardframe_spell_common.png"));
        GizmoTheFoxCCMod_Character_CardOverlaySpellUncommon = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_cardframe_spell_uncommon.png"));
        GizmoTheFoxCCMod_Character_CardOverlaySpellRare = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_cardframe_spell_rare.png"));
        GizmoTheFoxCCMod_Character_CardOverlaySpellCantrip = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_cardframe_spell_cantrip.png"));
        GizmoTheFoxCCMod_Potion_CardOverlay = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_potion_cardframe.png"));
        GizmoTheFoxCCMod_ShimmeringPotion_CardOverlay = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_shimmeringpotion_cardframe.png"));

        // Character Panel
        GizmoTheFoxCCMod_Character_Panel = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_panel.png"));

        // Custom Card Arts
        GizmoTheFoxCCMod_Character_DefaultCardBG = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/GizmoTheFoxCCMod_character_cardbackground.png"));

        // Common Cards
        GizmoTheFoxCCMod_CardEvocationBG = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardEvocationBG.png"));
        GizmoTheFoxCCMod_CardPrestidigitationBGTop = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardPrestidigitationBGTop.png"));
        GizmoTheFoxCCMod_CardPrestidigitationBGBottom = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardPrestidigitationBGBottom.png"));
        GizmoTheFoxCCMod_CardPrestidigitationBGTopCondensed = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardPrestidigitationBGTopCondensed.png"));
        GizmoTheFoxCCMod_CardPrestidigitationBGBottomCondensed = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardPrestidigitationBGBottomCondensed.png"));
        GizmoTheFoxCCMod_CardCreateManaBladesBG = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardCreateManaBladesBG.png"));
        GizmoTheFoxCCMod_CardDiametricDecoctionBG = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardDiametricDecoctionBG.png"));
        GizmoTheFoxCCMod_CardDiametricDecoctionBGTop = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardDiametricDecoctionBGTop.png"));
        GizmoTheFoxCCMod_CardDiametricDecoctionBGBottom = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardDiametricDecoctionBGBottom.png"));
        GizmoTheFoxCCMod_CardDiametricDecoctionBGTopSplit = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardDiametricDecoctionBGTopSplit.png"));
        GizmoTheFoxCCMod_CardDiametricDecoctionBGBottomSplit = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/common/GizmoTheFoxCCMod_CardDiametricDecoctionBGBottomSplit.png"));

        // Potion Cards
        GizmoTheFoxCCMod_CardSpaceGradeSealantBG = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/CardBGs/potion/GizmoTheFoxCCMod_CardSpaceGradeSealantBG.png"));

        // Starter Artifacts
        GizmoTheFoxCCMod_ArtifactResiduumPouch = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/starter/residuumPouch.png"));
        GizmoTheFoxCCMod_ArtifactResiduumPouchDisabled = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/starter/residuumPouchDisabled.png"));

        // Common Artifacts
        GizmoTheFoxCCMod_ArtifactArcanePrism = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/common/arcanePrism.png"));
        GizmoTheFoxCCMod_ArtifactRestorativeSolute = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/common/restorativeSolute.png"));
        GizmoTheFoxCCMod_ArtifactRestorativeSoluteDisabled = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/common/restorativeSoluteDisabled.png"));
        GizmoTheFoxCCMod_ArtifactBismuthCrown = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/common/bismuthCrown.png"));
        GizmoTheFoxCCMod_ArtifactElementalRadiometer = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/common/elementalRadiometer.png"));
        GizmoTheFoxCCMod_ArtifactPlasmaGlobe = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/common/plasmaGlobe.png"));
        GizmoTheFoxCCMod_ArtifactWandOfChaos = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/common/wandOfChaos.png"));

        // Boss Artifacts
        GizmoTheFoxCCMod_ArtifactResiduumSatchel = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/boss/residuumSatchel.png"));
        GizmoTheFoxCCMod_ArtifactResiduumSatchelDisabled = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/boss/residuumSatchelDisabled.png"));
        GizmoTheFoxCCMod_ArtifactPotionBelt = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/boss/potionBelt.png"));
        GizmoTheFoxCCMod_ArtifactSorcerersDynamo = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/artifact/boss/sorcerersDynamo.png"));

        // Animation Sprites
        GizmoTheFoxCCMod_Character_Neutral_0 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_neutral_0.png"));
        GizmoTheFoxCCMod_Character_Neutral_1 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_neutral_1.png"));
        GizmoTheFoxCCMod_Character_Neutral_2 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_neutral_2.png"));
        GizmoTheFoxCCMod_Character_Neutral_3 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_neutral_3.png"));

        GizmoTheFoxCCMod_Character_Mini_0 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_mini_0.png"));

        GizmoTheFoxCCMod_Character_Squint_0 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_squint_0.png"));
        GizmoTheFoxCCMod_Character_Squint_1 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_squint_1.png"));
        GizmoTheFoxCCMod_Character_Squint_2 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_squint_2.png"));
        GizmoTheFoxCCMod_Character_Squint_3 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_squint_3.png"));

        GizmoTheFoxCCMod_Character_GameOver_0 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_gameover_0.png"));

        GizmoTheFoxCCMod_Character_SideEye_0 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_sideeye_0.png"));
        GizmoTheFoxCCMod_Character_SideEye_1 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_sideeye_1.png"));
        GizmoTheFoxCCMod_Character_SideEye_2 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_sideeye_2.png"));
        GizmoTheFoxCCMod_Character_SideEye_3 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_sideeye_3.png"));

        GizmoTheFoxCCMod_Character_Smirk_0 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_smirk_0.png"));
        GizmoTheFoxCCMod_Character_Smirk_1 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_smirk_1.png"));
        GizmoTheFoxCCMod_Character_Smirk_2 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_smirk_2.png"));
        GizmoTheFoxCCMod_Character_Smirk_3 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_smirk_3.png"));

        GizmoTheFoxCCMod_Character_Smug_0 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_smug_0.png"));
        GizmoTheFoxCCMod_Character_Smug_1 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_smug_1.png"));
        GizmoTheFoxCCMod_Character_Smug_2 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_smug_2.png"));
        GizmoTheFoxCCMod_Character_Smug_3 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/character/sprites/GizmoTheFoxCCMod_character_smug_3.png"));

        // Custom Action Icons

        GizmoTheFoxCCMod_Earth = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/earth.png"));
        GizmoTheFoxCCMod_Wind = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/wind.png"));
        GizmoTheFoxCCMod_Fire = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/fire.png"));
        GizmoTheFoxCCMod_Water = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/water.png"));
        GizmoTheFoxCCMod_AttuneEarth = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneEarth.png"));
        GizmoTheFoxCCMod_AttuneWind = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneWind.png"));
        GizmoTheFoxCCMod_AttuneFire = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneFire.png"));
        GizmoTheFoxCCMod_AttuneWater = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneWater.png"));
        GizmoTheFoxCCMod_AttuneRandom = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneRandom.png"));
        GizmoTheFoxCCMod_AttuneEarthAndWater = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneEarthAndWater.png"));
        GizmoTheFoxCCMod_AttuneWaterAndEarth = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneWaterAndEarth.png"));
        GizmoTheFoxCCMod_AttuneWindAndFire = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneWindAndFire.png"));
        GizmoTheFoxCCMod_AttuneFireAndWind = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/attuneFireAndWind.png"));
        GizmoTheFoxCCMod_AddCantrip2 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/addCantrip2.png"));
        GizmoTheFoxCCMod_AddCantrip4 = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/addCantrip4.png"));
        GizmoTheFoxCCMod_AddCantripA = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/addCantripA.png"));
        GizmoTheFoxCCMod_AddCantripB = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/addCantripB.png"));
        GizmoTheFoxCCMod_AddCantripRandom = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/addCantripRandom.png"));
        GizmoTheFoxCCMod_AddCantripRandomB = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/addCantripRandomB.png"));
        GizmoTheFoxCCMod_stoneConstructSmall = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/stoneConstructSmall.png"));
        GizmoTheFoxCCMod_imbuedStoneConstructSmall = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/imbuedStoneConstructSmall.png"));
        GizmoTheFoxCCMod_Potion = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/potion.png"));
        GizmoTheFoxCCMod_ShimmeringPotion = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/action/shimmeringPotion.png"));

        // Custom Midrow Icons

        GizmoTheFoxCCMod_stoneConstruct = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/midrow/stoneConstruct.png"));
        GizmoTheFoxCCMod_imbuedStoneConstruct = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/midrow/imbuedStoneConstruct.png"));

        // Custom Status Icons

        GizmoTheFoxCCMod_Attunement = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/status/attunement.png"));
        GizmoTheFoxCCMod_Absorb = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/status/absorb.png"));
        GizmoTheFoxCCMod_Accumulate = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/status/accumulate.png"));
        GizmoTheFoxCCMod_Zephyr = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/status/zephyr.png"));
        GizmoTheFoxCCMod_EnemyMissingHull = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/status/enemyMissingHull.png"));

        // Custom Trait Icons

        GizmoTheFoxCCMod_Immutable = helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile("assets/trait/immutable.png"));

        // Register Custom Decks

        GizmoTheFoxCCMod_Character_Deck = helper.Content.Decks.RegisterDeck("GizmoTheFoxCCModCharacterDeck", new DeckConfiguration()
        {
            Definition = new DeckDef()
            {
                color = new Color("d1c3ac"),
                titleColor = new Color("000000")
            },

            DefaultCardArt = GizmoTheFoxCCMod_Character_DefaultCardBG.Sprite,
            BorderSprite = GizmoTheFoxCCMod_Character_CardFrame.Sprite,

            Name = AnyLocalizations.Bind(["character", "GizmoTheFoxCCMod_Character", "name"]).Localize,
        });

        // Register the alt starters for the MoreDifficulties mod
        helper.ModRegistry.AwaitApi<IMoreDifficultiesApi>(
            "TheJazMaster.MoreDifficulties",
            new SemanticVersion(1, 3, 0),
            api => api.RegisterAltStarters(
                deck: GizmoTheFoxCCMod_Character_Deck.Deck,
                starterDeck: new StarterDeck
                {
                    artifacts = [
                        new ArtifactResiduumPouch()
                    ],
                    cards = [
                        new CardDiametricDecoction(),
                        new CardMagicMissile()
                    ]
                }

            )
        );  

        GizmoTheFoxCCMod_Potion_Deck = helper.Content.Decks.RegisterDeck("GizmoTheFoxCCModPotionDeck", new DeckConfiguration()
        {
            Definition = new DeckDef()
            {
                color = new Color("ffffff"),

                titleColor = new Color("000000")
            },

            DefaultCardArt = GizmoTheFoxCCMod_Character_DefaultCardBG.Sprite,
            BorderSprite = GizmoTheFoxCCMod_Character_CardFrame.Sprite,

            Name = AnyLocalizations.Bind(["character", "GizmoTheFoxCCMod_Potion", "name"]).Localize,
        });

        // Register Animations
        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = GizmoTheFoxCCMod_Character_Deck.Deck.Key(),

            LoopTag = "neutral",

            Frames = new[]
            {
                GizmoTheFoxCCMod_Character_Neutral_0.Sprite,
                GizmoTheFoxCCMod_Character_Neutral_1.Sprite,
                GizmoTheFoxCCMod_Character_Neutral_2.Sprite,
                GizmoTheFoxCCMod_Character_Neutral_3.Sprite
            }
        });

        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = GizmoTheFoxCCMod_Character_Deck.Deck.Key(),
            LoopTag = "mini",
            Frames = new[]
            {
                GizmoTheFoxCCMod_Character_Mini_0.Sprite
            }
        });

        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = GizmoTheFoxCCMod_Character_Deck.Deck.Key(),
            LoopTag = "squint",
            Frames = new[]
            {
                GizmoTheFoxCCMod_Character_Squint_0.Sprite,
                GizmoTheFoxCCMod_Character_Squint_1.Sprite,
                GizmoTheFoxCCMod_Character_Squint_2.Sprite,
                GizmoTheFoxCCMod_Character_Squint_3.Sprite
            }
        });

        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = GizmoTheFoxCCMod_Character_Deck.Deck.Key(),
            LoopTag = "gameover",
            Frames = new[]
            {
                GizmoTheFoxCCMod_Character_GameOver_0.Sprite,
            }
        });

        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = GizmoTheFoxCCMod_Character_Deck.Deck.Key(),
            LoopTag = "sideeye",
            Frames = new[]
            {
                GizmoTheFoxCCMod_Character_SideEye_0.Sprite,
                GizmoTheFoxCCMod_Character_SideEye_1.Sprite,
                GizmoTheFoxCCMod_Character_SideEye_2.Sprite,
                GizmoTheFoxCCMod_Character_SideEye_3.Sprite,
            }
        });

        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = GizmoTheFoxCCMod_Character_Deck.Deck.Key(),
            LoopTag = "smirk",
            Frames = new[]
            {
                GizmoTheFoxCCMod_Character_Smirk_0.Sprite,
                GizmoTheFoxCCMod_Character_Smirk_1.Sprite,
                GizmoTheFoxCCMod_Character_Smirk_2.Sprite,
                GizmoTheFoxCCMod_Character_Smirk_3.Sprite,
            }
        });

        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = GizmoTheFoxCCMod_Character_Deck.Deck.Key(),
            LoopTag = "smug",
            Frames = new[]
            {
                GizmoTheFoxCCMod_Character_Smug_0.Sprite,
                GizmoTheFoxCCMod_Character_Smug_1.Sprite,
                GizmoTheFoxCCMod_Character_Smug_2.Sprite,
                GizmoTheFoxCCMod_Character_Smug_3.Sprite,
            }
        });
        
        // Register the mod character as a playable character
        helper.Content.Characters.V2.RegisterPlayableCharacter("GizmoTheFoxCCMod_Character", new PlayableCharacterConfigurationV2()
        {
            Deck = GizmoTheFoxCCMod_Character_Deck.Deck,

            Starters = new()
            {
                artifacts = [
                    new ArtifactResiduumPouch()
                ],
                cards = [
                    new CardEvocation(),
                    new CardCreateManaBlades()
                ]
            },

            Description = AnyLocalizations.Bind(["character", "GizmoTheFoxCCMod_Character", "description"]).Localize,

            BorderSprite = GizmoTheFoxCCMod_Character_Panel.Sprite,

            ExeCardType = typeof(CardGizmoEXE)
        });

        // Register Cards
        foreach (var cardType in GizmoTheFoxCCMod_AllCard_Types)
            AccessTools.DeclaredMethod(cardType, nameof(IGizmoTheFoxCCModCard.Register))?.Invoke(null, [helper]);

        // Register Artifacts
        foreach (var artifactType in GizmoTheFoxCCMod_AllArtifact_Types)
            AccessTools.DeclaredMethod(artifactType, nameof(IGizmoTheFoxCCModArtifact.Register))?.Invoke(null, [helper]);

        // Register Custom Statuses
        Attunement = helper.Content.Statuses.RegisterStatus("Attunement", new()
        {
            Definition = new()
            {
                icon = GizmoTheFoxCCMod_Attunement.Sprite,
                color = new("ff687d"),
                isGood = true
            },
            Name = AnyLocalizations.Bind(["status", "Attunement", "name"]).Localize,
            Description = AnyLocalizations.Bind(["status", "Attunement", "description"]).Localize
        });

        Absorb = helper.Content.Statuses.RegisterStatus("Absorb", new()
        {
            Definition = new()
            {
                icon = GizmoTheFoxCCMod_Absorb.Sprite,
                color = new("3068b3"),
                isGood = true,
                affectedByTimestop = true
            },
            Name = AnyLocalizations.Bind(["status", "Absorb", "name"]).Localize,
            Description = AnyLocalizations.Bind(["status", "Absorb", "description"]).Localize
        });

        Zephyr = helper.Content.Statuses.RegisterStatus("Zephyr", new()
        {
            Definition = new()
            {
                icon = GizmoTheFoxCCMod_Zephyr.Sprite,
                color = new("553680"),
                isGood = true,
                affectedByTimestop = true
            },
            Name = AnyLocalizations.Bind(["status", "Zephyr", "name"]).Localize,
            Description = AnyLocalizations.Bind(["status", "Zephyr", "description"]).Localize
        });

        Accumulate = helper.Content.Statuses.RegisterStatus("Accumulate", new()
        {
            Definition = new()
            {
                icon = GizmoTheFoxCCMod_Accumulate.Sprite,
                color = new("6c3baa"),
                isGood = true
            },
            Name = AnyLocalizations.Bind(["status", "Accumulate", "name"]).Localize,
            Description = AnyLocalizations.Bind(["status", "Accumulate", "description"]).Localize
        });

        // Unused status to represent the number of elements attuned
        AttunementCount = helper.Content.Statuses.RegisterStatus("AttunementCount", new()
        {
            Definition = new()
            {
                icon = GizmoTheFoxCCMod_Attunement.Sprite,
                color = new("ff687d"),
                isGood = true
            },
            Name = AnyLocalizations.Bind(["status", "AttunementCount", "name"]).Localize,
            Description = AnyLocalizations.Bind(["status", "AttunementCount", "description"]).Localize
        });

        // Unused status to represent the enemy's missing hull
        EnemyMissingHull = helper.Content.Statuses.RegisterStatus("EnemyMissingHull", new()
        {
            Definition = new()
            {
                icon = GizmoTheFoxCCMod_EnemyMissingHull.Sprite,
                color = new("450606"),
                isGood = false
            },
            Name = AnyLocalizations.Bind(["status", "EnemyMissingHull", "name"]).Localize,
            Description = AnyLocalizations.Bind(["status", "EnemyMissingHull", "description"]).Localize
        });

        // Register Custom Traits
        Immutable = helper.Content.Cards.RegisterTrait("Immutable", new()
        {
            Icon = (_, _) => GizmoTheFoxCCMod_Immutable.Sprite,
            Name = AnyLocalizations.Bind(["trait", "Immutable", "name"]).Localize,
            Tooltips = (_, _) => [
                new GlossaryTooltip($"cardtrait.{Instance.Package.Manifest.UniqueName}::Immutable")
                {
                    Icon = GizmoTheFoxCCMod_Immutable.Sprite,
                    TitleColor = Colors.cardtrait,
                    Title = Localizations.Localize(["trait", "Immutable", "name"]),
                    Description = Localizations.Localize(["trait", "Immutable", "description"]),
                }
            ]
        });
        
        _ = new AbsorbManager();
        _ = new AttunementManager();
        _ = new AccumulateManager();
        _ = new ZephyrManager();
    }
}
