using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace ShallowChess2
{
    internal readonly struct ExtMove
    {
        internal readonly Move move;
        internal readonly int score;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ExtMove(Move move, int score)
        {
            this.move = move;
            this.score = score;
        }
    }
}
