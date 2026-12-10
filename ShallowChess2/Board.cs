using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using static ShallowChess2.Engine;

namespace ShallowChess2
{
    [StructLayout(LayoutKind.Sequential, Size = 44)]
    internal readonly struct Board
    {
        internal readonly ulong bb0, bb1, bb2, bb3;
        internal readonly int epSQ, halfmove, castlingRight;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Board(ulong bb0, ulong bb1, ulong bb2, ulong bb3, int epSQ, int castlingRight, int halfmove)
        {
            this.bb0 = bb0;
            this.bb1 = bb1;
            this.bb2 = bb2;
            this.bb3 = bb3;
            this.epSQ = epSQ;
            this.halfmove = halfmove;
            this.castlingRight = castlingRight;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal readonly int GetPiece(int sq)
        {
            return (int)(bb0 >> sq & 1 | (bb1 >> sq & 1) * 2 | (bb2 >> sq & 1) * 4 | (bb3 >> sq & 1) * 8);
        }

        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal readonly Board Make(Move move)
        {
            ulong toBB = 1ul << move.to;
            ulong fromBB = 1ul << move.from;

            ulong mov = toBB | fromBB;
            ulong rem;

            int piece = GetPiece(move.from);

            int castlingRight = this.castlingRight;

            if ((mov & 0x9100000000000091ul) != 0) // reset castle flags
            {
                castlingRight &= ~((mov & 0x90ul) != 0 ? CASTLE_WK : 0);
                castlingRight &= ~((mov & 0x11ul) != 0 ? CASTLE_WQ : 0);
                castlingRight &= ~((mov & 0x9000000000000000ul) != 0 ? CASTLE_BK : 0);
                castlingRight &= ~((mov & 0x1100000000000000ul) != 0 ? CASTLE_BQ : 0);
            }

            switch (move.flag)
            {
                case QUIET_FLAG:
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0      , bb1 ^ mov, bb2      , bb3      , 0, castlingRight, 0);
                        case WHITE_KNIGHT:
                            return new Board(bb0      , bb1      , bb2 ^ mov, bb3      , 0, castlingRight, halfmove + 1);
                        case WHITE_BISHOP:                                                     
                            return new Board(bb0      , bb1 ^ mov, bb2 ^ mov, bb3      , 0, castlingRight, halfmove + 1);
                        case WHITE_ROOK:                                                       
                            return new Board(bb0      , bb1      , bb2      , bb3 ^ mov, 0, castlingRight, halfmove + 1);
                        case WHITE_QUEEN:                                                       
                            return new Board(bb0      , bb1 ^ mov, bb2      , bb3 ^ mov, 0, castlingRight, halfmove + 1);
                        case WHITE_KING:                                                       
                            return new Board(bb0      , bb1      , bb2 ^ mov, bb3 ^ mov, 0, castlingRight, halfmove + 1);
                        case BLACK_PAWN:                                                        
                            return new Board(bb0 ^ mov, bb1 ^ mov, bb2,       bb3      , 0, castlingRight, 0);
                        case BLACK_KNIGHT:                                                      
                            return new Board(bb0 ^ mov, bb1      , bb2 ^ mov, bb3      , 0, castlingRight, halfmove + 1);
                        case BLACK_BISHOP:                                                      
                            return new Board(bb0 ^ mov, bb1 ^ mov, bb2 ^ mov, bb3      , 0, castlingRight, halfmove + 1);
                        case BLACK_ROOK:                                                         
                            return new Board(bb0 ^ mov, bb1      , bb2      , bb3 ^ mov, 0, castlingRight, halfmove + 1);
                        case BLACK_QUEEN:                                                        
                            return new Board(bb0 ^ mov, bb1 ^ mov, bb2      , bb3 ^ mov, 0, castlingRight, halfmove + 1);
                        case BLACK_KING:
                            return new Board(bb0 ^ mov, bb1      , bb2 ^ mov, bb3 ^ mov, 0, castlingRight, halfmove + 1);
                    }
                    break;
                case DOUBLE_PAWN_PUSH_FLAG:
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0      , bb1 ^ mov, bb2, bb3, move.to + SOUT, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 ^ mov, bb2, bb3, move.to + NORT, castlingRight, 0);
                    }
                    break;
                case KING_CASTLE_FLAG:
                    switch (piece)
                    {
                        case WHITE_KING:
                            return new Board(bb0            , bb1, bb2 ^ mov, bb3 ^ wrk ^ mov, 0, castlingRight, halfmove + 1);
                        case BLACK_KING:
                            return new Board(bb0 ^ brk ^ mov, bb1, bb2 ^ mov, bb3 ^ brk ^ mov, 0, castlingRight, halfmove + 1);
                    }
                    break;
                case QUEEN_CASTLE_FLAG:
                    switch (piece)
                    {
                        case WHITE_KING:
                            return new Board(bb0            , bb1, bb2 ^ mov, bb3 ^ wrq ^ mov, 0, castlingRight, halfmove + 1);
                        case BLACK_KING:
                            return new Board(bb0 ^ brq ^ mov, bb1, bb2 ^ mov, bb3 ^ brq ^ mov, 0, castlingRight, halfmove + 1);
                    }
                    break;
                case CAPTURE_FLAG:
                    rem = ~toBB;
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0 & rem, bb1 & rem ^ mov, bb2 & rem      , bb3 & rem      , 0, castlingRight, 0);
                        case WHITE_KNIGHT:                                                                             
                            return new Board(bb0 & rem, bb1 & rem      , bb2 & rem ^ mov, bb3 & rem      , 0, castlingRight, 0);
                        case WHITE_BISHOP:                                                                             
                            return new Board(bb0 & rem, bb1 & rem ^ mov, bb2 & rem ^ mov, bb3 & rem      , 0, castlingRight, 0);
                        case WHITE_ROOK:                                                                               
                            return new Board(bb0 & rem, bb1 & rem      , bb2 & rem      , bb3 & rem ^ mov, 0, castlingRight, 0);
                        case WHITE_QUEEN:                                                                            
                            return new Board(bb0 & rem, bb1 & rem ^ mov, bb2 & rem      , bb3 & rem ^ mov, 0, castlingRight, 0);
                        case WHITE_KING:                                                                 
                            return new Board(bb0 & rem, bb1 & rem      , bb2 & rem ^ mov, bb3 & rem ^ mov, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 & rem ^ mov, bb2 & rem,       bb3 & rem      , 0, castlingRight, 0);
                        case BLACK_KNIGHT:                                                               
                            return new Board(bb0 ^ mov, bb1 & rem      , bb2 & rem ^ mov, bb3 & rem      , 0, castlingRight, 0);
                        case BLACK_BISHOP:                                                               
                            return new Board(bb0 ^ mov, bb1 & rem ^ mov, bb2 & rem ^ mov, bb3 & rem      , 0, castlingRight, 0);
                        case BLACK_ROOK:                                                                               
                            return new Board(bb0 ^ mov, bb1 & rem      , bb2 & rem      , bb3 & rem ^ mov, 0, castlingRight, 0);
                        case BLACK_QUEEN:                                                                               
                            return new Board(bb0 ^ mov, bb1 & rem ^ mov, bb2 & rem      , bb3 & rem ^ mov, 0, castlingRight, 0);
                        case BLACK_KING:                                                                                 
                            return new Board(bb0 ^ mov, bb1 & rem,       bb2 & rem ^ mov, bb3 & rem ^ mov, 0, castlingRight, 0);
                    }
                    break;
                case EP_CAPTURE_FLAG:
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            rem = ~(1ul << (move.to + SOUT));
                            return new Board(bb0 & rem, bb1 & rem ^ mov, bb2 & rem, bb3 & rem, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            rem = ~(1ul << (move.to + NORT));
                            return new Board(bb0 ^ mov, bb1 & rem ^ mov, bb2 & rem, bb3 & rem, 0, castlingRight, 0);
                    }
                    break;
                case KNIGHT_PROMOTION_FLAG: 
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0      , bb1 ^ fromBB, bb2 ^ toBB, bb3, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 ^ fromBB, bb2 ^ toBB, bb3, 0, castlingRight, 0);
                    }
                    break;
                case BISHOP_PROMOTION_FLAG:
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0      , bb1 ^ mov, bb2 ^ toBB, bb3, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 ^ mov, bb2 ^ toBB, bb3, 0, castlingRight, 0);
                    }
                    break;
                case ROOK_PROMOTION_FLAG:
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0      , bb1 ^ fromBB, bb2, bb3 ^ toBB, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 ^ fromBB, bb2, bb3 ^ toBB, 0, castlingRight, 0);
                    }
                    break;
                case QUEEN_PROMOTION_FLAG:
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0      , bb1 ^ mov, bb2, bb3 ^ toBB, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 ^ mov, bb2, bb3 ^ toBB, 0, castlingRight, 0);
                    }
                    break;
                case KNIGHT_PROMO_CAPTURE_FLAG:
                    rem = ~toBB;
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0 & rem, bb1 & rem ^ fromBB, bb2 | toBB, bb3 & rem, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 & rem ^ fromBB, bb2 | toBB, bb3 & rem, 0, castlingRight, 0);
                    }
                    break;
                case BISHOP_PROMO_CAPTURE_FLAG:
                    rem = ~toBB;
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0 & rem, bb1 & rem ^ mov, bb2 | toBB, bb3 & rem, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 & rem ^ mov, bb2 | toBB, bb3 & rem, 0, castlingRight, 0);
                    }
                    break;
                case ROOK_PROMO_CAPTURE_FLAG:
                    rem = ~toBB;
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0 & rem, bb1 & rem ^ fromBB, bb2 & rem, bb3 | toBB, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 & rem ^ fromBB, bb2 & rem, bb3 | toBB, 0, castlingRight, 0);
                    }
                    break;
                case QUEEN_PROMO_CAPTURE_FLAG:
                    rem = ~toBB;
                    switch (piece)
                    {
                        case WHITE_PAWN:
                            return new Board(bb0 & rem, bb1 & rem ^ mov, bb2 & rem, bb3 | toBB, 0, castlingRight, 0);
                        case BLACK_PAWN:
                            return new Board(bb0 ^ mov, bb1 & rem ^ mov, bb2 & rem, bb3 | toBB, 0, castlingRight, 0);
                    }
                    break;
            }

            throw new ArgumentException("Invalid move: " + move + " " + move.flag + " " + piece);
        }

        public override string ToString()
        {
            string result = "";
            for (int i = 56; i >= 0; i -= 8)
            {
                for (int j = 0; j < 8; j++)
                {
                    result += "._PpNnBbRrQqKk"[GetPiece(i + j)];
                }
                result += '\n';
            }
            return result;
        }
    }
}
