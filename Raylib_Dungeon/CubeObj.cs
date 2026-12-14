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

        public BoundingBox Bounds => Helpers.BoundingBoxFromCube(Position, Width, Height, Length);
    }
}
