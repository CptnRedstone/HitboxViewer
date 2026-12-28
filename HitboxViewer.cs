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
 - Terrain
   - Geo
   - Poles
   - Semisolids
   - Background walls
 - TerrainCurves
 - Ropes?

- Put things in their own cs files, uhg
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

            //Circle sprites
            On.BodyChunk.Update += BodyChunk_Update;
            On.BodyPart.Update += BodyPart_Update;
            On.GenericBodyPart.Update += GenericBodyPart_Update;
            On.Limb.Update += Limb_Update;
            On.ShortcutHelper.Update += ShortcutHelper_Update;

            //Line sprites


            //Camera nonsense
            On.RoomCamera.ClearAllSprites += RoomCamera_ClearAllSprites;
            On.RoomCamera.ctor += RoomCamera_ctor;
            On.RainWorldGame.Update += RainWorldGame_Update;
            On.ProcessManager.Update += ProcessManager_Update;
            IsInit = true;
        }
        catch (Exception ex) { LogFatal(ex); }
    }


    private void RainWorldGame_Update(On.RainWorldGame.orig_Update orig, RainWorldGame self)
    {
        for (int i = 0; i < CircleVfxList.Count; i++)
        {
            CircleVfxList[i].CircleVfx.wasUpdated = false;
        }
        orig(self);
        for (int i=0; i<CircleVfxList.Count; i++)
        {
            if (CircleVfxList[i].CircleVfx.wasUpdated == false && !self.GamePaused)
            {
                if (CircleVfxList[i].CircleVfx.bodyChunk is not null) { BodyChunkCwt.Remove(CircleVfxList[i].CircleVfx.bodyChunk); }
                else if (CircleVfxList[i].CircleVfx.bodyPart is not null) { BodyPartCwt.Remove(CircleVfxList[i].CircleVfx.bodyPart); }
                else if (CircleVfxList[i].CircleVfx.shortcutPusher is not null) { ShortcutPusherCwt.Remove(CircleVfxList[i].CircleVfx.shortcutPusher); }
                else { LogWarning("Found a CircleVfx with no registered owner?! This is bad and should be impossible!"); }
                CircleVfxList[i].CircleVfx.circleSprite.RemoveFromContainer();
                CircleVfxList[i].CircleVfx = null;
                CircleVfxList.Remove(CircleVfxList[i]);
                i--;
            }
        }
    }
    private void ProcessManager_Update(On.ProcessManager.orig_Update orig, ProcessManager self, float deltaTime)
    {
        orig(self, deltaTime);
        if (Input.GetKeyDown(optionsInstance.AllHitboxesKeybind.Value))
        {
            optionsInstance.EnableAllHitboxes.Value = !optionsInstance.EnableAllHitboxes.Value;
        }
    }
    private void BodyChunk_Update(On.BodyChunk.orig_Update orig, BodyChunk self)
    {
        orig(self);
        if (!optionsInstance.EnableBodyChunks.Value) { return; }
        if (!BodyChunkCwt.TryGetValue(self, out _))
        {
            SetCircleVfx(self);
        }
        GetCircleVfx(self).CircleVfx.Update();
    }
    private void BodyPart_Update(On.BodyPart.orig_Update orig, BodyPart self)
    {
        orig(self);
        if (!optionsInstance.EnableBodyParts.Value) { return; }
        if (!BodyPartCwt.TryGetValue(self, out _))
        {
            SetCircleVfx(self);
        }
        GetCircleVfx(self).CircleVfx.Update();
    }
    private void GenericBodyPart_Update(On.GenericBodyPart.orig_Update orig, GenericBodyPart self)
    {
        orig(self);
        if (!optionsInstance.EnableBodyParts.Value) { return; }
        if (!BodyPartCwt.TryGetValue(self, out _))
        {
            SetCircleVfx(self);
        }
        GetCircleVfx(self).CircleVfx.Update();
    }
    private void Limb_Update(On.Limb.orig_Update orig, Limb self)
    {
        orig(self);
        if (!optionsInstance.EnableLimbs.Value) { return; }
        if (!BodyPartCwt.TryGetValue(self, out _))
        {
            SetCircleVfx(self, true);
        }
        GetCircleVfx(self).CircleVfx.Update();
    }
    private void ShortcutHelper_Update(On.ShortcutHelper.orig_Update orig, ShortcutHelper self, bool eu)
    {
        orig(self, eu);
        if (!optionsInstance.EnableShortcutPushers.Value) { return; }
        for (int i = 0; i < self.pushers.Count; i++)
        {
            if (!ShortcutPusherCwt.TryGetValue(self.pushers[i], out _))
            {
                SetCircleVfx(self.pushers[i], self);
            }
            GetCircleVfx(self.pushers[i]).CircleVfx.Update();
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
        }
    }


    public static List<CircleVfxWrapper> CircleVfxList = [];
    public static ConditionalWeakTable<BodyChunk, CircleVfxWrapper> BodyChunkCwt = new();
    public static ConditionalWeakTable<BodyPart, CircleVfxWrapper> BodyPartCwt = new();
    public static ConditionalWeakTable<ShortcutHelper.ShortcutPusher, CircleVfxWrapper> ShortcutPusherCwt = new();
    public static class CameraContainer
    {
        public static FContainer container;
        public static RoomCamera camera;
    }
    public class CircleVfxWrapper
    {
        public CircleVfx CircleVfx;
    }
    public static void SetCircleVfx(BodyChunk self)
    {
        BodyChunkCwt.GetOrCreateValue(self).CircleVfx = new CircleVfx(self);
        CircleVfxList.Add(GetCircleVfx(self));
    }
    public static void SetCircleVfx(BodyPart self, bool isLimb = false)
    {
        BodyPartCwt.GetOrCreateValue(self).CircleVfx = new CircleVfx(self, isLimb);
        CircleVfxList.Add(GetCircleVfx(self));
    }
    public static void SetCircleVfx(ShortcutHelper.ShortcutPusher self, ShortcutHelper owner)
    {
        ShortcutPusherCwt.GetOrCreateValue(self).CircleVfx = new CircleVfx(self, owner);
        CircleVfxList.Add(GetCircleVfx(self));
    }
    public static CircleVfxWrapper GetCircleVfx(BodyChunk self)
    {
        BodyChunkCwt.TryGetValue(self, out var results);
        return results;
    }
    public static CircleVfxWrapper GetCircleVfx(BodyPart self)
    {
        BodyPartCwt.TryGetValue(self, out var results);
        return results;
    }
    public static CircleVfxWrapper GetCircleVfx(ShortcutHelper.ShortcutPusher self)
    {
        ShortcutPusherCwt.TryGetValue(self, out var results);
        return results;
    }
    public class CircleVfx
    {
        public bool wasUpdated = true;
        public UpdatableAndDeletable updatableAndDeletable;
        public BodyChunk bodyChunk;
        public BodyPart bodyPart;
        public ShortcutHelper.ShortcutPusher shortcutPusher;
        public FSprite circleSprite;
        public CircleVfx(BodyChunk self)
        {
            updatableAndDeletable = self.owner;
            bodyChunk = self;
            float diameter = Math.Max(optionsInstance.MinCircleSpriteDiameter.Value, self.rad * 2f);
            circleSprite = new FSprite("Futile_White")
            {
                width = diameter,
                height = diameter,
                color = optionsInstance.BodyChunkColor.Value,
                alpha = Math.Min(optionsInstance.BodyChunkThickness.Value / 100f, (optionsInstance.MaxCircleSpriteThickness.Value * 2) / diameter),
                shader = CameraContainer.camera.game.rainWorld.Shaders["VectorCircle"]
            };
            CameraContainer.container.AddChild(circleSprite);
        }
        public CircleVfx(BodyPart self, bool isLimb = false)
        {
            updatableAndDeletable = self.owner.owner;
            bodyPart = self;
            float diameter = Math.Max(optionsInstance.MinCircleSpriteDiameter.Value, self.rad * 2f);
            circleSprite = new FSprite("Futile_White")
            {
                width = diameter,
                height = diameter,
                color = isLimb ? optionsInstance.LimbColor.Value : optionsInstance.BodyPartColor.Value,
                alpha = isLimb ? Math.Min(optionsInstance.BodyPartThickness.Value / 100f, (optionsInstance.MaxCircleSpriteThickness.Value * 2) / diameter)
                               : Math.Min(optionsInstance.LimbThickness.Value / 100f, (optionsInstance.MaxCircleSpriteThickness.Value * 2) / diameter),
                shader = CameraContainer.camera.game.rainWorld.Shaders["VectorCircle"]
            };
            CameraContainer.container.AddChild(circleSprite);
        }
        public CircleVfx(ShortcutHelper.ShortcutPusher self, ShortcutHelper owner)
        {
            updatableAndDeletable = owner;
            shortcutPusher = self;
            float diameter = Math.Max(optionsInstance.MinCircleSpriteDiameter.Value, 20f); //Confession; I have no idea why this is 20f. Maybe I'm misreading it but the condition should be 40f? But 40f is definitely misaligned.
            circleSprite = new FSprite("Futile_White")
            {
                width = diameter,
                height = diameter,
                color = optionsInstance.ShortcutPusherColor.Value,
                alpha = Math.Min(optionsInstance.ShortcutPusherThickness.Value / 100f, (optionsInstance.MaxCircleSpriteThickness.Value * 2) / diameter),
                shader = CameraContainer.camera.game.rainWorld.Shaders["VectorCircle"]
            };
            CameraContainer.container.AddChild(circleSprite);
        }
        public void Update()
        {
            wasUpdated = true;
            circleSprite.isVisible = optionsInstance.EnableAllHitboxes.Value && !updatableAndDeletable.slatedForDeletetion && updatableAndDeletable.room == CameraContainer.camera.room;
            if (bodyChunk is not null)
            {
                circleSprite.SetPosition(bodyChunk.pos - CameraContainer.camera.pos);
            }
            else if (bodyPart is not null)
            {
                circleSprite.SetPosition(bodyPart.pos - CameraContainer.camera.pos);
            }
            else if (shortcutPusher is not null)
            {
                circleSprite.SetPosition(shortcutPusher.pushPos - CameraContainer.camera.pos);
            }
        }
    }
}
