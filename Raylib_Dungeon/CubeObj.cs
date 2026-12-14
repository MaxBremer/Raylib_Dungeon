using Raylib_cs;
using Raylib_Dungeon.Interfaces;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Raylib_Dungeon
{
    public class CubeObj : ICollidable, IRenderable
    {
        public Vector3 Position;
        public float Width;
        public float Height;
        public float Length;
        public Color Color;

        public BoundingBox Bounds => Helpers.BoundingBoxFromCube(Position, Width, Height, Length);

        public void Draw() => Helpers.DrawCube(this);
    }
}
