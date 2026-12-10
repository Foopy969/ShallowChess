using System.Numerics;
using System.Runtime.CompilerServices;

namespace ShallowChess2
{
    unsafe static partial class Engine
    {
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        public static Move* GenerateMoves(Move* moves, in Position pos, byte sideToMove)
        {
            ulong target = kingAttacks[pos.kingSQ] & ~(pos.us | pos.attacked);
            SerializeMoves(ref moves, pos.kingSQ, target & pos.them, target & pos.empty);

            if (pos.isDoubleCheck) return moves;

            if (sideToMove == WHITE)
            {
                if ((pos.castlingRight & CASTLE_WK) != 0)
                {
                    *moves++ = new Move(4, 6, KING_CASTLE_FLAG);
                }
                if ((pos.castlingRight & CASTLE_WQ) != 0)
                {
                    *moves++ = new Move(4, 2, QUEEN_CASTLE_FLAG);
                }

                GenerateWhitePawnMoves(ref moves, pos.pawns & pos.us, pos.empty, pos.attacker, pos.blocker, pos.pinned, pos.epSQ, pos.kingSQ);
            }
            else
            {
                if ((pos.castlingRight & CASTLE_BK) != 0)
                {
                    *moves++ = new Move(60, 62, KING_CASTLE_FLAG);
                }
                if ((pos.castlingRight & CASTLE_BQ) != 0)
                {
                    *moves++ = new Move(60, 58, QUEEN_CASTLE_FLAG);
                }

                GenerateBlackPawnMoves(ref moves, pos.pawns & pos.us, pos.empty, pos.attacker, pos.blocker, pos.pinned, pos.epSQ, pos.kingSQ);
            }

            for (ulong i = pos.knights & pos.us & ~pos.pinned; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                target = knightAttacks[fromSQ];

                SerializeMoves(ref moves, fromSQ, target & pos.attacker, target & pos.blocker);
            }

            ulong pin = bishopAttacks[pos.kingSQ];

            for (ulong i = (pos.bishops | pos.queens) & pos.us & pos.pinned & pin; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                target = GetBishopAttack(fromSQ, pos.occupied) & pin;

                SerializeMoves(ref moves, fromSQ, target & pos.attacker, target & pos.blocker);
            }
            for (ulong i = (pos.bishops | pos.queens) & pos.us & ~pos.pinned; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                target = GetBishopAttack(fromSQ, pos.occupied);

                SerializeMoves(ref moves, fromSQ, target & pos.attacker, target & pos.blocker);
            }

            pin = rookAttacks[pos.kingSQ];

            for (ulong i = (pos.rooks | pos.queens) & pos.us & pos.pinned & pin; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                target = GetRookAttack(fromSQ, pos.occupied) & pin;

                SerializeMoves(ref moves, fromSQ, target & pos.attacker, target & pos.blocker);
            }
            for (ulong i = (pos.rooks | pos.queens) & pos.us & ~pos.pinned; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                target = GetRookAttack(fromSQ, pos.occupied);

                SerializeMoves(ref moves, fromSQ, target & pos.attacker, target & pos.blocker);
            }
            return moves;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void GenerateWhitePawnMoves(ref Move* moves, ulong pawns, ulong empty, ulong attacker, ulong blocker, ulong pinned, int epSQ, int kingSQ)
        {
            ulong vert = ~(pinned & ~vertAttacks[kingSQ]);
            ulong diag = ~(pinned & ~diagAttacks[kingSQ]) & ~FILE_H;
            ulong anti = ~(pinned & ~antiAttacks[kingSQ]) & ~FILE_A;

            ulong b1 = vert & blocker >> 8;
            ulong b2 = vert & blocker >> 16 & empty >> 8;

            for (ulong i = pawns & b1 & ~RANK_7; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + NORT, QUIET_FLAG);
            }
            for (ulong i = pawns & b1 & RANK_7; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + NORT, KNIGHT_PROMOTION_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NORT, BISHOP_PROMOTION_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NORT, ROOK_PROMOTION_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NORT, QUEEN_PROMOTION_FLAG);
            }
            for (ulong i = pawns & b2 & RANK_2; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + NONO, DOUBLE_PAWN_PUSH_FLAG);
            }

            b1 = diag & attacker >> 9;
            b2 = anti & attacker >> 7;

