using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ShallowChess2
{
    unsafe static partial class Engine
    {
        [StructLayout(LayoutKind.Sequential, Size = 128)]
        internal readonly struct Position
        {
            internal readonly ulong pawns, knights, bishops, rooks, queens, kings;
            internal readonly ulong us, them, occupied, empty, attacker, blocker, attacked, pinned;
            internal readonly int epSQ, kingSQ, castlingRight;
            internal readonly bool isCheck, isDoubleCheck;

            [MethodImpl(MethodImplOptions.AggressiveOptimization)]
            internal Position(in Board board, byte sideToMove)
            {
                occupied = board.bb1 | board.bb2 | board.bb3;
                ulong odd = board.bb1 ^ board.bb2 ^ board.bb3;
                ulong black = board.bb0;
                ulong white = board.bb0 ^ occupied;

                bishops = board.bb1 & board.bb2;
                queens = board.bb1 & board.bb3;
                kings = board.bb2 & board.bb3;

                pawns = odd & board.bb1;
                knights = odd & board.bb2;
                rooks = odd & board.bb3;

                empty = ~occupied;

                (us, them, attacked) = sideToMove switch
                {
                    WHITE => (white, black, GetBlackPawnAttackSet(pawns & black)),
                    _ => (black, white, GetWhitePawnAttackSet(pawns & white)),
                };

                ulong bishopqueens = (bishops | queens) & them;
                ulong rookqueens = (rooks | queens) & them;
                ulong kingBB = kings & us;
                attacked |=
                    GetKingAttackSet(kings & them) |
                    GetKnightAttackSet(knights & them) |
                    GetBishopAttackSet(bishopqueens, empty ^ kingBB) |
                    GetRookAttackSet(rookqueens, empty ^ kingBB);

                kingSQ = BitOperations.TrailingZeroCount(kingBB);
                isCheck = (attacked & kingBB) != 0;

                if (isCheck)
                {
                    attacker = (kingAttacks[kingSQ] & kings |
                        wpawnAttacks[kingSQ] & pawns & black |
                        bpawnAttacks[kingSQ] & pawns & white |
                        knightAttacks[kingSQ] & knights) & them |
                        GetBishopAttack(kingSQ, occupied) & bishopqueens |
                        GetRookAttack(kingSQ, occupied) & rookqueens;
                    blocker = betweens[BitOperations.TrailingZeroCount(attacker) + kingSQ * 64];
                    isDoubleCheck = (attacker & attacker - 1) != 0;
                }
                else
                {
                    attacker = them;
                    blocker = empty;

                    if (sideToMove == WHITE && (empty & 0x60ul) == 0x60ul && (attacked & 0x60ul) == 0)
                    {
                        castlingRight |= board.castlingRight & CASTLE_WK;
                    }
                    if (sideToMove == WHITE && (empty & 0xEul) == 0xEul && (attacked & 0xCul) == 0)
                    {
                        castlingRight |= board.castlingRight & CASTLE_WQ;
                    }
                    if (sideToMove == BLACK && (empty & 0x6000000000000000ul) == 0x6000000000000000ul && (attacked & 0x6000000000000000ul) == 0)
                    {
                        castlingRight |= board.castlingRight & CASTLE_BK;
                    }
                    if (sideToMove == BLACK && (empty & 0xE00000000000000ul) == 0xE00000000000000ul && (attacked & 0xC00000000000000ul) == 0)
                    {
                        castlingRight |= board.castlingRight & CASTLE_BQ;
                    }
                }

                for (ulong i = bishopAttacks[kingSQ] & bishopqueens | rookAttacks[kingSQ] & rookqueens; i != 0; i &= i - 1)
                {
                    ulong b = betweens[BitOperations.TrailingZeroCount(i) + kingSQ * 64] & occupied;
                    if ((b & b - 1) == 0) pinned |= b;
                }

                if (board.epSQ != 0) // Test En Passant Legality
                {
                    int epfile = board.epSQ % 8;

                    ulong eppawns = us & pawns & (0x202000000ul << epfile & ~FILE_A | 0x80800000ul << epfile & ~FILE_H);
                    ulong eptarget = them & pawns & 0x101000000ul << epfile;

                    bool resetEp = eppawns == 0 || (1ul << board.epSQ & blocker) == 0 &&
                        (eptarget & attacker) == 0 || ((eppawns & eppawns - 1) == 0 &&
                        (GetHorizontalAttack(kingSQ, occupied ^ eptarget ^ eppawns) & rookqueens) != 0);

                    epSQ = resetEp ? 0 : board.epSQ;
                }
            }
        }
    }
}
