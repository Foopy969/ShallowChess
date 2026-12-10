using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static ShallowChess2.Engine;

namespace ShallowChess2
{
    [StructLayout(LayoutKind.Sequential, Size = 12)]
    internal readonly struct Move
    {
        internal readonly int from, to, flag;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Move(int from, int to, int flag)
        {
            this.from = from;
            this.to = to;
            this.flag = flag;
        }

        public override string ToString()
        {
            return from.ToLerf() + to.ToLerf() + flag switch
            {
                KNIGHT_PROMOTION_FLAG or
                KNIGHT_PROMO_CAPTURE_FLAG => 'k',
                BISHOP_PROMOTION_FLAG or
                BISHOP_PROMO_CAPTURE_FLAG => 'b',
                ROOK_PROMOTION_FLAG or
                ROOK_PROMO_CAPTURE_FLAG => 'r',
                QUEEN_PROMOTION_FLAG or
                QUEEN_PROMO_CAPTURE_FLAG => 'q',
                _ => "",
            };
        }
    }
}