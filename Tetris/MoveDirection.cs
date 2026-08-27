using System;
using System.Collections.Generic;
using System.Text;

namespace Tetris
{
    public enum HorizontalMoveDirection
    {
        Right = 1,
        Dont = 0,
        Left = -1,
    }

    public enum VerticalMoveDirection
    {
        Down = 1,
        Dont = 0,
        Up = -1
    }
}
