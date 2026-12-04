using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Raylib_Dungeon
{
    public static class Helpers
    {
        public static void DrawCube(CubeObj cube)
        {
            Raylib.DrawCube(cube.Position, cube.Width, cube.Height, cube.Length, cube.Color);
        }

        public static BoundingBox BoundingBoxFromCube(Vector3 pos, float width, float height, float length)
        {
            var halfsies = new Vector3(width / 2, height / 2, length / 2);
            return new BoundingBox(pos - halfsies, pos + halfsies);
        }

        public static BoundingBox BoundingBoxFromCube(CubeObj cube) => BoundingBoxFromCube(cube.Position, cube.Width, cube.Height, cube.Length);
    }
}
