using Menu.Remix.MixedUI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace HitboxViewer;

public class HitboxViewerOptions : OptionInterface
{
    public Configurable<KeyCode> AllHitboxesKeybind;
    public readonly Configurable<bool> EnableAllHitboxes;
    public readonly Configurable<float> MinCircleSpriteDiameter;
    public readonly Configurable<float> MaxCircleSpriteThickness;
    public readonly Configurable<string> LineSpriteType;
    public readonly List<ListItem> LineSpriteTypes =
    [
        new("Edges", 0),
        new("Wireframe", 1),
        new("Solid", 2),
    ];
    public readonly Configurable<float> LineSpriteOpacity;

    public readonly Configurable<Color> BodyChunkColor;
    public readonly Configurable<float> BodyChunkThickness;
    public readonly Configurable<bool> EnableBodyChunks;
    public readonly Configurable<Color> BodyPartColor;
    public readonly Configurable<float> BodyPartThickness;
    public readonly Configurable<bool> EnableBodyParts;
    public readonly Configurable<Color> LimbColor;
    public readonly Configurable<float> LimbThickness;
    public readonly Configurable<bool> EnableLimbs;

    public readonly Configurable<Color> TileColor;
    public readonly Configurable<float> TileThickness;
    public readonly Configurable<bool> EnableTiles;
    public readonly Configurable<Color> BackgroundWallColor;
    public readonly Configurable<float> BackgroundWallThickness;
    public readonly Configurable<bool> EnableBackgroundWalls;
    public readonly Configurable<Color> SemisolidColor;
    public readonly Configurable<float> SemisolidThickness;
    public readonly Configurable<bool> EnableSemisolids;
    public readonly Configurable<Color> PoleColor;
    public readonly Configurable<float> PoleThickness;
    public readonly Configurable<bool> EnablePoles;
    public readonly Configurable<Color> TerrainCurveColor;
    public readonly Configurable<float> TerrainCurveThickness;
    public readonly Configurable<bool> EnableTerrainCurves;
    public readonly Configurable<Color> ShortcutPusherColor;
    public readonly Configurable<float> ShortcutPusherThickness;
    public readonly Configurable<bool> EnableShortcutPushers;


    public OpHoldButton EnableAllHoldButton;
    public OpHoldButton EnableObjHoldButton;
    public OpHoldButton EnableGeoHoldButton;
    public OpHoldButton EnableNoneHoldButton;

    public OpKeyBinder EnableAllHitboxesKeybinder;
    public OpCheckBox EnableHitboxesCheckbox;
    public OpTextBox MinCircleSpriteDiameterTextbox;
    public OpTextBox MaxCircleSpriteThicknessTextbox;
    public OpComboBox LineSpriteTypeCombobox;
    public OpTextBox LineSpriteOpacityTextbox;

    public OpColorPicker BodyChunkColorPicker;
    public OpTextBox BodyChunkThicknessTextbox;
    public OpCheckBox EnableBodyChunksCheckbox;
    public OpColorPicker BodyPartColorPicker;
    public OpTextBox BodyPartThicknessTextbox;
    public OpCheckBox EnableBodyPartsCheckbox;
    public OpColorPicker LimbColorPicker;
    public OpTextBox LimbThicknessTextbox;
    public OpCheckBox EnableLimbsCheckbox;

    public OpColorPicker TileColorPicker;
    public OpTextBox TileThicknessTextbox;
    public OpCheckBox EnableTilesCheckbox;
    public OpColorPicker BackgroundWallColorPicker;
    public OpTextBox BackgroundWallThicknessTextbox;
    public OpCheckBox EnableBackgroundWallsCheckbox;
    public OpColorPicker SemisolidColorPicker;
    public OpTextBox SemisolidThicknessTextbox;
    public OpCheckBox EnableSemisolidsCheckbox;
    public OpColorPicker PoleColorPicker;
    public OpTextBox PoleThicknessTextbox;
    public OpCheckBox EnablePolesCheckbox;
    public OpColorPicker TerrainCurveColorPicker;
    public OpTextBox TerrainCurveThicknessTextbox;
    public OpCheckBox EnableTerrainCurvesCheckbox;
    public OpColorPicker ShortcutPusherColorPicker;
    public OpTextBox ShortcutPusherThicknessTextbox;
    public OpCheckBox EnableShortcutPushersCheckbox;


