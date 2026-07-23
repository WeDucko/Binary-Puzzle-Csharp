using System.Data;
using System.Drawing;

namespace BinaryPuzzleGame.Core
{
    public class Game
    {
        private BoardRules boardRules = new BoardRules();
        private Random random = new Random();

        public Board? GenerateBoard(int size)
        {
            Board? board = new Board(size);
            int[] counter = new int[2];
            board = Backtracking(board,0,0,counter);
            return board;
        }
        public Board? Backtracking(Board board, int row, int col, int[] counter)
        {
            if(board.IsFull())
                return board;

            int firstTry = random.Next(0, 2);

            // Try first value
            board.SetCellValue(row, col, firstTry);
            int[] currCounter = counter.ToArray();
            currCounter[firstTry]++;

            if(boardRules.isSafe(board, row, col, currCounter))
            {
                Board? result;
                if(col < board.Size - 1)
                    result = Backtracking(board, row, col + 1, currCounter);
                else
                    result = Backtracking(board, row + 1, 0, new int[]{0, 0});
                if(result != null) return result;
            }

            // Try second value
            int secondTry = 1 - firstTry;
            board.SetCellValue(row, col, secondTry);
            currCounter = counter.ToArray();
            currCounter[secondTry]++;

            if(boardRules.isSafe(board, row, col, currCounter))
            {
                Board? result;
                if(col < board.Size - 1)
                    result = Backtracking(board, row, col + 1, currCounter);
                else
                    result = Backtracking(board, row + 1, 0, new int[]{0, 0});
                if(result != null) return result;
            }

            board.ClearCell(row, col);
            return null;
        }
        public void PrintBoard(Board board)
        {
            for(int i = board.Size-1; i >= 0; i--)
            {
                int[] row = board.GetRow(i);
                Console.WriteLine(string.Join(", ", row));

            }
        }
        public void main(){
            Console.Write("Enter board size: ");
            string? input = Console.ReadLine();
            int.TryParse(input,out int size);
            Board? board = GenerateBoard(size);
            if(board != null){
                PrintBoard(board);
            }
        }
    }
}