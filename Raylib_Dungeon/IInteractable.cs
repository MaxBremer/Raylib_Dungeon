using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Raylib_Dungeon
{
    public interface IInteractable
    {
        public int Id { get; }
        public BoundingBox Bounds { get; }
        public void MouseOver();
        public void MouseLeaves();
        public void Interact();
    }
}
