using BepInEx;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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
 - Rename mod to "hitbox visualizer"
 - BodyParts
 - Terrain (uhg)
 - THE STUPID REMIX MENU
*/

public partial class HitboxViewer : BaseUnityPlugin
{
    public static HitboxViewer modInstance;
    public static HitboxViewerOptions optionsInstance;
    public static bool IsMeadowEnabled;
    public HitboxViewer()
    {
        try { optionsInstance = new HitboxViewerOptions(); }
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
    private bool IsInit;
    private void On_RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);
        if (IsInit) return;
        try
        {
            MachineConnector.SetRegisteredOI("CaptainRedstone.HitboxViewer", optionsInstance);
            On.BodyChunk.Update += BodyChunk_Update;
            On.RoomCamera.ClearAllSprites += RoomCamera_ClearAllSprites;
            On.RoomCamera.ctor += RoomCamera_ctor;
            On.RainWorldGame.Update += RainWorldGame_Update;
            IsInit = true;
        }
        catch (Exception ex) { LogFatal(ex); }
    }

    private void RainWorldGame_Update(On.RainWorldGame.orig_Update orig, RainWorldGame self)
    {
        for (int i = 0; i < BodyChunkVfxList.Count; i++)
        {
            BodyChunkVfxList[i].bodyChunkVfx.wasUpdated = false;
        }
        orig(self);
        for (int i=0; i<BodyChunkVfxList.Count; i++)
        {
            if (BodyChunkVfxList[i].bodyChunkVfx.wasUpdated == false && !self.GamePaused)
            {
                BodyChunkCwt.Remove(BodyChunkVfxList[i].bodyChunkVfx.owner);
                BodyChunkVfxList[i].bodyChunkVfx.circleSprite.RemoveFromContainer();
                BodyChunkVfxList[i].bodyChunkVfx = null;
                BodyChunkVfxList.Remove(BodyChunkVfxList[i]);
                i--;
            }
        }
    }
    private void BodyChunk_Update(On.BodyChunk.orig_Update orig, BodyChunk self)
    {
        if (!BodyChunkCwt.TryGetValue(self, out _))
        {
            SetBodyChunkVfx(self);
        }
        GetBodyChunkVfx(self).bodyChunkVfx.Update(self);
        orig(self);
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
        }
    }

    public static List<BodyChunkVfxWrapper> BodyChunkVfxList = [];
    public static ConditionalWeakTable<BodyChunk, BodyChunkVfxWrapper> BodyChunkCwt = new();
    public static class CameraContainer
    {
        public static FContainer container;
        public static RoomCamera camera;
    }
    public class BodyChunkVfxWrapper
    {
        public BodyChunkVfx bodyChunkVfx;
    }
    public static void SetBodyChunkVfx(BodyChunk self)
    {
        BodyChunkCwt.GetOrCreateValue(self).bodyChunkVfx = new BodyChunkVfx(self);
        BodyChunkVfxList.Add(GetBodyChunkVfx(self));
    }
    public static BodyChunkVfxWrapper GetBodyChunkVfx(BodyChunk self)
    {
        BodyChunkCwt.TryGetValue(self, out var results);
        return results;
    }
    public class BodyChunkVfx
    {
        public bool wasUpdated = true;
        public BodyChunk owner;
        public FSprite circleSprite;
        public BodyChunkVfx(BodyChunk self)
        {
            owner = self;
            circleSprite = new FSprite("Futile_White")
            {
                width = self.rad * 2f,
                height = self.rad * 2f,
                color = optionsInstance.BodyChunkColor.Value,
                alpha = optionsInstance.BodyChunkOpacity.Value,
                isVisible = true,
                shader = CameraContainer.camera.game.rainWorld.Shaders["VectorCircle"]
            };
            CameraContainer.container.AddChild(circleSprite);
        }
        public void Update(BodyChunk self)
        {
            wasUpdated = true;
            circleSprite.SetPosition(self.pos - CameraContainer.camera.pos);
            circleSprite.isVisible = !self.owner.slatedForDeletetion && self.owner.room == CameraContainer.camera.room;
        }
    }
}
