using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Raylib_Dungeon.Interfaces
{
    public interface IInteractable
    {
        public int Id { get; }
        public BoundingBox InteractionBounds { get; }
        public void MouseOver();
        public void MouseLeaves();
        public void Interact();
    }
}
