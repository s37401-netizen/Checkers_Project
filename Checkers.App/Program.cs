using Checkers.Core;
using Checkers.App;

Player playerOne = new Player(PieceColor.White);
Player playerTwo = new Player(PieceColor.Black);

Board board = new Board();

board.InitializeBoard(playerOne, playerTwo);

BoardRenderer.Render(board);

string b3 = "C3";
string c4 = "B4";

int y = board.GetRow(b3);
int x = board.GetColumn(b3);

int y1 = board.GetRow(c4);
int x1 = board.GetColumn(c4);
Console.WriteLine($"From: {x}, {y}");
Console.WriteLine($"To: {x1}, {y1}");
board.MovePiece(x,y,x1,y1);
BoardRenderer.Render(board);