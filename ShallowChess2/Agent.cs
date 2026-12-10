using System.Runtime.CompilerServices;
using static ShallowChess2.Engine;

namespace ShallowChess2
{
    internal unsafe struct Agent
    {
        Board* boards;
        Move* moves;

        byte sideToMove;

        internal Agent(Board* boards, Move* moves, byte sideToMove)
        {
            this.boards = boards;
            this.moves = moves;

            this.sideToMove = sideToMove;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal ulong Perft(int depth, bool root = true)
        {
            ulong nodes = 0, cnt;

            Position pos = new Position(*boards, sideToMove);

            int length = (int)(GenerateMoves(moves, pos, sideToMove) - moves);

            foreach (Move move in new Span<Move>(moves, length))
            {
                if (depth == 1)
                {
                    cnt = 1;
                }
                else
                {
                    Make(move);
                    cnt = Perft(depth - 1, false);
                    Unmake();
                }

                nodes += cnt;

                if (root)
                {
                    Console.WriteLine($"{move}: {cnt}");
                }
            }
            return nodes;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal int Negamax(int depth, int alpha, int beta)
        {
            Position pos = new Position(*boards, sideToMove);

            int length = (int)(GenerateMoves(moves, pos, sideToMove) - moves);

            if (IsGameOver(boards->halfmove, length))
            {
                return pos.isCheck ? -80000 : -1; // lost or drew
            }

            if (depth == 0)
            {
                return Evaluate(in pos, length);
            }

            int best = int.MinValue + 1;

            foreach (Move move in new Span<Move>(moves, length))
            {
                Make(move);
                int score = -Negamax(depth - 1, -beta, -alpha);
                Unmake();

                if (score > best)
                {
                    best = score;
                }
                if (best > alpha)
                {
                    alpha = best;
                }
                if (alpha >= beta)
                {
                    return alpha;
                }
            }
            return best;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Make(Move move)
        {
            boards[1] = boards->Make(move);
            boards++;
            moves += MAX_MOVE;
            sideToMove ^= 1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void Unmake()
        {
            boards--;
            moves -= MAX_MOVE;
            sideToMove ^= 1;
        }

        private void SortMoves()
        {

        }
    }
}
