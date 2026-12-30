namespace Checkers.Core;

public abstract class Piece
{
    public Player Owner { get; }
    protected Piece(Player owner)
    {
        Owner = owner;
    }
}