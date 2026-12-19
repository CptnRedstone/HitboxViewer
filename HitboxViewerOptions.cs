using Menu.Remix.MixedUI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HitboxViewer.HitboxViewer;

namespace HitboxViewer;

public class HitboxViewerOptions : OptionInterface
{
    public readonly Configurable<bool> EnableBodyChunks;
    public readonly Configurable<bool> EnableBodyParts;
    public readonly Configurable<bool> EnableLimbs;
    public readonly Configurable<bool> EnableTerrain;
    public readonly Configurable<float> BodyChunkOpacity;
    public readonly Configurable<float> BodyPartOpacity;
    public readonly Configurable<float> LimbOpacity;
    public readonly Configurable<float> TerrainOpacity;
    public readonly Configurable<float> MinSpriteDiameter;
    public readonly Configurable<float> MaxSpriteThickness;
    public readonly Configurable<Color> BodyChunkColor;
    public readonly Configurable<Color> BodyPartColor;
    public readonly Configurable<Color> LimbColor;

    public OpCheckBox EnableBodyChunksCheckbox;
    public OpCheckBox EnableBodyPartsCheckbox;
    public OpCheckBox EnableLimbsCheckbox;
    public OpCheckBox EnableTerrainCheckbox;
    public OpTextBox BodyChunkOpacityTextbox;
    public OpTextBox BodyPartOpacityTextbox;
    public OpTextBox LimbOpacityTextbox;
    public OpTextBox TerrainOpacityTextbox;
    public OpTextBox MinSpriteDiameterTextbox;
    public OpTextBox MaxSpriteThicknessTextbox;
    public OpColorPicker BodyChunkColorPicker;
    public OpColorPicker BodyPartColorPicker;
    public OpColorPicker LimbColorPicker;

