using Checkers.Core;
using Checkers.App;

Player playerOne = new Player(PieceColor.White);
Player playerTwo = new Player(PieceColor.Black);

Board board = new Board();

board.InitializeBoard(playerOne, playerTwo);

while (true)
{
    BoardRenderer.Render(board);
    string? oldCoordinates;
    do
    {
        oldCoordinates = Console.ReadLine();
    } while (oldCoordinates == null
             || oldCoordinates.Length != 2
             || !"ABCDEFGH".Contains(oldCoordinates[0])
             || !"12345678".Contains(oldCoordinates[1]));
    
    string? newCoordinates;
    do
    {
        newCoordinates = Console.ReadLine();
    } while (newCoordinates == null 
             || newCoordinates.Length != 2
             || !"ABCDEFGH".Contains(newCoordinates[0])
             || !"12345678".Contains(newCoordinates[1]));
    int y = board.GetRow(oldCoordinates);
    int x = board.GetColumn(oldCoordinates);
    int y1 = board.GetRow(newCoordinates);
    int x1 = board.GetColumn(newCoordinates);
    Console.WriteLine(board.CanCapture(y, x, y1, x1));
    
    Piece? piece = board.GetPiece(y, x);
    
    if (piece != null && board.CanCapture(y, x, y1, x1))
    {
        board.CapturePiece(y, x, y1,x1);
    }
    else if (piece != null && !board.HasCapture(piece.Owner))
    {
        board.MovePiece(y, x, y1, x1);
    }
    else
    {
        Console.WriteLine("Need to capture a piece");
    }

    Console.WriteLine($"From: {x}, {y}");
    Console.WriteLine($"To: {x1}, {y1}");
}