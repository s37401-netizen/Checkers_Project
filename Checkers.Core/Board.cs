namespace Checkers.Core;

public class Board
{
    private Piece?[,] cells = new Piece?[8, 8];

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
    
    public int GetColumn(string column)
    {
        int col = column[0] - 'A';
        return col;
    }

    public int GetRow(string column)
    {
        int num = column[1] - '0';
        int row = 8 - num;
        return row;
    }
    
    public void MovePiece(int fromRow, int fromColumn, int toRow, int toColumn)
    {
        if ((fromRow >= 0 && fromRow < cells.GetLength(0)
                          && fromColumn >= 0 && fromColumn < cells.GetLength(1)
                          && toRow >= 0 && toRow < cells.GetLength(0) && toColumn >= 0
                          && toColumn < cells.GetLength(1)))
        {

            if ((cells[fromRow, fromColumn] != null) && (cells[toRow, toColumn] == null)
                                                     && (Math.Abs(toColumn - fromColumn) == 1 &&
                                                         Math.Abs(toRow - fromRow) == 1))
            {
                if ((cells[fromRow, fromColumn].Owner.Color == PieceColor.White)
                    && (toRow - fromRow == -1)
                    || ((cells[fromRow, fromColumn].Owner.Color == PieceColor.Black)
                        && (toRow - fromRow == 1)))
                {
                    cells[toRow, toColumn] = cells[fromRow, fromColumn];
                    cells[fromRow, fromColumn] = null;
                }
            }
        }
    }

    public bool CanCapture(int fromRow, int fromColumn, int toRow, int toColumn)
    {
        if ((fromRow >= 0 && fromRow < cells.GetLength(0)) 
            && (fromColumn >= 0 && fromColumn < cells.GetLength(1)
            && (toRow >= 0 && toRow < cells.GetLength(0)
            && (toColumn >= 0 && toColumn < cells.GetLength(1))))){
            if (cells[fromRow, fromColumn] != null && cells[toRow, toColumn] == null)
            {
                int middleRow = (toRow + fromRow) /2;
                int middleColumn = (toColumn + fromColumn) / 2;
                int distanceColumn = Math.Abs(toColumn - fromColumn);
                int  distanceRow = Math.Abs(toRow - fromRow);
                if (distanceRow == 2 && distanceColumn == 2)
                {
                    if (cells[middleRow, middleColumn] != null
                        && cells[middleRow, middleColumn].Owner.Color != cells[fromRow, fromColumn].Owner.Color)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    public void CapturePiece(int fromRow, int fromColumn, int toRow, int toColumn)
    {
        if (CanCapture(fromRow, fromColumn, toRow, toColumn))
        {
            int middleRow = (toRow + fromRow) /2;
            int middleColumn = (toColumn + fromColumn) / 2;
            cells[toRow, toColumn] = cells[fromRow, fromColumn];
            cells[middleRow, middleColumn] = null;
            cells[fromRow, fromColumn] = null;
        }
    }

    public bool HasCapture(Player player)
    {
        for (int y = 0; y < cells.GetLength(0); y++)
        {
            for (int x = 0; x < cells.GetLength(1); x++)
            {
                if (cells[y, x] != null && cells[y, x].Owner.Color == player.Color)
                {
                    if (CanCapture(y, x, y - 2, x - 2)
                        || CanCapture(y,x,y + 2,x + 2)
                        || CanCapture(y,x,y + 2,x - 2)
                        || CanCapture(y,x,y - 2,x + 2))
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
}

