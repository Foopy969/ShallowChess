namespace ShallowChess2
{
    unsafe static partial class Engine
    {
        public const byte
            WHITE        = 0b0000,
            BLACK        = 0b0001,
            NONE         = 0b0000,
            WHITE_PAWN   = 0b0010,
            WHITE_KNIGHT = 0b0100,
            WHITE_BISHOP = 0b0110,
            WHITE_ROOK   = 0b1000,
            WHITE_QUEEN  = 0b1010,
            WHITE_KING   = 0b1100,
            BLACK_PAWN   = 0b0011,
            BLACK_KNIGHT = 0b0101,
            BLACK_BISHOP = 0b0111,
            BLACK_ROOK   = 0b1001,
            BLACK_QUEEN  = 0b1011,
            BLACK_KING   = 0b1101;


        public const byte
            CASTLE_Q = 0b0101,
            CASTLE_K = 0b1010,
            CASTLE_BQ = 0b0001,
            CASTLE_BK = 0b0010,
            CASTLE_WQ = 0b0100,
            CASTLE_WK = 0b1000,
            CASTLE_B  = 0b0011,
            CASTLE_W  = 0b1100;

        public const ulong 
            wrk = 0xa0ul,
            brk = 0xa000000000000000ul,
            wrq = 0x9ul,
            brq = 0x900000000000000ul;

        public const int
            MAX_MOVE = 218;

        public const byte
            QUIET_FLAG                = 0b0000,
            DOUBLE_PAWN_PUSH_FLAG     = 0b0001,
            KING_CASTLE_FLAG          = 0b0010,
            QUEEN_CASTLE_FLAG         = 0b0011,
            CAPTURE_FLAG              = 0b0100,
            EP_CAPTURE_FLAG           = 0b0101,
            KNIGHT_PROMOTION_FLAG     = 0b1000,
            BISHOP_PROMOTION_FLAG     = 0b1001,
            ROOK_PROMOTION_FLAG       = 0b1010,
            QUEEN_PROMOTION_FLAG      = 0b1011,
            KNIGHT_PROMO_CAPTURE_FLAG = 0b1100,
            BISHOP_PROMO_CAPTURE_FLAG = 0b1101,
            ROOK_PROMO_CAPTURE_FLAG   = 0b1110,
            QUEEN_PROMO_CAPTURE_FLAG  = 0b1111;

        public const ulong
            RANK_1 = 0xfful,
            RANK_2 = RANK_1 << 8,
            RANK_3 = RANK_2 << 8,
            RANK_4 = RANK_3 << 8,
            RANK_5 = RANK_4 << 8,
            RANK_6 = RANK_5 << 8,
            RANK_7 = RANK_6 << 8,
            RANK_8 = RANK_7 << 8,
            FILE_A = 0x0101010101010101ul,
            FILE_B = FILE_A << 1,
            FILE_C = FILE_B << 1,
            FILE_D = FILE_C << 1,
            FILE_E = FILE_D << 1,
            FILE_F = FILE_E << 1,
            FILE_G = FILE_F << 1,
            FILE_H = FILE_G << 1;

        public const int
            NORT = +8,
            NOEA = +9,
            EAST = +1,
            SOEA = -7,
            SOUT = -8,
            SOWE = -9,
            WEST = -1,
            NOWE = +7,
            NONO = +16,
            SOSO = -16;

        public const ulong 
            HIGH_BIT = 0x8000000000000000ul,
            LOW_BIT = 0x1ul;

        public enum GameState
        {
            DEFAULT,
            LOST,
            DREW,
        }

        enum enumSquare
        {
            a1, b1, c1, d1, e1, f1, g1, h1,
            a2, b2, c2, d2, e2, f2, g2, h2,
            a3, b3, c3, d3, e3, f3, g3, h3,
            a4, b4, c4, d4, e4, f4, g4, h4,
            a5, b5, c5, d5, e5, f5, g5, h5,
            a6, b6, c6, d6, e6, f6, g6, h6,
            a7, b7, c7, d7, e7, f7, g7, h7,
            a8, b8, c8, d8, e8, f8, g8, h8
        };
    }
}
