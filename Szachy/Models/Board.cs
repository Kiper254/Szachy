
using System;
using System.Collections.Generic;
using System.Linq;

namespace Szachy.Models
{
    public sealed class Board
    {
        public Piece?[,] Squares { get; private set; } = new Piece?[8, 8];
        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;

        public Board()
        {
            Initialize();
        }

        public void Initialize()
        {
            Squares = new Piece?[8, 8];

            Squares[0, 0] = new Piece(PieceType.Rook, PieceColor.Black);
            Squares[0, 1] = new Piece(PieceType.Knight, PieceColor.Black);
            Squares[0, 2] = new Piece(PieceType.Bishop, PieceColor.Black);
            Squares[0, 3] = new Piece(PieceType.Queen, PieceColor.Black);
            Squares[0, 4] = new Piece(PieceType.King, PieceColor.Black);
            Squares[0, 5] = new Piece(PieceType.Bishop, PieceColor.Black);
            Squares[0, 6] = new Piece(PieceType.Knight, PieceColor.Black);
            Squares[0, 7] = new Piece(PieceType.Rook, PieceColor.Black);

            for (int c = 0; c < 8; c++)
                Squares[1, c] = new Piece(PieceType.Pawn, PieceColor.Black);

            for (int c = 0; c < 8; c++)
                Squares[6, c] = new Piece(PieceType.Pawn, PieceColor.White);

            Squares[7, 0] = new Piece(PieceType.Rook, PieceColor.White);
            Squares[7, 1] = new Piece(PieceType.Knight, PieceColor.White);
            Squares[7, 2] = new Piece(PieceType.Bishop, PieceColor.White);
            Squares[7, 3] = new Piece(PieceType.Queen, PieceColor.White);
            Squares[7, 4] = new Piece(PieceType.King, PieceColor.White);
            Squares[7, 5] = new Piece(PieceType.Bishop, PieceColor.White);
            Squares[7, 6] = new Piece(PieceType.Knight, PieceColor.White);
            Squares[7, 7] = new Piece(PieceType.Rook, PieceColor.White);
        }

        public Piece? GetAt((int r, int c) pos) => Squares[pos.r, pos.c];

        public bool InBounds((int r, int c) p) => p.r >= 0 && p.r < 8 && p.c >= 0 && p.c < 8;

        public IEnumerable<(int r, int c)> GetAllLegalMoves(PieceColor color)
        {
            var moves = new List<(int r1, int c1, int r2, int c2)>();
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    var p = Squares[r, c];
                    if (p != null && p.Color == color)
                    {
                        foreach (var trg in GetLegalMoves((r, c)))
                            moves.Add((r, c, trg.r, trg.c));
                    }
                }

            return moves.Select(t => (t.r1, t.c1)); 
        }

        public IEnumerable<(int r, int c)> GetLegalMoves((int r, int c) from)
        {
            var piece = GetAt(from);
            if (piece == null || piece.Color != CurrentTurn)
                return Array.Empty<(int r, int c)>();

            var candidateMoves = GeneratePseudoLegalMoves(from, piece);

            var legal = new List<(int r, int c)>();
            foreach (var to in candidateMoves)
            {
                var clone = CloneSquares();
                clone[to.r, to.c] = clone[from.r, from.c];
                clone[from.r, from.c] = null;

                if (!WouldKingBeInCheckAfter(clone, piece.Color))
                    legal.Add(to);
            }

            return legal;
        }

        private IEnumerable<(int r, int c)> GeneratePseudoLegalMoves((int r, int c) from, Piece piece)
        {
            var res = new List<(int r, int c)>();
            int r = from.r, c = from.c;
            var dir = piece.Color == PieceColor.White ? -1 : 1; 

            switch (piece.Type)
            {
                case PieceType.Pawn:
                    var one = (r + dir, c);
                    if (InBounds(one) && GetAt(one) == null)
                    {
                        res.Add(one);
                        var startRank = piece.Color == PieceColor.White ? 6 : 1;
                        var two = (r + 2 * dir, c);
                        if (r == startRank && InBounds(two) && GetAt(two) == null)
                            res.Add(two);
                    }
                    foreach (var dc in new[] { -1, 1 })
                    {
                        var cap = (r + dir, c + dc);
                        if (InBounds(cap) && GetAt(cap) is Piece p && p.Color != piece.Color)
                            res.Add(cap);
                    }
                    break;

                case PieceType.Knight:
                    foreach (var d in new (int dr, int dc)[] {
                        (-2,-1),(-2,1),(-1,-2),(-1,2),(1,-2),(1,2),(2,-1),(2,1)
                    })
                    {
                        var tgt = (r + d.dr, c + d.dc);
                        if (!InBounds(tgt)) continue;
                        var t = GetAt(tgt);
                        if (t == null || t.Color != piece.Color) res.Add(tgt);
                    }
                    break;

                case PieceType.Bishop:
                    AddSlidingMoves(res, from, piece, new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) });
                    break;

                case PieceType.Rook:
                    AddSlidingMoves(res, from, piece, new[] { (-1, 0), (1, 0), (0, -1), (0, 1) });
                    break;

                case PieceType.Queen:
                    AddSlidingMoves(res, from, piece, new[] { (-1, -1), (-1, 1), (1, -1), (1, 1), (-1, 0), (1, 0), (0, -1), (0, 1) });
                    break;

