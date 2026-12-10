using System.Numerics;
using System.Runtime.CompilerServices;

namespace ShallowChess2
{
    unsafe static partial class Engine
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static bool IsGameOver(int halfmove, int length)
        {
            return length == 0 || halfmove > 50;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static int Evaluate(in Position pos, int length)
        {
            return Material(in pos) + length * 2;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static int Material(in Position pos)
        {
            int score = 0;

            score += BitOperations.PopCount(pos.us & pos.pawns) * 100;
            score += BitOperations.PopCount(pos.us & pos.knights) * 320;
            score += BitOperations.PopCount(pos.us & pos.bishops) * 330;
            score += BitOperations.PopCount(pos.us & pos.rooks) * 500;
            score += BitOperations.PopCount(pos.us & pos.queens) * 900;

            score -= BitOperations.PopCount(pos.them & pos.pawns) * 100;
            score -= BitOperations.PopCount(pos.them & pos.knights) * 320;
            score -= BitOperations.PopCount(pos.them & pos.bishops) * 330;
            score -= BitOperations.PopCount(pos.them & pos.rooks) * 500;
            score -= BitOperations.PopCount(pos.them & pos.queens) * 900;

            return score;
        }
    }
}
