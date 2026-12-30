using Checkers.Core;
using Checkers.App;

Player playerOne = new Player(PieceColor.White);
Player playerTwo = new Player(PieceColor.Black);

Board board = new Board();

board.InitializeBoard(playerOne, playerTwo);

BoardRenderer.Render(board);