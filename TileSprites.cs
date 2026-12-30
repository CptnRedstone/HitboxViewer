using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static HitboxViewer.HitboxViewer;

namespace HitboxViewer;
public class TileSprites
{
    public void InitTileSprites()
    {
        try
        {
            On.RainWorldGame.Update += RainWorldGame_Update;
            On.AbstractRoom.RealizeRoom += AbstractRoom_RealizeRoom;
        }
        catch (Exception ex) { LogFatal(ex); }
    }

    private void RainWorldGame_Update(On.RainWorldGame.orig_Update orig, RainWorldGame self) //Why Update and not GrafUpdate? Because everything else kinda needs to use Update() and I don't want this desyncing.
    {
        orig(self);
        for (int i = 0; i < LineSpriteList.Count; i++)
        {
            LineSprite lineSprite = LineSpriteList[i];
            if (lineSprite.room.abstractRoom.realizedRoom is null)
            {
                lineSprite.lineSprite.RemoveFromContainer();
                LineSpriteList.Remove(LineSpriteList[i]);
                i--;
            }
            else
            {
                LineSpriteList[i].Update();
            }
        }
    }

    private void AbstractRoom_RealizeRoom(On.AbstractRoom.orig_RealizeRoom orig, AbstractRoom self, World world, RainWorldGame game)
    {
        orig(self, world, game);
        if (optionsInstance.EnableSemisolids.Value)
        {
            DrawHorizontal(
                self,
                Room.Tile.TerrainType.Floor, //"Floor" has to be the single worst description for a semisolid that skirts being straight-up incorrect.
                optionsInstance.SemisolidColor.Value,
                optionsInstance.LineSpriteType.Value == "Solid" ? (HitboxViewerConstants.pixelsPerTile / 2f) : optionsInstance.SemisolidThickness.Value,
                1.0f);
        }
        if (optionsInstance.EnableSemisolids.Value) { DrawSemisolids(self); }
        if (optionsInstance.EnablePoles.Value) { DrawPoles(self); }
    }

    public static List<LineSprite> LineSpriteList = [];
    //public static ConditionalWeakTable<Room, LineSpriteWrapper> LineSpriteCwt = new();
    //public class LineSpriteWrapper
    //{
    //    public LineSprite LineSprite;
    //}
    public class LineSprite
    {
        public FSprite lineSprite;
        public Room room;
        public Vector2 position;
        public LineSprite(FSprite lineSprite, Room room, Vector2 position)
        {
            this.lineSprite = lineSprite;
            this.room = room;
            this.position = position;
            CameraContainer.container.AddChild(lineSprite);
        }
        public void Update()
        {
            lineSprite.isVisible = optionsInstance.EnableAllHitboxes.Value && room == CameraContainer.camera.room;
            lineSprite.SetPosition(position - CameraContainer.camera.pos + HitboxViewerConstants.superMegaEvilAliasingFix);
        }
    }

    public void DrawHorizontal(AbstractRoom self, Room.Tile.TerrainType terrainType, Color color, float thickness, float subtileHeight)
    {
        List<LineSprite> spriteList = [];
        for (int j = 0; j < self.realizedRoom.TileHeight; j++)
        {
            bool previousTileHadResult = false;
            for (int i = 0; i < self.realizedRoom.TileWidth; i++)
            {
                if (self.realizedRoom.Tiles[i, j].Terrain == terrainType)
                {
                    if (previousTileHadResult)
                    {
                        spriteList.Last().lineSprite.width += HitboxViewerConstants.pixelsPerTile;
                        spriteList.Last().position.x += (HitboxViewerConstants.pixelsPerTile / 2f);
                    }
                    else
                    {
                        spriteList.Add(new(
                        new("pixel")
                        {
                            width = HitboxViewerConstants.pixelsPerTile,
                            height = thickness,
                            color = color,
                            alpha = optionsInstance.LineSpriteOpacity.Value,
                        },
                        self.realizedRoom,
                        new((i * HitboxViewerConstants.pixelsPerTile) + (HitboxViewerConstants.pixelsPerTile / 2f),
                            (j * HitboxViewerConstants.pixelsPerTile) + Mathf.Lerp(thickness / 2f, HitboxViewerConstants.pixelsPerTile - (thickness / 2f), subtileHeight))));
                    }
                    previousTileHadResult = true;
                }
                else { previousTileHadResult = false; }
            }
        }
        LineSpriteList.AddRange(spriteList);
    }