    public HitboxViewerOptions()
    {
        const bool defaultEnableObjects = true;
        const bool defaultEnableGeometry = true;
        const float defaultCircleThickness = 25f;
        const float defaultLineThickness = 2f;

        AllHitboxesKeybind = config.Bind("HitboxesKeybind", KeyCode.RightAlt);
        EnableAllHitboxes = config.Bind("EnableHitboxes", true);
        MinCircleSpriteDiameter = config.Bind("MinCircleSpriteDiameter", 3f);
        MaxCircleSpriteThickness = config.Bind("MaxCircleSpriteThickness", 3f);
        LineSpriteType = config.Bind("LineSpriteType", "Edges");
        LineSpriteOpacity = config.Bind("LineSpriteOpacity", 100f);

        BodyChunkColor = config.Bind("BodyChunkColor", new Color(1f, 0f, 1f));
        BodyChunkThickness = config.Bind("BodyChunkThickness", defaultCircleThickness);
        EnableBodyChunks = config.Bind("EnableBodyChunks", defaultEnableObjects);
        BodyPartColor = config.Bind("BodyPartColor", new Color(0f, 1f, 1f));
        BodyPartThickness = config.Bind("BodyPartThickness", defaultCircleThickness);
        EnableBodyParts = config.Bind("EnableBodyParts", defaultEnableObjects);
        LimbColor = config.Bind("LimbColor", new Color(0f, 1f, 0f));
        LimbThickness = config.Bind("LimbThickness", defaultCircleThickness);
        EnableLimbs = config.Bind("EnableLimbs", defaultEnableObjects);

        TileColor = config.Bind("TileColor", new Color(1f, 0f, 1f));
        TileThickness = config.Bind("TileThickness", defaultLineThickness);
        EnableTiles = config.Bind("EnableTiles", defaultEnableGeometry);
        BackgroundWallColor = config.Bind("BackgroundWallColor", new Color(0f, 0f, 1f));
        BackgroundWallThickness = config.Bind("BackgroundWallThickness", defaultLineThickness);
        EnableBackgroundWalls = config.Bind("EnableBackgroundWalls", defaultEnableGeometry);
        SemisolidColor = config.Bind("SemisolidColor", new Color(0f, 1f, 1f));
        SemisolidThickness = config.Bind("SemisolidThickness", defaultLineThickness);
        EnableSemisolids = config.Bind("EnableSemisolids", defaultEnableGeometry);
        PoleColor = config.Bind("PoleColor", new Color(0f, 1f, 0f));
        PoleThickness = config.Bind("PoleThickness", defaultLineThickness);
        EnablePoles = config.Bind("EnablePoles", defaultEnableGeometry);
        TerrainCurveColor = config.Bind("TerrainCurveColor", new Color(1f, 0f, 0f));
        TerrainCurveThickness = config.Bind("TerrainCurveThickness", defaultLineThickness);
        EnableTerrainCurves = config.Bind("EnableTerrainCurves", defaultEnableGeometry);
        ShortcutPusherColor = config.Bind("ShortcutPusherColor", new Color(1f, 1f, 0f));
        ShortcutPusherThickness = config.Bind("ShortcutPusherThickness", defaultCircleThickness);
        EnableShortcutPushers = config.Bind("EnableShortcutPushers", defaultEnableGeometry);
    }

    public void EnableAll(UIfocusable trigger)
    {
        EnableBodyChunksCheckbox.value = "true";
        EnableBodyPartsCheckbox.value = "true";
        EnableLimbsCheckbox.value = "true";

        EnableTilesCheckbox.value = "true";
        EnableBackgroundWallsCheckbox.value = "true";
        EnableSemisolidsCheckbox.value = "true";
        EnablePolesCheckbox.value = "true";
        EnableTerrainCurvesCheckbox.value = "true";
        EnableShortcutPushersCheckbox.value = "true";
    }
    public void EnableObj(UIfocusable trigger)
    {
        EnableBodyChunksCheckbox.value = "true";
        EnableBodyPartsCheckbox.value = "true";
        EnableLimbsCheckbox.value = "true";

        EnableTilesCheckbox.value = "false";
        EnableBackgroundWallsCheckbox.value = "false";
        EnableSemisolidsCheckbox.value = "false";
        EnablePolesCheckbox.value = "false";
        EnableTerrainCurvesCheckbox.value = "false";
        EnableShortcutPushersCheckbox.value = "false";
    }
    public void EnableGeo(UIfocusable trigger)
    {
        EnableBodyChunksCheckbox.value = "false";
        EnableBodyPartsCheckbox.value = "false";
        EnableLimbsCheckbox.value = "false";

        EnableTilesCheckbox.value = "true";
        EnableBackgroundWallsCheckbox.value = "true";
        EnableSemisolidsCheckbox.value = "true";
        EnablePolesCheckbox.value = "true";
        EnableTerrainCurvesCheckbox.value = "true";
        EnableShortcutPushersCheckbox.value = "true";
    }
    public void EnableNone(UIfocusable trigger)
    {
        EnableBodyChunksCheckbox.value = "false";
        EnableBodyPartsCheckbox.value = "false";
        EnableLimbsCheckbox.value = "false";

        EnableTilesCheckbox.value = "false";
        EnableBackgroundWallsCheckbox.value = "false";
        EnableSemisolidsCheckbox.value = "false";
        EnablePolesCheckbox.value = "false";
        EnableTerrainCurvesCheckbox.value = "false";
        EnableShortcutPushersCheckbox.value = "false";
    }

