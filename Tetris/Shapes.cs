using System;
using System.Collections.Generic;
using System.Text;

namespace Tetris
{
    public static class Shapes
    {
        private static Block[] oShape = { new([4, 0, 255, 255, 0], false, false), new([5, 1, 255, 255, 0], false, false), new([4, 1, 255, 255, 0], false, false), new([5, 0, 255, 255, 0], false, false) };
        private static Block[] iShape = { new([4, 3, 0, 0, 255], false, true), new([4, 2, 0, 0, 255], false, true), new([4, 1, 0, 0, 255], true, true), new([4, 0, 0, 0, 255], false, true) };
        private static Block[] lShape = { new([3, 1, 255, 165, 0], false, true), new([3, 0, 255, 165, 0], false, true), new([4, 0, 255, 165, 0], true, true), new([5, 0, 255, 165, 0], false, true) };
        private static Block[] jShape = { new([6, 1, 255, 20, 147], false, true), new([6, 0, 255, 20, 147], false, true), new([5, 0, 255, 20, 147], true, true), new([4, 0, 255, 20, 147], false, true) };
        private static Block[] sShape = { new([3, 1, 255, 0, 0], false, true), new([4, 1, 255, 0, 0], false, true), new([4, 0, 255, 0, 0], true, true), new([5, 0, 255, 0, 0], false, true) };
        private static Block[] zShape = { new([6, 1, 0, 255, 0], false, true), new([5, 1, 0, 255, 0], false, true), new([5, 0, 0, 255, 0], true, true), new([4, 0, 0, 255, 0], false, true) };
        private static Block[] tShape = { new([5, 1, 148, 0, 211], false, true), new([4, 0, 148, 0, 211], false, true), new([5, 0, 148, 0, 211], true, true), new([6, 0, 148, 0, 211], false, true) };

        public static List<Block[]> _Shapes = new List<Block[]> {oShape, iShape, lShape, jShape, sShape, zShape, tShape}; 
    }
}
