namespace AdventOfCode2021.Days;

public class Day04 : Day
{
    public override string Part1(List<string> input)
    {
        List<int[,]> boards = GetBoards(input);
        string[] randNumbers = input[0].Split(",");
        foreach (string strNum in randNumbers)
        {
            int lastNum = int.Parse(strNum);
            CheckNumbers(lastNum, boards);
            for (int i = 0; i < boards.Count; i++)
            {
                if (HasBordWon(boards[i]) == true)
                {
                    return GetScore(boards[i], lastNum).ToString();
                }
            }
        }
        return "no board won";
    }

    public override string Part2(List<string> input)
    {
        long lastWinningScore = 0;
        List<int[,]> boards = GetBoards(input);
        string[] randNumbers = input[0].Split(",");
        foreach (string strNum in randNumbers)
        {
            int lastNum = int.Parse(strNum);
            CheckNumbers(lastNum, boards);
            for (int i = 0; i < boards.Count; i++)
            {
                if (HasBordWon(boards[i]) == true)
                {
                    lastWinningScore = GetScore(boards[i], lastNum);
                    boards.RemoveAt(i);
                }
            }
        }
        return lastWinningScore.ToString();
    }

    public static List<int[,]> GetBoards(List<string> input)
    {
        List<int[,]> tempList = [];
        // put board in to boards
        int startIndex = 2;
        int currentIndex = startIndex;
        for (int i = 0; i < 5; i++)
        {
            currentIndex = startIndex + i;
            while (currentIndex < input.Count)
            {
                int[,] board;
                if (i == 0)
                {
                    board = new int[5, 5];
                    tempList.Add(board);
                }
                else
                {
                    board = tempList[(currentIndex - i - startIndex) / 6];
                }
                string line = input[currentIndex];
                for (int j = 0; j < 5; j++)
                {
                    int num = int.Parse(line.Substring(j * 3, 2).Trim());
                    board[i, j] = num;
                }
                currentIndex += 6;
            }
        }
        return tempList;
    }

    public static void PrintBoards(List<int[,]> boards)
    {
        foreach (int[,] board in boards)
        {
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    Console.Write(board[row, col] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }

    public static void CheckNumbers(int lastNum, List<int[,]> boards)
    {
        foreach (int[,] board in boards)
        {
            for (int row = 0; row < board.GetLength(0); row++)
            {
                for (int col = 0; col < board.GetLength(1); col++)
                {
                    if (board[row, col] == lastNum)
                        board[row, col] = -1;
                }
            }
        }
    }

    public static long GetScore(int[,] board, int lastNum)
    {
        long score = 0;
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                if (board[row, col] != -1)
                {
                    score += board[row, col];
                }
            }
        }
        return score * lastNum;
    }

    public static bool HasBordWon(int[,] board)
    {
        bool boardHasWon = true;
        // Check for horizontal win
        for (int row = 0; row < 5; row++)
        {
            boardHasWon = true;
            for (int col = 0; col < 5; col++)
            {
                if (board[row, col] != -1)
                {
                    boardHasWon = false;
                }
            }
            if (boardHasWon == true)
            {
                break;
            }
        }
        if (boardHasWon == true)
        {
            return true;
        }
        // Check for vertical win
        for (int col = 0; col < 5; col++)
        {
            boardHasWon = true;
            for (int row = 0; row < 5; row++)
            {
                if (board[row, col] != -1)
                {
                    boardHasWon = false;
                }
            }
            if (boardHasWon == true)
            {
                break;
            }
        }
        if (boardHasWon == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