    public void DrawVertical(AbstractRoom self, Room.Tile.TerrainType terrainType, Color color, float thickness, float subtileHeight)
    {
        List<LineSprite> spriteList = [];
        for (int j = 0; j < self.realizedRoom.TileHeight; j++)
        {
            bool previousTileHadResult = false;
            for (int i = 0; i < self.realizedRoom.TileWidth; i++)
            {
                if (self.realizedRoom.Tiles[i, j].Terrain == terrainType)
                {
                    if (previousTileHadResult)
                    {
                        spriteList.Last().lineSprite.width += HitboxViewerConstants.pixelsPerTile;
                        spriteList.Last().position.x += (HitboxViewerConstants.pixelsPerTile / 2f);
                    }
                    else
                    {
                        spriteList.Add(new(
                        new("pixel")
                        {
                            width = HitboxViewerConstants.pixelsPerTile,
                            height = thickness,
                            color = color,
                            alpha = optionsInstance.LineSpriteOpacity.Value,
                        },
                        self.realizedRoom,
                        new((i * HitboxViewerConstants.pixelsPerTile) + (HitboxViewerConstants.pixelsPerTile / 2f),
                            (j * HitboxViewerConstants.pixelsPerTile) + Mathf.Lerp(thickness / 2f, HitboxViewerConstants.pixelsPerTile - (thickness / 2f), subtileHeight))));
                    }
                    previousTileHadResult = true;
                }
                else { previousTileHadResult = false; }
            }
        }
        LineSpriteList.AddRange(spriteList);
    }
    public void DrawSemisolids(AbstractRoom self)
    {
        float thickness = optionsInstance.LineSpriteType.Value == "Solid" ? (HitboxViewerConstants.pixelsPerTile / 2f) : optionsInstance.SemisolidThickness.Value;
        List<LineSprite> spriteList = [];
        for (int j = 0; j < self.realizedRoom.TileHeight; j++)
        {
            bool previousTileHadSemisolid = false;
            for (int i = 0; i < self.realizedRoom.TileWidth; i++)
            {
                if (self.realizedRoom.Tiles[i, j].Terrain is Room.Tile.TerrainType.Floor) //"Floor" has to be the single worst description for a semisolid that skirts being straight-up incorrect.
                {
                    if (previousTileHadSemisolid)
                    {
                        spriteList.Last().lineSprite.width += HitboxViewerConstants.pixelsPerTile;
                        spriteList.Last().position.x += (HitboxViewerConstants.pixelsPerTile / 2f);
                    }
                    else
                    {
                        spriteList.Add(new(
                        new("pixel")
                        {
                            width = HitboxViewerConstants.pixelsPerTile,
                            height = thickness,
                            color = optionsInstance.SemisolidColor.Value,
                            alpha = optionsInstance.LineSpriteOpacity.Value,
                        },
                        self.realizedRoom,
                        new((i * HitboxViewerConstants.pixelsPerTile) + (HitboxViewerConstants.pixelsPerTile / 2f), (j * HitboxViewerConstants.pixelsPerTile) + (HitboxViewerConstants.pixelsPerTile - (thickness / 2f)))));
                    }
                    previousTileHadSemisolid = true;
                }
                else { previousTileHadSemisolid = false; }
            }
        }
        LineSpriteList.AddRange(spriteList);
    }
    public void DrawPoles(AbstractRoom self)
    {
        float thickness = optionsInstance.LineSpriteType.Value == "Solid" ? (HitboxViewerConstants.pixelsPerTile / 4f) : optionsInstance.PoleThickness.Value;
        List<LineSprite> spriteList = [];
        for (int i = 0; i < self.realizedRoom.TileWidth; i++)
        {
            bool previousTileHadPole = false;
            for (int j = 0; j < self.realizedRoom.TileHeight; j++)
            {
                if (self.realizedRoom.Tiles[i, j].verticalBeam)
                {
                    if (previousTileHadPole)
                    {
                        spriteList.Last().lineSprite.height += HitboxViewerConstants.pixelsPerTile;
                        spriteList.Last().position.y += (HitboxViewerConstants.pixelsPerTile / 2f);
                    }
                    else
                    {
                        spriteList.Add(new(
                        new("pixel")
                        {
                            width = thickness,
                            height = HitboxViewerConstants.pixelsPerTile,
                            color = optionsInstance.PoleColor.Value,
                            alpha = optionsInstance.LineSpriteOpacity.Value,
                        },
                        self.realizedRoom,
                        new((i * HitboxViewerConstants.pixelsPerTile) + (HitboxViewerConstants.pixelsPerTile / 2f), (j * HitboxViewerConstants.pixelsPerTile) + (HitboxViewerConstants.pixelsPerTile / 2f))));
                    }
                    previousTileHadPole = true;
                }
                else { previousTileHadPole = false; }
            }
        }
        for (int j = 0; j < self.realizedRoom.TileHeight; j++)
        {
            bool previousTileHadPole = false;
            for (int i = 0; i < self.realizedRoom.TileWidth; i++)
            {
                if (self.realizedRoom.Tiles[i, j].horizontalBeam)
                {
                    if (previousTileHadPole)
                    {
                        spriteList.Last().lineSprite.width += HitboxViewerConstants.pixelsPerTile;
                        spriteList.Last().position.x += (HitboxViewerConstants.pixelsPerTile / 2f);
                    }
                    else
                    {
                        spriteList.Add(new(
                        new("pixel")
                        {
                            width = HitboxViewerConstants.pixelsPerTile,
                            height = thickness,
                            color = optionsInstance.PoleColor.Value,
                            alpha = optionsInstance.LineSpriteOpacity.Value,
                        },
                        self.realizedRoom,
                        new((i * HitboxViewerConstants.pixelsPerTile) + (HitboxViewerConstants.pixelsPerTile / 2f), (j * HitboxViewerConstants.pixelsPerTile) + (HitboxViewerConstants.pixelsPerTile / 2f))));
                    }
                    previousTileHadPole = true;
                }
                else { previousTileHadPole = false; }
            }
        }
        LineSpriteList.AddRange(spriteList);
    }
}