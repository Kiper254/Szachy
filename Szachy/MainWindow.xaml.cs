
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Szachy.Models;

namespace Szachy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Board _board = new();
        private readonly Button[,] _buttons = new Button[8, 8];
        private (int r, int c)? _selected;
        private List<(int r, int c)> _legalMoves = new();

        public MainWindow()
        {
            InitializeComponent();
            BuildBoardUi();
            RefreshBoardUi();
        }

        private void BuildBoardUi()
        {
            BoardGrid.Children.Clear();
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    var b = new Button
                    {
                        FontSize = 28,
                        Padding = new Thickness(0),
                        Tag = (r, c),
                        Background = GetSquareBrush(r, c),
                        BorderThickness = new Thickness(0)
                    };
                    b.Click += Square_Click;
                    _buttons[r, c] = b;
                    BoardGrid.Children.Add(b);
                }
        }

        private void Square_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;
            var pos = ((int r, int c))btn.Tag;

            var piece = _board.GetAt(pos);
            if (_selected == null)
            {
                if (piece != null && piece.Color == _board.CurrentTurn)
                {
                    _selected = pos;
                    _legalMoves = new List<(int r, int c)>(_board.GetLegalMoves(pos));
                }
            }
            else
            {
                if (_legalMoves.Contains(pos))
                {
                    var from = _selected.Value;
                    _board.MakeMove(from, pos);

                    _selected = null;
                    _legalMoves.Clear();

                    RefreshBoardUi();
                    EvaluateGameState();
                    return;
                }
                else
                {
                    if (piece != null && piece.Color == _board.CurrentTurn)
                    {
                        _selected = pos;
                        _legalMoves = new List<(int r, int c)>(_board.GetLegalMoves(pos));
                    }
                    else
                    {
                        _selected = null;
                        _legalMoves.Clear();
                    }
                }
            }

            RefreshBoardUi();
        }

        private void RefreshBoardUi()
        {
            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                {
                    var btn = _buttons[r, c];
                    var piece = _board.Squares[r, c];
                    btn.Content = piece == null ? string.Empty : GetPieceGlyph(piece);
                    btn.Background = GetSquareBrush(r, c);

                    if (_selected.HasValue && _selected.Value == (r, c))
                    {
                        btn.Background = Brushes.Yellow;
                    }
                    else if (_legalMoves.Contains((r, c)))
                    {
                        btn.Background = Brushes.LightGreen;
                    }
                }

            StatusLabel.Content = $"Tura: {_board.CurrentTurn} {(_board.IsInCheck(_board.CurrentTurn) ? "(SZACH)" : "")}";
        }

        private void EvaluateGameState()
        {
            var next = _board.CurrentTurn;

            bool hasMove = _board.HasAnyLegalMove(next);
            bool inCheck = _board.IsInCheck(next);

            if (!hasMove)
            {
                if (inCheck)
                {
                    MessageBox.Show($"Mat! Wygrały {(next == PieceColor.White ? "czarne" : "białe")}.", "Koniec gry", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Pat (remis).", "Koniec gry", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }

            RefreshBoardUi();
        }

        private static Brush GetSquareBrush(int r, int c)
        {
            return (r + c) % 2 == 0 ? Brushes.Beige : Brushes.Sienna;
        }

        private static string GetPieceGlyph(Piece p)
        {
            return (p.Color, p.Type) switch
            {
                (PieceColor.White, PieceType.King) => "♔",
                (PieceColor.White, PieceType.Queen) => "♕",
                (PieceColor.White, PieceType.Rook) => "♖",
                (PieceColor.White, PieceType.Bishop) => "♗",
                (PieceColor.White, PieceType.Knight) => "♘",
                (PieceColor.White, PieceType.Pawn) => "♙",

                (PieceColor.Black, PieceType.King) => "♚",
                (PieceColor.Black, PieceType.Queen) => "♛",
                (PieceColor.Black, PieceType.Rook) => "♜",
                (PieceColor.Black, PieceType.Bishop) => "♝",
                (PieceColor.Black, PieceType.Knight) => "♞",
                (PieceColor.Black, PieceType.Pawn) => "♟",

                _ => "?"
            };
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _board.Initialize();
            _selected = null;
            _legalMoves.Clear();
            RefreshBoardUi();
        }
    }
}