using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Raylib_Dungeon.Interfaces
{
    internal interface ICollidable
    {
        public BoundingBox Bounds { get; }
    }
}
