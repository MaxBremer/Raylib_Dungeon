using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Raylib_Dungeon
{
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
        public static float WallYPos = 1;
        public static float WallHeight = 3;

        static Vector3 DungeonCenterPosition = new Vector3(0, 0, 0);

        public static void DrawDungeonWallsAndCeilings()
        {
            //All final drawing done here.
            DrawBoxRoom(30);
        }

        public static void DrawCube(CubeObj cube)
        {
            Raylib.DrawCube(cube.Position, cube.Width, cube.Height, cube.Length, cube.Color);
        }

        private static void DrawBoxRoom(float roomSideLen)
        {
            var halfSide = roomSideLen / 2;

            var wallPositions = new List<Vector3>() { new Vector3(-halfSide, WallYPos, 0), new Vector3(halfSide, WallYPos, 0), new Vector3(0, WallYPos, halfSide), new Vector3(0, WallYPos, -halfSide), };
            var wallXZDimensions = new List<(float width, float len)>() {(2, roomSideLen + 2), (2, roomSideLen + 2), (roomSideLen + 2, 2), (roomSideLen + 2, 2)};

            var debugColors = new List<Color>() { Color.Red, Color.Blue, Color.Yellow, Color.Green };
            //TEMP: Replace with wall side logic
            for (int i = 0; i < 4; i++)
            {
                var wallObj = new CubeObj() { Color = debugColors[i], Height = WallHeight, Length = wallXZDimensions[i].len, Width = wallXZDimensions[i].width, Position = wallPositions[i] };
                DrawCube(wallObj);
            }

        }
    }
}