    public HitboxViewerOptions()
    {
        EnableBodyChunks = config.Bind("EnableBodyChunks", true);
        EnableBodyParts = config.Bind("EnableBodyParts", true);
        EnableLimbs = config.Bind("EnableLimbs", true);
        EnableTerrain = config.Bind("EnableTerrain", false);
        BodyChunkOpacity = config.Bind("BodyChunkOpacity", 0.25f);
        BodyPartOpacity = config.Bind("BodyPartOpacity", 0.25f);
        LimbOpacity = config.Bind("LimbOpacity", 0.25f);
        TerrainOpacity = config.Bind("TerrainOpacity", 0.25f);
        MinSpriteDiameter = config.Bind("MinSpriteDiameter", 3f);
        MaxSpriteThickness = config.Bind("MaxSpriteThickness", 3f);
        BodyChunkColor = config.Bind("BodyChunkColor", new Color(1f, 0f, 1f));
        BodyPartColor = config.Bind("BodyPartColor", new Color(0f, 1f, 1f));
        LimbColor = config.Bind("LimbColor", new Color(0f, 1f, 0f));
    }
    public override void Initialize()
    {
        var opTab = new OpTab(this, "Options");
        Tabs = [opTab];
        string bodyChunkDescEnd = "\nBodyChunks are what you think of as a \"hitbox\", they collide with terrain and other objects.";
        string bodyPartDescEnd = "\nBodyParts are like BodyChunks except they don't collide with anything other than terrain; they're mostly used for decoration.";
        string limbDescEnd = "\nLimbs are a subset of BodyParts used for seeking out a position, such as gripping terrain or other objects.";
        List <List<List<UIelement>>> UnbuiltPlayerOptions =
        [
            [
                [MinSpriteDiameterTextbox = new OpTextBox(MinSpriteDiameter, new(0f, 0f), 0f) { description = "Sets a minimum size (in pixels) for BodyChunk and BodyPart hitbox graphics, so extremely small sprites aren't effectively invisible." }],
                [new OpLabel(0f, 0f, "Minimum circle sprite diameter") { description = MinSpriteDiameterTextbox.description }],
                [MaxSpriteThicknessTextbox = new OpTextBox(MaxSpriteThickness, new(0f, 0f), 0f) { description = "Sets a maximum thickness (in pixels) for BodyChunk and BodyPart hitbox graphics, so extremely large sprites don't obscure too much of the screen." }],
                [new OpLabel(0f, 0f, "Maximum circle sprite thickness") { description = MaxSpriteThicknessTextbox.description }],
            ],
            [
                [
                    new OpLabel(0f, 0f, "Enable BodyChunks?")                           { description = "Enables visualization of BodyChunks." + bodyChunkDescEnd },
                    EnableBodyChunksCheckbox = new OpCheckBox(EnableBodyChunks, 0f, 0f) { description = "Enables visualization of BodyChunks." + bodyChunkDescEnd },
                    new OpLabel(0f, 0f, "BodyChunk color:")                               { description = "Sets the color for BodyChunks visualizations." + bodyChunkDescEnd },
                    BodyChunkColorPicker = new OpColorPicker(BodyChunkColor, new(0f, 0f)) { description = "Sets the color for BodyChunks visualizations." + bodyChunkDescEnd },
                    new OpLabel(0f, 0f, "BodyChunk thickness:")                                { description = "Sets the thickness of BodyChunk visualizations; 0 is 0%, and 1 is 100%." + bodyChunkDescEnd },
                    BodyChunkOpacityTextbox = new OpTextBox(BodyChunkOpacity, new(0f, 0f), 0f) { description = "Sets the thickness of BodyChunk visualizations; 0 is 0%, and 1 is 100%." + bodyChunkDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Enable BodyParts?")                          { description = "Enables visualization of BodyParts." + bodyPartDescEnd },
                    EnableBodyPartsCheckbox = new OpCheckBox(EnableBodyParts, 0f, 0f) { description = "Enables visualization of BodyParts." + bodyPartDescEnd },
                    new OpLabel(0f, 0f, "BodyPart color:")                              { description = "Sets the color for BodyPart visualizations." + bodyPartDescEnd },
                    BodyPartColorPicker = new OpColorPicker(BodyPartColor, new(0f, 0f)) { description = "Sets the color for BodyPart visualizations." + bodyPartDescEnd },
                    new OpLabel(0f, 0f, "BodyPart thickness:")                               { description = "Sets the thickness of BodyPart visualizations; 0 is 0%, and 1 is 100%." + bodyPartDescEnd },
                    BodyPartOpacityTextbox = new OpTextBox(BodyPartOpacity, new(0f, 0f), 0f) { description = "Sets the thickness of BodyPart visualizations; 0 is 0%, and 1 is 100%." + bodyPartDescEnd },
                ],
                [
                    new OpLabel(0f, 0f, "Enable Limbs?")                      { description = "Enables visualization of Limbs." + limbDescEnd },
                    EnableLimbsCheckbox = new OpCheckBox(EnableLimbs, 0f, 0f) { description = "Enables visualization of Limbs." + limbDescEnd },
                    new OpLabel(0f, 0f, "Limb color:")                          { description = "Sets the color for Limb visualizations." + limbDescEnd },
                    LimbColorPicker = new OpColorPicker(LimbColor, new(0f, 0f)) { description = "Sets the color for Limb visualizations." + limbDescEnd },
                    new OpLabel(0f, 0f, "Limb thickness:")                           { description = "Sets the thickness of Limb visualizations; 0 is 0%, and 1 is 100%." + limbDescEnd },
                    LimbOpacityTextbox = new OpTextBox(LimbOpacity, new(0f, 0f), 0f) { description = "Sets the thickness of Limb visualizations; 0 is 0%, and 1 is 100%." + limbDescEnd },
                ],
            ],
            //[
            //    EnableTerrainCheckbox = new OpCheckBox(EnableTerrain, 0f, 0f) { description = "Enables terrain/geometry since it doesn't always line up with graphics. Looking at you Downpour." },
            //    new OpLabel(0f, 0f, "Enable Terrain?") { description = EnableTerrainCheckbox.description },
            //],
        ];
        opTab.AddItems(BuildRemixElements(UnbuiltPlayerOptions));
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
        float opLabelWeirdLengthFixer = -25f;
        Vector2 opHoldButtonSize = new(75f, 25f);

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
                        currentElement._size.x += opLabelWeirdLengthFixer;
                    }
                    if (currentElement is OpTextBox)
                    {
                        currentElement._size.x = opTextBoxWidth;
                        (currentElement as OpTextBox).accept = OpTextBox.Accept.Float;
                        (currentElement as OpTextBox).maxLength = Mathf.FloorToInt((currentElement.size.x - 20f) / LabelTest.CharMean(bigText: false)); //Apparently Change() doesn't update this. Caused a ton of pain and confusion.
                    }
                    else if (currentElement is OpHoldButton)
                    {
                        currentElement._size = opHoldButtonSize;
                        (currentElement as OpHoldButton).OnPressDone += (UIfocusable) => { currentElement.PlaySound(SoundID.MENU_Continue_From_Sleep_Death_Screen); };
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