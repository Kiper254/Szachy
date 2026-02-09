
using System;

namespace Szachy.Models
{
    public enum PieceType
    {
        King,
        Queen,
        Rook,
        Bishop,
        Knight,
        Pawn
    }

    public enum PieceColor
    {
        White,
        Black
    }

    public sealed class Piece
    {
        public PieceType Type { get; init; }
        public PieceColor Color { get; init; }

        public Piece(PieceType type, PieceColor color)
        {
            Type = type;
            Color = color;
        }

        public Piece Clone() => new Piece(Type, Color);
    }
}