using Checkers.Core;

namespace Checkers.App;

public static class BoardRenderer
{
    public static void Render(Board board)
    {
        Console.WriteLine("  A B C D E F G H");

        for (int row = 0; row < 8; row++)
        {
            Console.Write((8 - row) + " ");

            for (int column = 0; column < 8; column++)
            {
                Piece? piece = board.GetPiece(row, column);

                if (piece == null)
                {
                    Console.Write(". ");
                }
                else if (piece.Owner.Color == PieceColor.White)
                {
                    Console.Write("W ");
                }
                else
                {
                    Console.Write("B ");
                }
            }

            Console.WriteLine();
        }
    }
}