                case PieceType.King:
                    foreach (var d in new (int dr, int dc)[] { (-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1) })
                    {
                        var tgt = (r + d.dr, c + d.dc);
                        if (!InBounds(tgt)) continue;
                        var t = GetAt(tgt);
                        if (t == null || t.Color != piece.Color) res.Add(tgt);
                    }
                    break;
            }

            return res;
        }

        private void AddSlidingMoves(List<(int r, int c)> res, (int r, int c) from, Piece piece, (int dr, int dc)[] directions)
        {
            foreach (var d in directions)
            {
                int rr = from.r + d.dr, cc = from.c + d.dc;
                while (rr >= 0 && rr < 8 && cc >= 0 && cc < 8)
                {
                    var at = GetAt((rr, cc));
                    if (at == null)
                    {
                        res.Add((rr, cc));
                    }
                    else
                    {
                        if (at.Color != piece.Color) res.Add((rr, cc));
                        break;
                    }

                    rr += d.dr; cc += d.dc;
                }
            }
        }

        private Piece?[,] CloneSquares()
        {
            var clone = new Piece?[8, 8];
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    clone[r, c] = Squares[r, c] == null ? null : Squares[r, c]!.Clone();
            return clone;
        }

        private bool WouldKingBeInCheckAfter(Piece?[,] state, PieceColor color)
        {
            (int r, int c)? kingPos = null;
            for (int rr = 0; rr < 8; rr++)
                for (int cc = 0; cc < 8; cc++)
                {
                    var p = state[rr, cc];
                    if (p != null && p.Color == color && p.Type == PieceType.King)
                    {
                        kingPos = (rr, cc);
                        break;
                    }
                }

            if (kingPos == null)
                return true; 

            return IsSquareAttacked(state, kingPos.Value, OpponentOf(color));
        }

        private static PieceColor OpponentOf(PieceColor c) => c == PieceColor.White ? PieceColor.Black : PieceColor.White;

        private bool IsSquareAttacked(Piece?[,] state, (int r, int c) square, PieceColor byColor)
        {
            foreach (var d in new (int dr, int dc)[] {
                        (-2,-1),(-2,1),(-1,-2),(-1,2),(1,-2),(1,2),(2,-1),(2,1)
                    })
            {
                var rr = square.r + d.dr;
                var cc = square.c + d.dc;
                if (rr >= 0 && rr < 8 && cc >= 0 && cc < 8)
                {
                    var p = state[rr, cc];
                    if (p != null && p.Color == byColor && p.Type == PieceType.Knight) return true;
                }
            }

            int pawnDir = byColor == PieceColor.White ? -1 : 1;
            foreach (var dc in new[] { -1, 1 })
            {
                var rr = square.r + pawnDir;
                var cc = square.c + dc;
                if (rr >= 0 && rr < 8 && cc >= 0 && cc < 8)
                {
                    var p = state[rr, cc];
                    if (p != null && p.Color == byColor && p.Type == PieceType.Pawn) return true;
                }
            }
            foreach (var d in new (int dr, int dc)[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
            {
                int rr = square.r + d.dr, cc = square.c + d.dc;
                while (rr >= 0 && rr < 8 && cc >= 0 && cc < 8)
                {
                    var p = state[rr, cc];
                    if (p != null)
                    {
                        if (p.Color == byColor && (p.Type == PieceType.Rook || p.Type == PieceType.Queen)) return true;
                        break;
                    }
                    rr += d.dr; cc += d.dc;
                }
            }
            foreach (var d in new (int dr, int dc)[] { (-1, -1), (-1, 1), (1, -1), (1, 1) })
            {
                int rr = square.r + d.dr, cc = square.c + d.dc;
                while (rr >= 0 && rr < 8 && cc >= 0 && cc < 8)
                {
                    var p = state[rr, cc];
                    if (p != null)
                    {
                        if (p.Color == byColor && (p.Type == PieceType.Bishop || p.Type == PieceType.Queen)) return true;
                        break;
                    }
                    rr += d.dr; cc += d.dc;
                }
            }

            foreach (var d in new (int dr, int dc)[] { (-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1) })
            {
                var rr = square.r + d.dr;
                var cc = square.c + d.dc;
                if (rr >= 0 && rr < 8 && cc >= 0 && cc < 8)
                {
                    var p = state[rr, cc];
                    if (p != null && p.Color == byColor && p.Type == PieceType.King) return true;
                }
            }

            return false;
        }

        public void MakeMove((int r, int c) from, (int r, int c) to)
        {
            var moving = GetAt(from);
            if (moving == null) return;

            Squares[to.r, to.c] = moving;
            Squares[from.r, from.c] = null;

            if (moving.Type == PieceType.Pawn)
            {
                if ((moving.Color == PieceColor.White && to.r == 0) || (moving.Color == PieceColor.Black && to.r == 7))
                {
                    Squares[to.r, to.c] = new Piece(PieceType.Queen, moving.Color); 
                }
            }

            CurrentTurn = OpponentOf(CurrentTurn);
        }

        public bool IsInCheck(PieceColor color)
        {
            (int r, int c)? kingPos = null;
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    var p = Squares[r, c];
                    if (p != null && p.Color == color && p.Type == PieceType.King)
                    {
                        kingPos = (r, c);
                        break;
                    }
                }

            if (kingPos == null) return true;
            return IsSquareAttacked(Squares, kingPos.Value, OpponentOf(color));
        }

        public bool HasAnyLegalMove(PieceColor color)
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    var p = Squares[r, c];
                    if (p != null && p.Color == color)
                    {
                        if (GetLegalMoves((r, c)).Any())
                            return true;
                    }
                }
            return false;
        }
    }
}