    public override void Initialize()
    {
        var opTab = new OpTab(this, "Options");
        Tabs = [opTab];
        string colorDescStart = "Sets the color for ";
        string colorDescEnd = " visualizations.";
        string thicknessDescStart = "Sets the thickness of ";
        string thicknessDescObjEnd = " visualizations, measured in percent of the circle.";
        string thicknessDescGeoEnd = " visualizations, measured in pixels.";
        string enableDescStart = "Toggles visualization of ";
        string bodyChunkDescEnd = "\nBodyChunks are what you think of as a \"hitbox\", they collide with terrain and other objects.";
        string bodyPartDescEnd = "\nBodyParts are like BodyChunks except they don't collide with anything other than terrain; they're mostly used for decoration.";
        string limbDescEnd = "\nLimbs are a subset of BodyParts used for seeking out a position, such as gripping terrain or other objects.";
        string tileDescEnd = "\n\"Tile\" here refers specifically to grid-mounted, solid 1x1 blocks, and all four slope variants.";
        string backgroundWallDescEnd = "\nBackground walls determine where certain creatures (such as blue lizards) can and can't walk. No, they can't just fly.";
        string semisolidDescEnd = "\nSemisolids are grid-mounted platforms that you can stand on, or fall through by holding down.";
        string poleDescEnd = "\nIf you've made it this far, I get the feeling you already know exactly what a pole is.";
        string terrainCurveDescEnd = "\n\"TerrainCurves\" are smooth, NON-grid-mounted slopes used for Watcher's sand, snow, and dust.";
        string shortcutPusherDescEnd = "\n\"ShortcutPushers\" are what prevent you from entering creature dens, or locked room exits.";
        List <List<List<UIelement>>> UnbuiltPlayerOptions =
        [
            [
                [EnableAllHoldButton = new OpHoldButton(new Vector2(0f, 0f), new Vector2(0f, 0f), "All Hitboxes")],
                [EnableObjHoldButton = new OpHoldButton(new Vector2(0f, 0f), new Vector2(0f, 0f), "Just Objects")],
                [EnableGeoHoldButton = new OpHoldButton(new Vector2(0f, 0f), new Vector2(0f, 0f), "Just Terrain")],
                [EnableNoneHoldButton = new OpHoldButton(new Vector2(0f, 0f), new Vector2(0f, 0f), "Disable All")],
                [new OpLabel(0f, 0f, "Quick settings") { description = "Quick settings" }],
            ],
            [[new OpLabel(0f, 0f, "General settings:", true) { description = "Settings related to the way the mod operates, and renders hitboxes." }]],
            [
                [EnableAllHitboxesKeybinder = new OpKeyBinder(AllHitboxesKeybind, new(0f, 0f), new(0f, 0f), false) { description = "You can set this keybind to toggle whether ALL hitboxes show or not while in-game." }],
                [new OpLabel(0f, 0f, "In-game hitbox toggle") { description = EnableAllHitboxesKeybinder.description }],
                [EnableHitboxesCheckbox = new OpCheckBox(EnableAllHitboxes, 0f, 0f) { description = "Toggles whether or not ALL hitbox visualizations start enabled or disabled when launching the game." }],
                [new OpLabel(0f, 0f, "Hitboxes default on?") { description = EnableHitboxesCheckbox.description }],
            ],
            [
                [MinCircleSpriteDiameterTextbox = new OpTextBox(MinCircleSpriteDiameter, new(0f, 0f), 0f) { description = "Sets a minimum size (in pixels) for circular hitbox graphics, so extremely small hitboxes aren't effectively invisible." }],
                [new OpLabel(0f, 0f, "Circle sprite minimum diameter (px)") { description = MinCircleSpriteDiameterTextbox.description }],
                [MaxCircleSpriteThicknessTextbox = new OpTextBox(MaxCircleSpriteThickness, new(0f, 0f), 0f) { description = "Sets a maximum thickness (in pixels) for circular hitbox graphics, so extremely large hitboxes don't obscure too much of the screen." }],
                [new OpLabel(0f, 0f, "Circle sprite maximum thickness (px)") { description = MaxCircleSpriteThicknessTextbox.description }],
            ],
            [
                [LineSpriteOpacityTextbox = new OpTextBox(LineSpriteOpacity, new(0f, 0f), 0f) { description = "Sets the transparency for line-based hitboxes, measured in percent. Not supported for circular hitboxes, sorry." }],
                [new OpLabel(0f, 0f, "Line sprite opacity (%)") { description = LineSpriteOpacityTextbox.description }],
                [LineSpriteTypeCombobox = new OpComboBox(LineSpriteType, new(0f, 0f), 100f, LineSpriteTypes) { description = "Sets the stylization of polygon-based hitbox visualization. Despite Remix's best efforts." }],
                [new OpLabel(0f, 0f, "Line sprite visualization style") { description = LineSpriteTypeCombobox.description }],
            ],
            [[new OpLabel(0f, 0f, "Object settings:", true) { description = "Settings related to creature and other object hitboxes." }]],
            [
                [
                    new OpLabel(0f, 0f, "BodyChunk color:")                               { description = colorDescStart + "BodyChunk" + colorDescEnd + bodyChunkDescEnd },
                    BodyChunkColorPicker = new OpColorPicker(BodyChunkColor, new(0f, 0f)) { description = colorDescStart + "BodyChunk" + colorDescEnd + bodyChunkDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (%):")                                          { description = thicknessDescStart + "BodyChunk" + thicknessDescObjEnd + bodyChunkDescEnd },
                    BodyChunkThicknessTextbox = new OpTextBox(BodyChunkThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "BodyChunk" + thicknessDescObjEnd + bodyChunkDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                                      { description = enableDescStart + "BodyChunks." + bodyChunkDescEnd },
                    EnableBodyChunksCheckbox = new OpCheckBox(EnableBodyChunks, 0f, 0f) { description = enableDescStart + "BodyChunks." + bodyChunkDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "BodyPart color:")                              { description = colorDescStart + "BodyPart" + colorDescEnd + bodyPartDescEnd },
                    BodyPartColorPicker = new OpColorPicker(BodyPartColor, new(0f, 0f)) { description = colorDescStart + "BodyPart" + colorDescEnd + bodyPartDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (%):")                                        { description = thicknessDescStart + "BodyPart" + thicknessDescObjEnd + bodyPartDescEnd },
                    BodyPartThicknessTextbox = new OpTextBox(BodyPartThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "BodyPart" + thicknessDescObjEnd + bodyPartDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                                    { description = enableDescStart + "BodyParts." + bodyPartDescEnd },
                    EnableBodyPartsCheckbox = new OpCheckBox(EnableBodyParts, 0f, 0f) { description = enableDescStart + "BodyParts." + bodyPartDescEnd },
                ],
            ],
            [
                [
                    new OpLabel(0f, 0f, "Limb color:")                          { description = colorDescStart + "Limb" + colorDescEnd + limbDescEnd },
                    LimbColorPicker = new OpColorPicker(LimbColor, new(0f, 0f)) { description = colorDescStart + "Limb" + colorDescEnd + limbDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (%):")                                { description = thicknessDescStart + "Limb" + thicknessDescObjEnd + limbDescEnd },
                    LimbThicknessTextbox = new OpTextBox(LimbThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "Limb" + thicknessDescObjEnd + limbDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                            { description = enableDescStart + "Limbs." + limbDescEnd },
                    EnableLimbsCheckbox = new OpCheckBox(EnableLimbs, 0f, 0f) { description = enableDescStart + "Limbs." + limbDescEnd },
                ],
            ],
            [[new OpLabel(0f, 0f, "Terrain settings:", true) { description = "Settings related to various forms of physical geometry." }]],
            [
                [
                    new OpLabel(0f, 0f, "Tile color:")                          { description = colorDescStart + "Tile" + colorDescEnd + tileDescEnd },
                    TileColorPicker = new OpColorPicker(TileColor, new(0f, 0f)) { description = colorDescStart + "Tile" + colorDescEnd + tileDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (px):")                               { description = thicknessDescStart + "Tile" + thicknessDescGeoEnd + tileDescEnd },
                    TileThicknessTextbox = new OpTextBox(TileThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "Tile" + thicknessDescGeoEnd + tileDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                            { description = enableDescStart + "Tiles." + tileDescEnd },
                    EnableTilesCheckbox = new OpCheckBox(EnableTiles, 0f, 0f) { description = enableDescStart + "Tiles." + tileDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Background wall color:")                                    { description = colorDescStart + "Background wall" + colorDescEnd + backgroundWallDescEnd },
                    BackgroundWallColorPicker = new OpColorPicker(BackgroundWallColor, new(0f, 0f)) { description = colorDescStart + "Background wall" + colorDescEnd + backgroundWallDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (px):")                                                   { description = thicknessDescStart + "Background wall" + thicknessDescGeoEnd + backgroundWallDescEnd },
                    BackgroundWallThicknessTextbox = new OpTextBox(BackgroundWallThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "Background wall" + thicknessDescGeoEnd + backgroundWallDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                                                { description = enableDescStart + "Background walls." + backgroundWallDescEnd },
                    EnableBackgroundWallsCheckbox = new OpCheckBox(EnableBackgroundWalls, 0f, 0f) { description = enableDescStart + "Background walls." + backgroundWallDescEnd },
                ],
            ],
            [
                [
                    new OpLabel(0f, 0f, "Semisolid color:")                               { description = colorDescStart + "Semisolid" + colorDescEnd + semisolidDescEnd },
                    SemisolidColorPicker = new OpColorPicker(SemisolidColor, new(0f, 0f)) { description = colorDescStart + "Semisolid" + colorDescEnd + semisolidDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (px):")                                         { description = thicknessDescStart + "Semisolid" + thicknessDescGeoEnd + semisolidDescEnd },
                    SemisolidThicknessTextbox = new OpTextBox(SemisolidThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "Semisolid" + thicknessDescGeoEnd + semisolidDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                                      { description = enableDescStart + "Semisolids." + semisolidDescEnd },
                    EnableSemisolidsCheckbox = new OpCheckBox(EnableSemisolids, 0f, 0f) { description = enableDescStart + "Semisolids." + semisolidDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Pole color:")                          { description = colorDescStart + "Pole" + colorDescEnd + poleDescEnd },
                    PoleColorPicker = new OpColorPicker(PoleColor, new(0f, 0f)) { description = colorDescStart + "Pole" + colorDescEnd + poleDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (px):")                               { description = thicknessDescStart + "Pole" + thicknessDescGeoEnd + poleDescEnd },
                    PoleThicknessTextbox = new OpTextBox(PoleThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "Pole" + thicknessDescGeoEnd + poleDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                            { description = enableDescStart + "Poles." + poleDescEnd },
                    EnablePolesCheckbox = new OpCheckBox(EnablePoles, 0f, 0f) { description = enableDescStart + "Poles." + poleDescEnd },
                ],
            ],
            [
                [
                    new OpLabel(0f, 0f, "TerrainCurve color:")                                  { description = colorDescStart + "TerrainCurve" + colorDescEnd + terrainCurveDescEnd },
                    TerrainCurveColorPicker = new OpColorPicker(TerrainCurveColor, new(0f, 0f)) { description = colorDescStart + "TerrainCurve" + colorDescEnd + terrainCurveDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (px):")                                               { description = thicknessDescStart + "TerrainCurve" + thicknessDescGeoEnd + terrainCurveDescEnd },
                    TerrainCurveThicknessTextbox = new OpTextBox(TerrainCurveThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "TerrainCurve" + thicknessDescGeoEnd + terrainCurveDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                                            { description = enableDescStart + "TerrainCurves." + terrainCurveDescEnd },
                    EnableTerrainCurvesCheckbox = new OpCheckBox(EnableTerrainCurves, 0f, 0f) { description = enableDescStart + "TerrainCurves." + terrainCurveDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "ShortcutPusher color:")                                    { description = colorDescStart + "ShortcutPusher" + colorDescEnd + shortcutPusherDescEnd },
                    ShortcutPusherColorPicker = new OpColorPicker(ShortcutPusherColor, new(0f, 0f)) { description = colorDescStart + "ShortcutPusher" + colorDescEnd + shortcutPusherDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Thickness (%):")                                                    { description = thicknessDescStart + "ShortcutPusher" + thicknessDescObjEnd + shortcutPusherDescEnd },
                    ShortcutPusherThicknessTextbox = new OpTextBox(ShortcutPusherThickness, new(0f, 0f), 0f) { description = thicknessDescStart + "ShortcutPusher" + thicknessDescObjEnd + shortcutPusherDescEnd },
                    new OpLabel(0f, 0f, "Enable?")                                                { description = enableDescStart + "ShortcutPushers." + shortcutPusherDescEnd },
                    EnableShortcutPushersCheckbox = new OpCheckBox(EnableShortcutPushers, 0f, 0f) { description = enableDescStart + "ShortcutPushers." + shortcutPusherDescEnd },
                ],
            ],
        ];
        opTab.AddItems(BuildRemixElements(UnbuiltPlayerOptions));

        EnableAllHoldButton.OnPressDone += EnableAll;
        EnableObjHoldButton.OnPressDone += EnableObj;
        EnableGeoHoldButton.OnPressDone += EnableGeo;
        EnableNoneHoldButton.OnPressDone += EnableNone;
    }
    public override void Update()
    {

    }

    public UIelement[] BuildRemixElements(List<List<List<UIelement>>> inputList, bool includeTitle = true)
    { //"I'm glad I'll never have to touch this again" - Me before having to rewrite most of it because OpColorPicker is too FAT.
        static int RealModulo(int dividend, int divisor)
        {
            int remainder = dividend % divisor;               //C#'s % is not a modulo operator, it's a *remainder* operator, which will return negative values if the dividend is negative. That's stupid.
            return remainder + (remainder < 0 ? divisor : 0); //C# also doesn't have a Math.Mod() function to fill the hole created by % not being a true modulo. That's even stupider.
        }

        int firstRealElement = 1; //Don't count the scrollbox as part of the scrollbox contents.
        float verticalBuffer = 5f;
        float horizontalBuffer = 5f;
        float lineBreak = 10f;
        float opTextBoxWidth = 50f;
        float opComboBoxWidth = 100f;
        float opLabelWeirdLengthFixer = 0.9f; //Raise this if text is overlapping with the next horizontal element, lower it if it's too far. 
        Vector2 opHoldButtonSize = new(75f, 25f); //Remix enforces a hard minimum of 24f, 24f for some reason.
        Vector2 opKeybinderSize = new(100f, 30f); //Remix enforces a hard minimum of 30f, 30f for some reason.

        float currentHeight = 0f; //Normally we should start at our target height, but thanks to OpScrollBox we don't *know* what our target height is until AFTER generation.
        UIelement currentElement; //So, start at 0, work into the negatives, then just shove everything up when we're done. This is horrible but I don't see a better option.
        List<UIelement> outputList = [];
        Vector2 scrollBoxEdgePadding = new(34f, 29f); //These magic numbers line up the title with the mod name text on the description screen.
        OpScrollBox scrollBox = new(new Vector2(-14f, -14f), new Vector2(628f, 628f), 0f, hasBack: false) { description = " " }; //More magic numbers, yeah yeah. Ask OpScrollBox where IT got them. This lines the borders up.
        outputList.Add(scrollBox);

        if (includeTitle) { inputList = [.. inputList.Prepend([[new OpLabel(0f, 0f, mod.name + " Options", true)]])]; } //"mod.name" pulls from the modinfo.json.


        //Precursor element config, and apply subrow relative height.
        for (int i = 0; i < inputList.Count; i++)
        {
            for (int j = 0; j < inputList[i].Count; j++)
            {
                float currentSubRowHeight = 0f;
                for (int k = inputList[i][j].Count - 1; k >= 0; k--) //I hate iterating backwards but remix hates making sense, so I guess we're even.
                {
                    currentElement = inputList[i][j][k];
                    if (currentElement is OpLabel)
                    {
                        currentElement._size.x *= opLabelWeirdLengthFixer;
                    }
                    if (currentElement is OpTextBox)
                    {
                        currentElement._size.x = opTextBoxWidth;
                        (currentElement as OpTextBox).accept = OpTextBox.Accept.Float;
                        (currentElement as OpTextBox).maxLength = Mathf.FloorToInt((currentElement.size.x - 20f) / LabelTest.CharMean(bigText: false)); //Apparently Change() doesn't update this. Caused a ton of pain and confusion.
                    }
                    else if (currentElement is OpComboBox)
                    {
                        currentElement._size.x = opComboBoxWidth;
                    }
                    else if (currentElement is OpHoldButton)
                    {
                        currentElement._size = opHoldButtonSize;
                        (currentElement as OpHoldButton).OnPressDone += (UIfocusable) => { currentElement.PlaySound(SoundID.MENU_Continue_From_Sleep_Death_Screen); };
                    }
                    else if (currentElement is OpKeyBinder)
                    {
                        currentElement._size = opKeybinderSize;
                    }
                    currentElement.PosY += currentSubRowHeight;
                    currentSubRowHeight += currentElement.size.y + verticalBuffer + (currentElement is OpLabel && k > 0? lineBreak : 0f);
                }
                currentSubRowHeight -= verticalBuffer;
                for (int k = 0; k < inputList[i][j].Count; k++)
                {
                    inputList[i][j][k].PosY -= currentSubRowHeight;
                }
            }
        }
        currentHeight -= inputList[0][0][0].PosY; //Fixes the first element from offsetting itself WITHOUT giving the subrow spacer an aneurysm.
        //Vertically center subrows and apply mainrow relative height.
        for (int i = 0; i < inputList.Count; i++)
        {
            float maxColumnHeight = 0f;
            currentHeight -= inputList[i].First().First() is OpLabel && i > 0 ? lineBreak : 0f; //Maybe the real torment nexus was the remix menus we made along the way
            for (int j = 0; j < inputList[i].Count; j++) //Find subrow height
            {
                maxColumnHeight = Mathf.Min(maxColumnHeight, inputList[i][j].Last().PosY);
            }
            for (int j = 0; j < inputList[i].Count; j++) //Center subrow and apply row spacing
            {
                for (int k = 0; k < inputList[i][j].Count; k++) //STOP BREAKING
                {
                    currentElement = inputList[i][j][k];
                    currentElement.PosY += (maxColumnHeight - inputList[i][j].Last().PosY) / 2f; //Subrow alignment
                    currentElement.PosY += currentHeight; //Row translation
                }
            }
            currentHeight += maxColumnHeight - verticalBuffer;
        }
        //Apply horizontal spacing.
        for (int i = 0; i < inputList.Count; i++)
        {
            float currentDepth = scrollBoxEdgePadding.x;
            for (int j = 0; j < inputList[i].Count; j++)
            {
                float maxColumnWidth = 0f;
                for (int k = 0; k < inputList[i][j].Count; k++) //Find subrow width
                {
                    currentElement = inputList[i][j][k];
                    maxColumnWidth = Mathf.Max(maxColumnWidth, currentElement.PosX + currentElement.size.x);
                }
                for (int k = 0; k < inputList[i][j].Count; k++) //Apply subrow width
                {
                    inputList[i][j][k].PosX += currentDepth;
                }
                currentDepth += maxColumnWidth + horizontalBuffer;
            }
        }
        //Cleanup and finalization.
        for (int i = 0; i < inputList.Count; i++)
        {
            for (int j = 0; j < inputList[i].Count; j++)
            {
                for (int k = 0; k < inputList[i][j].Count; k++)
                {
                    currentElement = inputList[i][j][k];
                    currentElement.Change();
                    currentElement._AddToScrollBox(scrollBox);
                    outputList.Add(currentElement);
                }
            }
        }


        //Rebind EVERYTHING from scratch because _FocusCandidateCalculate() can't even get STRAIGHT LINES correct.
        List<List<List<UIfocusable>>> keybinderList = [];
        for (int i = 0; i < inputList.Count; i++) //Find our focusables
        {
            List<List<UIfocusable>> tempList = [];
            for (int j = 0; j < inputList[i].Count; j++)
            {
                tempList.Add(inputList[i][j].Where(element => element is UIfocusable).ToList().ConvertAll(element => element as UIfocusable));
            }
            keybinderList.Add([.. tempList.Where(element => element.Count > 0)]);
        }
        keybinderList = [.. keybinderList.Where(element => element.Count > 0)];

        for (int i = 0; i < keybinderList.Count; i++) //Rebind the focusables
        {
            for (int j = 0; j < keybinderList[i].Count; j++)
            {
                for (int k = 0; k < keybinderList[i][j].Count; k++)
                {
                    //Despite writing all of this, looking at it still makes my eyes glaze over.
                    int iDest = RealModulo(i - 1, keybinderList.Count);
                    int jDest = Mathf.Min(j, keybinderList[RealModulo(i - 1, keybinderList.Count)].Count - 1);
                    bool kFlag = k > 0;
                    keybinderList[i][j][k].SetNextFocusable(UIfocusable.NextDirection.Up, keybinderList[kFlag ? i : iDest][kFlag ? j : jDest][kFlag ? k - 1 : Mathf.Max(0, keybinderList[iDest][jDest].Count - 1)]);

                    iDest = RealModulo(i + 1, keybinderList.Count);
                    jDest = Mathf.Min(j, keybinderList[RealModulo(i + 1, keybinderList.Count)].Count - 1);
                    kFlag = k < keybinderList[i][j].Count - 1;
                    keybinderList[i][j][k].SetNextFocusable(UIfocusable.NextDirection.Down, keybinderList[kFlag ? i : iDest][kFlag ? j : jDest][kFlag ? k + 1 : 0]);

                    jDest = RealModulo(j - 1, keybinderList[i].Count);
                    int kDest = (int)Mathf.Round(((float)k / keybinderList[i][j].Count) * keybinderList[i][jDest].Count); //There's really no telling how these are going to be laid out, so, just assume it's roughly even?
                    keybinderList[i][j][k].SetNextFocusable(UIfocusable.NextDirection.Left, keybinderList[i][jDest][kDest]);

                    jDest = RealModulo(j + 1, keybinderList[i].Count);
                    kDest = (int)Mathf.Round(((float)k / keybinderList[i][j].Count) * keybinderList[i][jDest].Count);
                    keybinderList[i][j][k].SetNextFocusable(UIfocusable.NextDirection.Right, keybinderList[i][jDest][kDest]);
                }
            }
        }
        if (keybinderList.Count > 0) //Hack around the braindead scrollbox
        {
            scrollBox.SetNextFocusable(UIfocusable.NextDirection.Left, keybinderList.First().First().First());  //I cannot for the life of me find a single way to cleanly circumvent this idiotic "wrapper bodyblocks everything" issue,
            scrollBox.SetNextFocusable(UIfocusable.NextDirection.Right, keybinderList.First().First().First()); //at least without writing my own version of a scrollbox and quintupling the scope of this function. In all honesty,
            scrollBox.SetNextFocusable(UIfocusable.NextDirection.Up, keybinderList.First().First().First());    //this isn't really a bad workaround, but I got SO CLOSE to perfect behavior, and so many approaches were SO CLOSE to a fix.
        }

        //This is my emotional support scug. Please do not wake him. His functionality was a slog, but I love him anyway.
        currentHeight += verticalBuffer;
        FSprite scugSprite = new("slugcatSleeping") { width = 37f, height = 20f, x = 18.5f, y = 10f};
        OpContainer scugContainer = new(new((scrollBox.size.x - scrollBoxEdgePadding.x) - scugSprite.width, currentHeight))
        { size = new(scugSprite.width, scugSprite.height), description = "He sleeps, for he knows not of the horrors of building a remix menu." };
        scugContainer.container.AddChild(scugSprite);
        scugContainer._AddToScrollBox(scrollBox);
        outputList.Add(scugContainer);
        //OpSimpleButton's minimum height is 4 pixels too tall and I don't see a way to shrink it. I'm completely out of patience to find a fix (if there even is one), so, hardcoded 2-pixel buffer is a feature now I guess.
        OpSimpleButton scugInteractor = new(new(scrollBox.size.x - scrollBoxEdgePadding.x - scugSprite.width - 2f, currentHeight - 2f), new(scugSprite.width + 4f, scugSprite.height + 4f))
        { mute = true, colorEdge = new(0,0,0,0), colorFill = new(0,0,0,0), description = "He sleeps, for he knows not of the horrors of building a remix menu." };
        scugInteractor.bumpBehav.Focused = false; //Because "zero alpha" actually only means "zero alpha unless and until hovered over". Why is doesBackBump not standard?
        scugInteractor.OnPressInit += (UIfocusable) => { scugContainer.PlaySound(SoundID.MENU_Dream_Switch); };
        scugInteractor._AddToScrollBox(scrollBox);
        outputList.Add(scugInteractor);
        if (keybinderList.Count > 0)
        {
            for (int k = 0; k < keybinderList.Last().Last().Count; k++)
            {
                keybinderList.Last().Last()[k].SetNextFocusable(UIfocusable.NextDirection.Right, scugInteractor);
            }
            scugInteractor.SetNextFocusable(UIfocusable.NextDirection.Up, keybinderList[RealModulo(keybinderList.Count - 2, keybinderList.Count)].Last().Last());
            scugInteractor.SetNextFocusable(UIfocusable.NextDirection.Down, keybinderList.First().Last().First());
            scugInteractor.SetNextFocusable(UIfocusable.NextDirection.Left, keybinderList.Last().Last().Last());
            scugInteractor.SetNextFocusable(UIfocusable.NextDirection.Right, keybinderList.Last().First().Last());
        }


        //Dear OpScrollBox... How am I supposed to define the final height of your contents, BEFORE I GENERATE YOU AND YOUR CONTENTS?!
        (outputList[0] as OpScrollBox).contentSize = Mathf.Abs(currentHeight) + (scrollBoxEdgePadding.y * 2) + outputList[firstRealElement].size.y;
        (outputList[0] as OpScrollBox).Change();
        (outputList[0] as OpScrollBox).ScrollToTop(); //WHY ISN'T THIS DEFAULT?!
        for (int i=firstRealElement; i<outputList.Count; i++)
        {
            outputList[i].PosY += Mathf.Max(
                Mathf.Abs(currentHeight) + scrollBoxEdgePadding.y,
                scrollBox.size.y - (scrollBoxEdgePadding.y * 2) - 1f); //Why 1f off? Who knows!
            outputList[i].Change();
        }


        return [.. outputList];
    }
}