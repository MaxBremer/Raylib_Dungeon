using Raylib_cs;
using Raylib_Dungeon.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Raylib_Dungeon
{
    public class CubeInteractable : IInteractable, IRenderable, ICollidable
    {
        static int Counter = 1;
        private int _id;
        private bool _canMouseOver = true;
        private Color _hoverColor;
        private Color _defaultColor;

        public CubeInteractable(CubeObj myCube, Color onHoverColor)
        {
            Cube = myCube;
            _defaultColor = Cube.Color;
            _hoverColor = onHoverColor;
            _id = Counter;
            Counter += 1;
        }

        public CubeObj Cube;

        public BoundingBox InteractionBounds => Cube.Bounds;

        public int Id => _id;

        public BoundingBox Bounds => Cube.Bounds;

        public void Interact()
        {
            Cube.Color = Color.Beige;
            _canMouseOver = false;
        }

        public void MouseOver()
        {
            if(_canMouseOver)
                Cube.Color = _hoverColor;
        }

        public void MouseLeaves()
        {
            Cube.Color = _defaultColor;
            _canMouseOver = true;
        }

        public void Draw()
        {
            Helpers.DrawCube(Cube);
        }
    }
}
