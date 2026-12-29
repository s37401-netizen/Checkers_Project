namespace Checkers.Core;

public static class Board
{
    public static void BoardRender()
    {
        char[] letters = new char[]{'A','B','C','D','E','F','G','H'};
        char[] numbers = new char[] {'1','2','3','4','5','6','7','8'};
        
        for (int y = 0; y < 9; y++)
        {
            for (int x = 0; x < 9; x++)
            {
                if (y == 0 && x > 0)
                {
                    Console.Write(letters[x - 1] + " ");
                }else if (y > 0 && x == 0)
                {
                    Console.Write(numbers[y - 1] + " ");
                }
                else
                {
                    Console.Write("* ");
                }
                
            }
            Console.WriteLine("");
        }
    }
}