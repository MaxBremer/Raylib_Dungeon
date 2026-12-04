using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Raylib_Dungeon
{
    public enum TileType
    {
        NONE,
        Solid,
        Empty,
    }

    public class CubeObj
    {
        public Vector3 Position;
        public float Width;
        public float Height;
        public float Length;
        public Color Color;
    }

    public static class DungeonStructureDrawer
    {
        //0 is empty, 1 is solid
        public static int[,] DungeonGrid = 
        {
            {0, 0, 1,},
            {1, 0, 0,},
            {1, 0, 1,},
            //Player starts top left corner I think??
        };

        public static List<CubeObj> DungeonWallCubes = new();

        public static float CellSize = 10;
        public static float CellWallWidth = 2;

        public static float WallYPos = 0;
        public static float WallHeight = 10;
        public static float TrueWallY => WallYPos + (WallHeight / 2);
        public static Color WallColor = Color.LightGray;

        static Vector3 DungeonCenterPosition = new Vector3(0, 0, 0);

        public static void DrawDungeonWallsAndCeilings()
        {
            //All final drawing done here.
            // DrawBoxRoom(30);
            foreach (var g in DungeonWallCubes)
            {
                Helpers.DrawCube(g);
            }
        }

        private static void DrawBoxRoom(float roomSideLen)
        {
            var halfSide = roomSideLen / 2;

            var wallPositions = new List<Vector3>() { new Vector3(-halfSide, WallYPos, 0), new Vector3(halfSide, WallYPos, 0), new Vector3(0, WallYPos, -halfSide), new Vector3(0, WallYPos, halfSide), };
            var wallXZDimensions = new List<(float width, float len)>() {(2, roomSideLen + 2), (2, roomSideLen + 2), (roomSideLen + 2, 2), (roomSideLen + 2, 2)};

            var debugColors = new List<Color>() { Color.Red, Color.Blue, Color.Yellow, Color.Green };
            //TEMP: Replace with wall side logic
            for (int i = 0; i < 4; i++)
            {
                var wallObj = new CubeObj() { Color = debugColors[i], Height = WallHeight, Length = wallXZDimensions[i].len, Width = wallXZDimensions[i].width, Position = wallPositions[i] };
                Helpers.DrawCube(wallObj);
            }

        }

        public static void InstantiateDungeonGridObjs()
        {
            for (int i = 0; i < DungeonGrid.GetLength(0); i++)
            {
                for (int j = 0; j < DungeonGrid.GetLength(1); j++)
                {
                    InstantiateCellObj(i, j);
                }
            }

            foreach (var c in DungeonWallCubes)
            {
                Program.PlayerBlockingColliders.Add(Helpers.BoundingBoxFromCube(c));
            }
        }

        private static void InstantiateCellObj(int i, int j)
        {
            if (i >= DungeonGrid.GetLength(0) || j >= DungeonGrid.GetLength(1) || DungeonGrid[i,j] == 0)
                return;

            //-x, +x, -z, +z x is up/down, z is right/left.
            var wallsToDraw = new List<bool> { false, false, false, false };
            wallsToDraw[0] = i != 0 && DungeonGrid[i - 1, j] == 0;
            wallsToDraw[1] = i != DungeonGrid.GetLength(0) - 1 && DungeonGrid[i + 1, j] == 0;
            wallsToDraw[2] = j != 0 && DungeonGrid[i, j - 1] == 0;
            wallsToDraw[3] = j != DungeonGrid.GetLength(1) - 1 && DungeonGrid[i, j + 1] == 0;

            var offsets = new List<Vector2> { new Vector2(-1, 0), new Vector2(1, 0), new Vector2(0, -1), new Vector2(0, 1) };
            for (int w = 0; w < 4; w++)
            {
                if (!wallsToDraw[w])
                    continue;

                var wallObj = new CubeObj();
                wallObj.Color = WallColor;
                wallObj.Height = WallHeight;

                var v = offsets[w];
                var posOffset = CellSize / 2;
                wallObj.Position = new Vector3((v.X * posOffset) + (i * CellSize), TrueWallY, (v.Y * posOffset) + (j * CellSize));

                bool isHorizWall = w < 2;
                wallObj.Length = isHorizWall ? CellSize + 2 : CellWallWidth;
                wallObj.Width = isHorizWall ? CellWallWidth : CellSize + 2;
                DungeonWallCubes.Add(wallObj);
            }
        }

        //Draw a given cell:
        //If empty, skip
        //If solid, look at adjacent cells, ignoring any that would be outside the array.
        //for each empty, draw a wall to that side.
        //Say a cell is sidelength 5. 
    }
}
