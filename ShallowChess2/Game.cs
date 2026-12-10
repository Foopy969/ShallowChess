using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using static ShallowChess2.Engine;

namespace ShallowChess2
{
    internal struct Game
    {
        Stack<Board> boards;
        Stack<Move> moves;

        byte sideToMove;

        public Game() : this("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1")
        {
        }

        public Game(string fen)
        {
            if (!Regex.Match(fen, "((([prnbqkPRNBQK12345678]*/){7})([prnbqkPRNBQK12345678]*)) (w|b) ((K?Q?k?q?)|\\-) (([abcdefgh][36])|\\-) (\\d*) (\\d*)").Success)
                throw new ArgumentException("Invalid FEN");

            boards = new Stack<Board>();
            moves = new Stack<Move>();

            string[] fens = fen.Split(' ');
            int file = 0, rank = 7;
            ulong bb0 = 0, bb1 = 0, bb2 = 0, bb3 = 0;

            foreach (char i in fens[0])
            {
                if (i == '/')
                {
                    file = 0;
                    rank--;
                }
                else if (int.TryParse(i.ToString(), out int space))
                {
                    file += space;
                }
                else
                {
                    int piece = "._PpNnBbRrQqKk".IndexOf(i);
                    int index = rank * 8 + file++;
                    ulong square = 1ul << index;
                    if ((piece & 1) != 0) bb0 |= square;
                    if ((piece & 2) != 0) bb1 |= square;
                    if ((piece & 4) != 0) bb2 |= square;
                    if ((piece & 8) != 0) bb3 |= square;
                }
            }

            sideToMove = fens[1][0] switch
            {
                'w' => WHITE,
                'b' => BLACK,
            };

            int castlingRight = 0;
            if (fens[2].Contains("K")) castlingRight |= CASTLE_WK;
            if (fens[2].Contains("Q")) castlingRight |= CASTLE_WQ;
            if (fens[2].Contains("k")) castlingRight |= CASTLE_BK;
            if (fens[2].Contains("q")) castlingRight |= CASTLE_BQ;

            int epSQ = fens[3] == "-" ? 0 : fens[3].ToIndex();
            int halfmove = int.Parse(fens[4]);

            boards.Push(new Board(bb0, bb1, bb2, bb3, epSQ, castlingRight, halfmove));
        }

        public readonly bool IsOver()
        {
            unsafe
            {
                Move* moves = stackalloc Move[218];
                Board board = boards.Peek();
                Position pos = new Position(board, sideToMove);
                int length = (int)(GenerateMoves(moves, pos, sideToMove) - moves);

                return IsGameOver(board.halfmove, length);
            }
        }

        public void Make(string lerf)
        {
            Make(GetMoves().First(x => x.ToString() == lerf));
        }

        public void Make(Move move)
        {
            boards.Push(boards.Peek().Make(move));
            moves.Push(move);
            sideToMove ^= 1;
        }

        public void Unmake()
        {
            boards.Pop();
            moves.Pop();
            sideToMove ^= 1;
        }

        public readonly Move[] GetMoves()
        {
            unsafe
            {
                Move* moves = stackalloc Move[MAX_MOVE];
                Board board = boards.Peek();

                Position pos = new Position(board, sideToMove);
                int length = (int)(GenerateMoves(moves, pos, sideToMove) - moves);

                return new Span<Move>(moves, length).ToArray();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public readonly Move BestMove(int depth)
        {
            ExtMove best = new();
            Board board = boards.Peek();

            unsafe
            {
                byte sideToMove = (byte)(this.sideToMove ^ 1);

                Board* boards = stackalloc Board[depth];
                Move* moves = stackalloc Move[depth * MAX_MOVE];

                foreach (Move move in GetMoves())
                {
                    *boards = board.Make(move);

                    Agent agent = new Agent(boards, moves, sideToMove);

                    int score = -agent.Negamax(depth - 1, int.MinValue + 1, int.MaxValue);

                    if (score > best.score)
                    {
                        best = new(move, score);
                    }
                }
            }
            return best.move;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public readonly Move BestMoveThreaded(int depth)
        {
            ExtMove best = new();
            Board board = boards.Peek();

            unsafe
            {
                byte sideToMove = (byte)(this.sideToMove ^ 1);

                Parallel.ForEach(GetMoves(), move =>
                {
                    Board* boards = stackalloc Board[depth];
                    Move* moves = stackalloc Move[depth * MAX_MOVE];

                    *boards = board.Make(move);

                    Agent agent = new Agent(boards, moves, sideToMove);

                    int score = -agent.Negamax(depth - 1, int.MinValue + 1, int.MaxValue);

                    if (score > best.score)
                    {
                        best = new(move, score);
                    }
                });
            }
            return best.move;
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public readonly ulong Perft(int depth)
        {
            Debug.Assert(depth > 0);

            unsafe
            {
                Board* boards = stackalloc Board[depth];
                Move* moves = stackalloc Move[depth * MAX_MOVE];

                *boards = this.boards.Peek();

                Agent agent = new Agent(boards, moves, sideToMove);

                return agent.Perft(depth);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public readonly ulong PerftThreaded(int depth)
        {
            Debug.Assert(depth > 0);

            ulong nodes = 0;
            Board board = boards.Peek();

            unsafe
            {
                byte sideToMove = (byte)(this.sideToMove ^ 1);

                Parallel.ForEach(GetMoves(), move =>
                {
                    Board* boards = stackalloc Board[depth - 1];
                    Move* moves = stackalloc Move[(depth - 1) * MAX_MOVE];

                    *boards = board.Make(move);

                    Agent agent = new Agent(boards, moves, sideToMove);

                    ulong cnt = agent.Perft(depth - 1, false);

                    Console.WriteLine($"{move}: {cnt}");

                    Interlocked.Add(ref nodes, cnt);
                });
            }
            return nodes;
        }

        public readonly void PrintMoves()
        {
            foreach (Move move in moves)
            {
                Console.WriteLine(move.ToString());
            }
        }

        public readonly override string ToString()
        {
            return boards.Peek().ToString() + "\n\n" + sideToMove switch
            {
                WHITE => "White",
                BLACK => "Black"
            } + " is to move...\n\n";
        }
    }
}
