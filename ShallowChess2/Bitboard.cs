using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ShallowChess2
{
    unsafe static partial class Engine
    {
        static readonly ulong* lines;
        static readonly ulong* betweens;

        static readonly ulong* wpawnAttacks;
        static readonly ulong* bpawnAttacks;
        static readonly ulong* knightAttacks;
        static readonly ulong* bishopAttacks;
        static readonly ulong* rookAttacks;
        static readonly ulong* kingAttacks;

        static readonly ulong* nortAttacks;
        static readonly ulong* soutAttacks;
        static readonly ulong* eastAttacks;
        static readonly ulong* westAttacks;
        static readonly ulong* noeaAttacks;
        static readonly ulong* soweAttacks;
        static readonly ulong* noweAttacks;
        static readonly ulong* soeaAttacks;

        static readonly ulong* horiAttacks;
        static readonly ulong* vertAttacks;
        static readonly ulong* diagAttacks;
        static readonly ulong* antiAttacks;

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        static Engine()
        {
            lines = (ulong*)NativeMemory.AllocZeroed(4096, sizeof(ulong));
            betweens = (ulong*)NativeMemory.AllocZeroed(4096, sizeof(ulong));

            wpawnAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            bpawnAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            knightAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            bishopAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            rookAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            kingAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));

            nortAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            soutAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            eastAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            westAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            noeaAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            soweAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            noweAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            soeaAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));

            horiAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            vertAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            diagAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));
            antiAttacks = (ulong*)NativeMemory.AllocZeroed(64, sizeof(ulong));

            for (int i = 0; i < 64; i++)
            {
                nortAttacks[i] = GetNorthSmear(1ul << i, ~0ul);
                soutAttacks[i] = GetSouthSmear(1ul << i, ~0ul);
                eastAttacks[i] = GetEastSmear(1ul << i, ~0ul);
                westAttacks[i] = GetWestSmear(1ul << i, ~0ul);
                noeaAttacks[i] = GetNorthEastSmear(1ul << i, ~0ul);
                soweAttacks[i] = GetSouthWestSmear(1ul << i, ~0ul);
                noweAttacks[i] = GetNorthWestSmear(1ul << i, ~0ul);
                soeaAttacks[i] = GetSouthEastSmear(1ul << i, ~0ul);

                horiAttacks[i] = eastAttacks[i] | westAttacks[i];
                vertAttacks[i] = nortAttacks[i] | soutAttacks[i];
                diagAttacks[i] = noeaAttacks[i] | soweAttacks[i];
                antiAttacks[i] = soeaAttacks[i] | noweAttacks[i];

                wpawnAttacks[i] = GetWhitePawnAttackSet(1ul << i);
                bpawnAttacks[i] = GetBlackPawnAttackSet(1ul << i);
                knightAttacks[i] = GetKnightAttackSet(1ul << i);
                bishopAttacks[i] = GetBishopAttackSet(1ul << i, ~0ul);
                rookAttacks[i] = GetRookAttackSet(1ul << i, ~0ul);
                kingAttacks[i] = GetKingAttackSet(1ul << i);
            }

            for (int i = 0; i < 63; i++)
            {
                for (int j = i + 1; j < 64; j++)
                {
                    if ((bishopAttacks[i] & 1ul << j) > 0)
                    {
                        lines[j * 64 + i] = lines[i * 64 + j] = bishopAttacks[i] & bishopAttacks[j] | 1ul << i | 1ul << j;
                    }
                    else if ((rookAttacks[i] & 1ul << j) > 0)
                    {
                        lines[j * 64 + i] = lines[i * 64 + j] = rookAttacks[i] & rookAttacks[j] | 1ul << i | 1ul << j;
                    }

                    betweens[j * 64 + i] = betweens[i * 64 + j] = lines[i * 64 + j] & (ulong.MaxValue << i + 1 ^ ulong.MaxValue << j);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetBishopAttack(int sq, ulong occupied)
            => bishopAttacks[sq]
                ^ noeaAttacks[BitOperations.TrailingZeroCount(noeaAttacks[sq] & occupied | HIGH_BIT)]
                ^ soweAttacks[BitOperations.LeadingZeroCount(soweAttacks[sq] & occupied | LOW_BIT) ^ 63]
                ^ noweAttacks[BitOperations.TrailingZeroCount(noweAttacks[sq] & occupied | HIGH_BIT)]
                ^ soeaAttacks[BitOperations.LeadingZeroCount(soeaAttacks[sq] & occupied | LOW_BIT) ^ 63];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetRookAttack(int sq, ulong occupied)
            => rookAttacks[sq]
                ^ nortAttacks[BitOperations.TrailingZeroCount(nortAttacks[sq] & occupied | HIGH_BIT)]
                ^ soutAttacks[BitOperations.LeadingZeroCount(soutAttacks[sq] & occupied | LOW_BIT) ^ 63]
                ^ eastAttacks[BitOperations.TrailingZeroCount(eastAttacks[sq] & occupied | HIGH_BIT)]
                ^ westAttacks[BitOperations.LeadingZeroCount(westAttacks[sq] & occupied | LOW_BIT) ^ 63];

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetHorizontalAttack(int sq, ulong occupied)
            => horiAttacks[sq]
                ^ eastAttacks[BitOperations.TrailingZeroCount(eastAttacks[sq] & occupied | HIGH_BIT)]
                ^ westAttacks[BitOperations.LeadingZeroCount(westAttacks[sq] & occupied | LOW_BIT) ^ 63];

        #region GetSmear()
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetSouthSmear(ulong sq, ulong empty)
        {
            sq |= empty & (sq >> 8);
            empty &= empty >> 8;
            sq |= empty & (sq >> 16);
            empty &= empty >> 16;
            sq |= empty & (sq >> 32);
            return sq >> 8;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetNorthSmear(ulong sq, ulong empty)
        {
            sq |= empty & (sq << 8);
            empty &= empty << 8;
            sq |= empty & (sq << 16);
            empty &= empty << 16;
            sq |= empty & (sq << 32);
            return sq << 8;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetWestSmear(ulong sq, ulong empty)
        {
            empty &= ~FILE_H;
            sq |= empty & (sq >> 1);
            empty &= empty >> 1;
            sq |= empty & (sq >> 2);
            empty &= empty >> 2;
            sq |= empty & (sq >> 4);
            return (sq >> 1) & ~FILE_H;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetEastSmear(ulong sq, ulong empty)
        {
            ulong incl = sq | ~empty | FILE_H;
            ulong excl = (sq &= ~FILE_H) ^ incl;
            sq = (excl - sq) ^ incl;
            return sq;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetSouthEastSmear(ulong sq, ulong empty)
        {
            empty &= ~FILE_A;
            sq |= empty & (sq >> 7);
            empty &= empty >> 7;
            sq |= empty & (sq >> 14);
            empty &= empty >> 14;
            sq |= empty & (sq >> 28);
            return (sq >> 7) & ~FILE_A;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetNorthWestSmear(ulong sq, ulong empty)
        {
            empty &= ~FILE_H;
            sq |= empty & (sq << 7);
            empty &= empty << 7;
            sq |= empty & (sq << 14);
            empty &= empty << 14;
            sq |= empty & (sq << 28);
            return (sq << 7) & ~FILE_H;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetSouthWestSmear(ulong sq, ulong empty)
        {
            empty &= ~FILE_H;
            sq |= empty & (sq >> 9);
            empty &= empty >> 9;
            sq |= empty & (sq >> 18);
            empty &= empty >> 18;
            sq |= empty & (sq >> 36);
            return (sq >> 9) & ~FILE_H;
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetNorthEastSmear(ulong sq, ulong empty)
        {
            empty &= ~FILE_A;
            sq |= empty & (sq << 9);
            empty &= empty << 9;
            sq |= empty & (sq << 18);
            empty &= empty << 18;
            sq |= empty & (sq << 36);
            return (sq << 9) & ~FILE_A;
        }
        #endregion
        #region GetAttackSet()
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetWhitePawnAttackSet(ulong set)
            => set << 7 & ~FILE_H | set << 9 & ~FILE_A;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetBlackPawnAttackSet(ulong set)
            => set >> 7 & ~FILE_A | set >> 9 & ~FILE_H;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetKingAttackSet(ulong set)
        {
            set |= set << 8 | set >> 8;
            return set << 1 & ~FILE_A | set >> 1 & ~FILE_H | set;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetKnightAttackSet(ulong set)
        {
            ulong west, east, attacks;
            east = set << 1 & ~FILE_A;
            west = set >> 1 & ~FILE_H;
            attacks = (east | west) << 16;
            attacks |= (east | west) >> 16;
            east = east << 1 & ~FILE_A;
            west = west >> 1 & ~FILE_H;
            attacks |= (east | west) << 8;
            attacks |= (east | west) >> 8;
            return attacks;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetBishopAttackSet(ulong set, ulong empty)
            => GetNorthEastSmear(set, empty) | GetSouthWestSmear(set, empty)
            | GetNorthWestSmear(set, empty) | GetSouthEastSmear(set, empty);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetRookAttackSet(ulong set, ulong empty)
            => GetNorthSmear(set, empty) | GetSouthSmear(set, empty)
            | GetEastSmear(set, empty) | GetWestSmear(set, empty);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static ulong GetQueenAttackSet(ulong set, ulong empty)
            => GetNorthEastSmear(set, empty) | GetSouthWestSmear(set, empty)
            | GetNorthWestSmear(set, empty) | GetSouthEastSmear(set, empty)
            | GetNorthSmear(set, empty) | GetSouthSmear(set, empty)
            | GetEastSmear(set, empty) | GetWestSmear(set, empty);
        #endregion
    }
}
