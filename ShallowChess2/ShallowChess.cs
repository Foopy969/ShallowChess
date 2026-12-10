using System.Diagnostics;
using System.Runtime.CompilerServices;
using static ShallowChess2.Engine;

namespace ShallowChess2
{
    public class ShallowChess
    {
        public ShallowChess() { }

        public void Test()
        {
            Perft(6);
        }

        public void Perft(int depth)
        {
            Game game = new Game();
            Stopwatch stopwatch = Stopwatch.StartNew();
            Console.WriteLine($"Nodes searched:{game.Perft(depth)}");
            stopwatch.Stop();
            Console.WriteLine($"Elapsed Time:{stopwatch.ElapsedMilliseconds}ms");
        }

        public void PerftThreaded(int depth)
        {
            Game game = new Game();
            Stopwatch stopwatch = Stopwatch.StartNew();
            Console.WriteLine($"Nodes searched:{game.PerftThreaded(depth)}");
            stopwatch.Stop();
            Console.WriteLine($"Elapsed Time:{stopwatch.ElapsedMilliseconds}ms");
        }

        private void Debug()
        {
            Game game = new Game();
            game.Make("g2g4");
            game.Make("b7b5");
            game.Make("e2e4");
            game.Make("b5b4");
            game.Make("a2a4");
            game.Make("b4a3");
            Stopwatch stopwatch = Stopwatch.StartNew();
            Console.WriteLine($"Nodes searched:{game.Perft(1)}");
            stopwatch.Stop();
            Console.WriteLine($"Elapsed Time:{stopwatch.ElapsedMilliseconds}ms");
        }
    }
}
