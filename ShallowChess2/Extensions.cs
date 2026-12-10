using System.Xml;
using static ShallowChess2.Engine;

namespace ShallowChess2
{
    internal static class Extensions
    {
        public static string ToLerf(this int index)
        {
            char file = (char)('a' + index % 8);
            char rank = (char)('1' + index / 8);
            return $"{file}{rank}";
        }

        public static int ToIndex(this string lerf)
        {
            int file = lerf[0] - 'a';
            int rank = lerf[1] - '1';
            return rank * 8 + file;
        }

        public static string ToColor(this byte sideToMove)
        {
            return sideToMove switch
            {
                WHITE => "White",
                BLACK => "Black",
            };
        }

        public static void PrintBitBoard(this ulong n)
        {
            Console.WriteLine(string.Join('\n', Convert.ToString((long)n, 2).PadLeft(64, '0').Chunk(8).Select(x => new string(x.Reverse().ToArray()))));
        }
    }
}
