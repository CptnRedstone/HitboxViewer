using BepInEx;
using System;
using System.ComponentModel;
using System.Security;
using System.Security.Permissions;
using UnityEngine;

#pragma warning disable CS0618

[module: UnverifiableCode]
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]

namespace HitboxViewer;

[Description("Hello Dataminer! Here's my source code: https://github.com/CptnRedstone/HitboxViewer")]
[BepInPlugin("CaptainRedstone.HitboxViewer", "HitboxViewer", "1.0.0")]
/*TODO
 - Terrain
   - Geo
   - Background walls
   - Spear poles
 - Extension at world edge
 - TerrainCurves
 - Ropes
 - Shortcuts not correct?
 - What's a SuperSlope?! CurvedSlope?!
 - Line sprite list is leaking... Hook room.initiatesprites and use the leaser?
*/

public partial class HitboxViewer : BaseUnityPlugin
{
    public static HitboxViewer modInstance;
    public static HitboxViewerOptions optionsInstance;
    public static CircleSprites circleSpritesInstance;
    public static TileSprites tileSpritesInstance;
    public static class HitboxViewerConstants
    {
        public static float pixelsPerTile = 20f;
        public static Vector2 superMegaEvilAliasingFix = new(0.5f, 0.5f);
    }
    public HitboxViewer()
    {
        try
        {
            optionsInstance = new HitboxViewerOptions();
            circleSpritesInstance = new CircleSprites();
            tileSpritesInstance = new TileSprites();
        }
        catch (Exception ex) { Logger.LogFatal(ex); }
    }
    public static void LogDebug  (object data) { modInstance.Logger.LogDebug  (data); }
    public static void LogInfo   (object data) { modInstance.Logger.LogInfo   (data); }
    public static void LogMessage(object data) { modInstance.Logger.LogMessage(data); }
    public static void LogWarning(object data) { modInstance.Logger.LogWarning(data); }
    public static void LogError  (object data) { modInstance.Logger.LogError  (data); }
    public static void LogFatal  (object data) { modInstance.Logger.LogFatal  (data); }
    private void OnEnable()
    {
        modInstance = this;
        On.RainWorld.OnModsInit += On_RainWorld_OnModsInit;
    }
    private bool AlreadyInit;
    private void On_RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);
        if (AlreadyInit) return;
        try
        {
            MachineConnector.SetRegisteredOI("CaptainRedstone.HitboxViewer", optionsInstance);

            On.RoomCamera.ClearAllSprites += RoomCamera_ClearAllSprites;
            On.RoomCamera.ctor += RoomCamera_ctor;
            On.ProcessManager.Update += ProcessManager_Update;

            circleSpritesInstance.InitCircleSprites();
            tileSpritesInstance.InitTileSprites();

            AlreadyInit = true;
        }
        catch (Exception ex) { LogFatal(ex); }
    }

    private void ProcessManager_Update(On.ProcessManager.orig_Update orig, ProcessManager self, float deltaTime)
    {
        orig(self, deltaTime);
        if (Input.GetKeyDown(optionsInstance.AllHitboxesKeybind.Value))
        {
            optionsInstance.EnableAllHitboxes.Value = !optionsInstance.EnableAllHitboxes.Value;
        }
    }
    private void RoomCamera_ClearAllSprites(On.RoomCamera.orig_ClearAllSprites orig, RoomCamera self)
    {
        orig(self);
        if (CameraContainer.container != null)
        {
            CameraContainer.container.RemoveAllChildren();
            CameraContainer.container.RemoveFromContainer();
            CameraContainer.container = null;
        }
    }
    private void RoomCamera_ctor(On.RoomCamera.orig_ctor orig, RoomCamera self, RainWorldGame game, int cameraNumber)
    {
        orig(self, game, cameraNumber);
        if (CameraContainer.container == null)
        {
            CameraContainer.container = new FContainer { };
            Futile.stage.AddChild(CameraContainer.container);
            CameraContainer.camera = self;

            //Enable this if your name starts with S and ends in hrub. Also 
            /*CameraContainer.container.AddChild(new FSprite("pixel")
            {
                height = 9999f,
                width = 9999f,
                color = new(0f, 0f, 0f),
            });*/
        }
    }
    public static class CameraContainer
    {
        public static FContainer container;
        public static RoomCamera camera;
    }
}
