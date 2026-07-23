using System.Drawing;
using System.Reflection.Metadata.Ecma335;

namespace BinaryPuzzleGame.Core
{
    public class BoardRules
    {
        public bool isSafe(Board board, int row, int col, int[] counter)
        {
            int size = board.Size;

            int[] colCounter = new int[]
            {
                board.CountInCol(col, 0),
                board.CountInCol(col, 1)
            };

            if(!checkCounter(size, counter, colCounter)){
                return false;
            }
            if(!NoThreeConseq(board, row, col)){
                return false;
            }
            if (col == size - 1)
            {
                for (int i = 0; i < row; i++)
                {
                    if (RowsAreEqual(
                        board.GetRow(row),
                        board.GetRow(i)))
                    {
                        return false;
                    }
                }
            }
            if (row == size - 1)
            {
                for (int i = 0; i < col; i++)
                {
                    if (ColsAreEqual(
                        board.GetCol(col),
                        board.GetCol(i)))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        //checks to make sure there are not three 1's or zeros in a row/column
        public bool NoThreeConseq(Board board, int row, int col)
        {
            if(row >= 2)
            {
                var values = new[] {board.GetCellValue(row-2,col), board.GetCellValue(row-1,col), board.GetCellValue(row,col) };
                if (values.All(v => v.Equals(values[0])))
                {
                    return false;
                }
            }
            if(col >= 2)
            {
                var values = new[] {board.GetCellValue(row,col-2), board.GetCellValue(row,col-1), board.GetCellValue(row,col) };
                if (values.All(v => v.Equals(values[0])))
                {
                    return false;
                }
            }
            
            return true;
        }
        //checks to make sure counter does not exceed maximum 0's or 1's in row and column
        public bool checkCounter(int size, int[] rowCounter, int[] colCounter){
            if(rowCounter[0] > (size/2) || rowCounter[1] > (size/2))
                return false;
            if(colCounter[0] > (size/2) || colCounter[1] > (size/2))
                return false;
            return true;
        }
        //makes sure rows are equal
        public bool RowsAreEqual(int[] row1, int[] row2)
        {
            int Size = row1.Length;
            for (int col = 0; col < Size; col++)
            {
                if(row1[col] != row2[col])
                    return false;
            }
            return true;

        }
        //makes sure columns are equal
        public bool ColsAreEqual(int[] col1,int[] col2)
        {
            int Size = col1.Length;
            for (int row = 0; row < Size; row++)
            {
                if(col1[row] != col2[row])
                    return false;
            }
            return true;

        }
        
    }
}