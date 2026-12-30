namespace Checkers.Core;

public class Board
{
    private Piece?[,] cells = new Piece?[9, 9];

    public Piece? GetPiece(int row, int column)
    {
        return cells[row, column];
    }

    public void InitializeBoard(Player playerOne, Player playerTwo)
    {
        for (int row = 0; row < cells.GetLength(0); row++)
        {
            for (int column = 0; column < cells.GetLength(1); column++)
            {
                if ((row + column) % 2 != 0)
                {
                    if (row < 3)
                    {
                        cells[row, column] = new Pawn(playerTwo);
                    } else if (row > 4)
                    {
                        cells[row, column] = new Pawn(playerOne);
                    }
                    
                }
            }
        }
    }
}