            for (ulong i = pawns & b1 & ~RANK_7; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + NOEA, CAPTURE_FLAG);
            }
            for (ulong i = pawns & b1 & RANK_7; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + NOEA, KNIGHT_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NOEA, BISHOP_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NOEA, ROOK_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NOEA, QUEEN_PROMO_CAPTURE_FLAG);
            }
            for (ulong i = pawns & b2 & ~RANK_7; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + NOWE, CAPTURE_FLAG);
            }
            for (ulong i = pawns & b2 & RANK_7; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + NOWE, KNIGHT_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NOWE, BISHOP_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NOWE, ROOK_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + NOWE, QUEEN_PROMO_CAPTURE_FLAG);
            }
            if (epSQ != 0)
            {
                ulong ep = 1ul << epSQ;

                b1 = diag & ep >> 9;
                b2 = anti & ep >> 7;

                for (ulong i = pawns & (b1 | b2); i != 0; i &= i - 1)
                {
                    int fromSQ = BitOperations.TrailingZeroCount(i);
                    *moves++ = new Move(fromSQ, epSQ, EP_CAPTURE_FLAG);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void GenerateBlackPawnMoves(ref Move* moves, ulong pawns, ulong empty, ulong attacker, ulong blocker, ulong pinned, int epSQ, int kingSQ)
        {
            ulong vert = ~(pinned & ~vertAttacks[kingSQ]);
            ulong diag = ~(pinned & ~diagAttacks[kingSQ]) & ~FILE_A;
            ulong anti = ~(pinned & ~antiAttacks[kingSQ]) & ~FILE_H;

            ulong b1 = vert & blocker << 8;
            ulong b2 = vert & blocker << 16 & empty << 8;

            for (ulong i = pawns & b1 & ~RANK_2; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + SOUT, QUIET_FLAG);
            }
            for (ulong i = pawns & b1 & RANK_2; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + SOUT, KNIGHT_PROMOTION_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOUT, BISHOP_PROMOTION_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOUT, ROOK_PROMOTION_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOUT, QUEEN_PROMOTION_FLAG);
            }
            for (ulong i = pawns & b2 & RANK_7; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + SOSO, DOUBLE_PAWN_PUSH_FLAG);
            }

            b1 = anti & attacker << 7;
            b2 = diag & attacker << 9;

            for (ulong i = pawns & b1 & ~RANK_2; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + SOEA, CAPTURE_FLAG);
            }
            for (ulong i = pawns & b1 & RANK_2; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + SOEA, KNIGHT_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOEA, BISHOP_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOEA, ROOK_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOEA, QUEEN_PROMO_CAPTURE_FLAG);
            }
            for (ulong i = pawns & b2 & ~RANK_2; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + SOWE, CAPTURE_FLAG);
            }
            for (ulong i = pawns & b2 & RANK_2; i != 0; i &= i - 1)
            {
                int fromSQ = BitOperations.TrailingZeroCount(i);
                *moves++ = new Move(fromSQ, fromSQ + SOWE, KNIGHT_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOWE, BISHOP_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOWE, ROOK_PROMO_CAPTURE_FLAG);
                *moves++ = new Move(fromSQ, fromSQ + SOWE, QUEEN_PROMO_CAPTURE_FLAG);
            }
            if (epSQ != 0)
            {
                ulong ep = 1ul << epSQ;

                b1 = anti & ep << 7;
                b2 = diag & ep << 9;

                for (ulong i = pawns & (b1 | b2); i != 0; i &= i - 1)
                {
                    int fromSQ = BitOperations.TrailingZeroCount(i);
                    *moves++ = new Move(fromSQ, epSQ, EP_CAPTURE_FLAG);
                }
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static void SerializeMoves(ref Move* moves, int fromSQ, ulong attacks, ulong blocks)
        {
            for (ulong i = blocks; i != 0; i &= i - 1)
            {
                *moves++ = new Move(fromSQ, BitOperations.TrailingZeroCount(i), QUIET_FLAG);
            }
            for (ulong i = attacks; i != 0; i &= i - 1)
            {
                *moves++ = new Move(fromSQ, BitOperations.TrailingZeroCount(i), CAPTURE_FLAG);
            }
        }
    }
}
