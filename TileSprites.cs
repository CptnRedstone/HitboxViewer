using System;
using System.Collections.Generic;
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
            if (lineSprite.room is null)
            {
                lineSprite.lineSprite.RemoveFromContainer();
                LineSpriteList.Remove(lineSprite);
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
        bool[,] tileMap;
        if (optionsInstance.EnableBackgroundWalls.Value)
        {
            float thickness = optionsInstance.LineSpriteType.Value == "Solid" ? HitboxViewerConstants.pixelsPerTile : optionsInstance.SemisolidThickness.Value;
            tileMap = FindTargetTiles(self, "wallbehind", Room.Tile.TerrainType.Air, Vector2Int.up);
            DrawTileLines(self, tileMap, optionsInstance.BackgroundWallColor.Value, thickness, 1f, false);
            tileMap = FindTargetTiles(self, "wallbehind", Room.Tile.TerrainType.Air, Vector2Int.down);
            DrawTileLines(self, tileMap, optionsInstance.BackgroundWallColor.Value, thickness, 0f, false);
            tileMap = FindTargetTiles(self, "wallbehind", Room.Tile.TerrainType.Air, Vector2Int.left);
            DrawTileLines(self, tileMap, optionsInstance.BackgroundWallColor.Value, thickness, 0f, true);
            tileMap = FindTargetTiles(self, "wallbehind", Room.Tile.TerrainType.Air, Vector2Int.right);
            DrawTileLines(self, tileMap, optionsInstance.BackgroundWallColor.Value, thickness, 1f, true);
        }
        if (optionsInstance.EnableSemisolids.Value)
        {
            float thickness = optionsInstance.LineSpriteType.Value == "Solid" ? (HitboxViewerConstants.pixelsPerTile / 2f) : optionsInstance.SemisolidThickness.Value;
            tileMap = FindTargetTiles(self, null, Room.Tile.TerrainType.Floor, Vector2Int.zero); //"Floor" has to be the single worst description for a semisolid that skirts being straight-up incorrect.
            DrawTileLines(self, tileMap, optionsInstance.SemisolidColor.Value, thickness, 1.0f, false);
        }
        if (optionsInstance.EnablePoles.Value)
        {
            float thickness = optionsInstance.LineSpriteType.Value == "Solid" ? (HitboxViewerConstants.pixelsPerTile / 4f) : optionsInstance.PoleThickness.Value;
            tileMap = FindTargetTiles(self, "horizontalBeam", Room.Tile.TerrainType.Air, Vector2Int.zero);
            DrawTileLines(self, tileMap, optionsInstance.PoleColor.Value, thickness, 0.5f, false);
            tileMap = FindTargetTiles(self, "verticalBeam", Room.Tile.TerrainType.Air, Vector2Int.zero);
            DrawTileLines(self, tileMap, optionsInstance.PoleColor.Value, thickness, 0.5f, true);
        }
        if (optionsInstance.EnableTiles.Value)
        {
            float thickness = optionsInstance.LineSpriteType.Value == "Solid" ? HitboxViewerConstants.pixelsPerTile : optionsInstance.TileThickness.Value;
            tileMap = FindTargetTiles(self, null, Room.Tile.TerrainType.Solid, Vector2Int.up);
            DrawTileLines(self, tileMap, optionsInstance.TileColor.Value, thickness, 1f, false);
            tileMap = FindTargetTiles(self, null, Room.Tile.TerrainType.Solid, Vector2Int.down);
            DrawTileLines(self, tileMap, optionsInstance.TileColor.Value, thickness, 0f, false);
            tileMap = FindTargetTiles(self, null, Room.Tile.TerrainType.Solid, Vector2Int.left);
            DrawTileLines(self, tileMap, optionsInstance.TileColor.Value, thickness, 0f, true);
            tileMap = FindTargetTiles(self, null, Room.Tile.TerrainType.Solid, Vector2Int.right);
            DrawTileLines(self, tileMap, optionsInstance.TileColor.Value, thickness, 1f, true);
        }
    }

    public List<LineSprite> LineSpriteList = [];
    //public static ConditionalWeakTable<Room, LineSpriteWrapper> LineSpriteCwt = new();
    //public class LineSpriteWrapper
    //{
    //    public LineSprite LineSprite;
    //}
    public class LineSprite
    {
        public FSprite lineSprite;
        public Room room;
        public Vector2 positionPx;
        public LineSprite(FSprite lineSprite, Room room, Vector2 positionPx)
        {
            this.lineSprite = lineSprite;
            this.room = room;
            this.positionPx = positionPx;
            CameraContainer.container.AddChild(lineSprite);
        }
        public void Update()
        {
            lineSprite.isVisible = optionsInstance.EnableAllHitboxes.Value && room == CameraContainer.camera.room;
            lineSprite.SetPosition(positionPx - CameraContainer.camera.pos + HitboxViewerConstants.superMegaEvilAliasingFix);
        }
    }

    public bool[,] FindTargetTiles(AbstractRoom room, string fieldName, Room.Tile.TerrainType terrainType, Vector2Int checkAgainstDirection)
    {
        static Vector2Int SafeCheckPos(AbstractRoom room, Vector2Int basePos, Vector2Int addedPos)
        {
            return new(Mathf.Clamp(basePos.x + addedPos.x, 0, room.realizedRoom.TileWidth - 1), Mathf.Clamp(basePos.y + addedPos.y, 0, room.realizedRoom.TileHeight - 1));
        }
        static bool CheckTileDataAtPos(AbstractRoom room, string fieldName, Room.Tile.TerrainType terrainType, Vector2Int pos, bool usingField)
        {
            if (usingField)
            {
                return (bool)room.realizedRoom.Tiles[pos.x, pos.y].GetType().GetField(fieldName).GetValue(room.realizedRoom.Tiles[pos.x, pos.y]);
            }
            else
            {
                return room.realizedRoom.Tiles[pos.x, pos.y].Terrain == terrainType;
            }
        }
        static bool CheckForAirGap(AbstractRoom room, Vector2Int sourcePos, Vector2Int checkDir)
        {
            Vector2Int safeCheckPos = SafeCheckPos(room, sourcePos, checkDir);
            if (room.realizedRoom.Tiles[safeCheckPos.x, safeCheckPos.y].Terrain is Room.Tile.TerrainType.Slope)
            {
                Room.SlopeDirection slopeType = room.realizedRoom.IdentifySlope(safeCheckPos.x, safeCheckPos.y); //Do NOT implicitly cast Vector2Int into the Vector2 overload. Worst mistake of my life.
                     if (slopeType == Room.SlopeDirection.UpLeft   ) { return !(checkDir == Vector2Int.up   || checkDir == Vector2Int.left ); }
                else if (slopeType == Room.SlopeDirection.UpRight  ) { return !(checkDir == Vector2Int.up   || checkDir == Vector2Int.right); }
                else if (slopeType == Room.SlopeDirection.DownLeft ) { return !(checkDir == Vector2Int.down || checkDir == Vector2Int.left ); }
                else if (slopeType == Room.SlopeDirection.DownRight) { return !(checkDir == Vector2Int.down || checkDir == Vector2Int.right); }
                else
                {
                    LogWarning("Slope at position " + safeCheckPos + " is seemingly broken! Assuming all faces are solid.");
                    return false;
                }
            }
            else
            {
                return room.realizedRoom.Tiles[safeCheckPos.x, safeCheckPos.y].Terrain is not Room.Tile.TerrainType.Solid;
            }
        }

        bool[,] output = new bool[room.realizedRoom.TileWidth, room.realizedRoom.TileHeight];
        bool usingField = fieldName is not null && fieldName != "";
        bool checkingForAir = checkAgainstDirection != Vector2Int.zero && optionsInstance.LineSpriteType.Value == "Edges";
        for (int i = 0; i < room.realizedRoom.TileWidth; i++)
        {
            for (int j = 0; j < room.realizedRoom.TileHeight; j++)
            {
                output[i, j] = CheckTileDataAtPos(room, fieldName, terrainType, new(i, j), usingField);
            }
        }
        if (fieldName == "wallbehind")
        {
            for (int i = 0; i < room.realizedRoom.TileWidth; i++)
            {
                for (int j = 0; j < room.realizedRoom.TileHeight; j++)
                {
                    Vector2Int safeCheckPos = SafeCheckPos(room, new(i, j), checkAgainstDirection);
                    output[i, j] &= !CheckTileDataAtPos(room, fieldName, terrainType, safeCheckPos, usingField);
                }
            }
        }
        else if (checkingForAir)
        {
            for (int i = 0; i < room.realizedRoom.TileWidth; i++)
            {
                for (int j = 0; j < room.realizedRoom.TileHeight; j++)
                {
                    output[i, j] &= CheckForAirGap(room, new(i, j), checkAgainstDirection);
                }
            }
        }
        return output;
    }
    public void DrawTileLines(AbstractRoom room, bool[,] toDraw, Color color, float thickness, float subtilePosition, bool isVertical)
    {
        List<LineSprite> spriteList = [];
        if (isVertical)
        {
            for (int i = 0; i < room.realizedRoom.TileWidth; i++)
            {
                for (int j = 0; j < room.realizedRoom.TileHeight; j++)
                {
                    if (toDraw[i, j])
                    {
                        float length = HitboxViewerConstants.pixelsPerTile;
                        while (toDraw[i, Math.Min(j + 1, room.realizedRoom.TileHeight - 1)] && j < room.realizedRoom.TileHeight - 1)
                        {
                            length += HitboxViewerConstants.pixelsPerTile;
                            j++;
                        }
                        spriteList.Add(new(
                            new("pixel") { width = thickness, height = length, color = color, alpha = optionsInstance.LineSpriteOpacity.Value / 100f},
                            room.realizedRoom,
                            new(
                                (i * HitboxViewerConstants.pixelsPerTile) + Mathf.Lerp(thickness / 2f, HitboxViewerConstants.pixelsPerTile - (thickness / 2f), subtilePosition),
                                (j + 1) * HitboxViewerConstants.pixelsPerTile - (length / 2f)
                            ))
                        );
                    }
                }
            }
        }
        else
        {
            for (int j = 0; j < room.realizedRoom.TileHeight; j++)
            {
                for (int i = 0; i < room.realizedRoom.TileWidth; i++)
                {
                    if (toDraw[i, j])
                    {
                        float length = HitboxViewerConstants.pixelsPerTile;
                        while (toDraw[Math.Min(i + 1, room.realizedRoom.TileWidth - 1), j] && i < room.realizedRoom.TileWidth - 1)
                        {
                            length += HitboxViewerConstants.pixelsPerTile;
                            i++;
                        }
                        spriteList.Add(new(
                            new("pixel") { width = length, height = thickness, color = color, alpha = optionsInstance.LineSpriteOpacity.Value / 100f },
                            room.realizedRoom,
                            new(
                                (i + 1) * HitboxViewerConstants.pixelsPerTile - (length / 2f),
                                (j * HitboxViewerConstants.pixelsPerTile) + Mathf.Lerp(thickness / 2f, HitboxViewerConstants.pixelsPerTile - (thickness / 2f), subtilePosition)
                            ))
                        );
                    }
                }
            }
        }
        LineSpriteList.AddRange(spriteList);
    }
}