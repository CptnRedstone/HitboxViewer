using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using static HitboxViewer.HitboxViewer;

namespace HitboxViewer;
public class CircleSprites
{
    public void InitCircleSprites()
    {
        try
        {
            On.RainWorldGame.Update += RainWorldGame_Update;
            On.BodyChunk.Update += BodyChunk_Update;
            On.BodyPart.Update += BodyPart_Update;
            On.GenericBodyPart.Update += GenericBodyPart_Update;
            On.Limb.Update += Limb_Update;
            On.ShortcutHelper.Update += ShortcutHelper_Update;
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
        for (int i = 0; i < CircleVfxList.Count; i++)
        {
            CircleVfx circleVfx = CircleVfxList[i].CircleVfx;
            if (circleVfx.wasUpdated == false && !self.GamePaused)
            {
                if (circleVfx.bodyChunk is not null) { BodyChunkCwt.Remove(circleVfx.bodyChunk); }
                else if (circleVfx.bodyPart is not null) { BodyPartCwt.Remove(circleVfx.bodyPart); }
                else if (circleVfx.shortcutPusher is not null) { ShortcutPusherCwt.Remove(circleVfx.shortcutPusher); }
                else { LogWarning("Found a CircleVfx with no registered owner?! This is bad and should be impossible!"); }
                circleVfx.circleSprite.RemoveFromContainer();
                CircleVfxList.Remove(CircleVfxList[i]);
                i--;
            }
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
            ShortcutHelper.ShortcutPusher currentPusher = self.pushers[i];
            if (!ShortcutPusherCwt.TryGetValue(currentPusher, out _))
            {
                SetCircleVfx(currentPusher, self);
            }
            GetCircleVfx(currentPusher).CircleVfx.Update();
        }
    }


    public static List<CircleVfxWrapper> CircleVfxList = [];
    public static ConditionalWeakTable<BodyChunk, CircleVfxWrapper> BodyChunkCwt = new();
    public static ConditionalWeakTable<BodyPart, CircleVfxWrapper> BodyPartCwt = new();
    public static ConditionalWeakTable<ShortcutHelper.ShortcutPusher, CircleVfxWrapper> ShortcutPusherCwt = new();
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
            CameraContainer.container.AddChildAtIndex(circleSprite, 0); //Bit of a back but we want these to basically always render below everything else, so, always add them to the bottom of the list.
        }
        public void Update()
        {
            wasUpdated = true;
            circleSprite.isVisible = optionsInstance.EnableAllHitboxes.Value && !updatableAndDeletable.slatedForDeletetion && updatableAndDeletable.room == CameraContainer.camera.room;
            if (bodyChunk is not null)
            {
                circleSprite.SetPosition(bodyChunk.pos - CameraContainer.camera.pos + HitboxViewerConstants.superMegaEvilAliasingFix);
            }
            else if (bodyPart is not null)
            {
                circleSprite.SetPosition(bodyPart.pos - CameraContainer.camera.pos + HitboxViewerConstants.superMegaEvilAliasingFix);
            }
            else if (shortcutPusher is not null)
            {
                circleSprite.SetPosition(shortcutPusher.pushPos - CameraContainer.camera.pos + HitboxViewerConstants.superMegaEvilAliasingFix);
            }
        }
    }
}
