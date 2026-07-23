namespace BinaryPuzzleGame.Core
{
    public class Board
    {
        private Cell[,] grid;
        public int Size {get;}
        //Default constructor
        public Board(int size)
        {
            this.Size = size;
            grid = new Cell[size, size];
            InitializeToEmpty();
        }
        //Copy Constructor
        public Board(Board board)
        {
            Size = board.Size;
            
            grid = new Cell[Size, Size];

            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    grid[r, c] = new Cell(board.grid[r, c]);
                }
            }
        }
        //Alows for manual addition of a grid for testing
        public Board(int[,] initialGrid)
        {
            Size = initialGrid.GetLength(0);
            grid = new Cell[Size, Size];
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j< Size; j++)
                {
                    grid[i,j] = new Cell(initialGrid[i,j]);
                }
            }
        }
        // Gets a value at a certain postion
        public int GetCellValue(int row, int col)
        {
            return grid[row,col].Value;
        }
        //Set a value at a cell
        public void SetCellValue(int row, int col, int value)
        {
            grid[row,col].SetValue(value);
        }
        //checks if cell is empty
        public bool IsEmpty(int row, int col)
        {
            return grid[row,col].IsEmpty();
        }
        //returns cell to -1 for backtracking
        public void ClearCell(int row, int col)
        {
            grid[row,col].Clear();
        }
        //returns entire row
        public int[] GetRow(int row)
        {
            int[] result = new int[Size];
            for(int i = 0; i < Size; i++)
            {
                result[i] = grid[row,i].Value;
            }
            return result;
        }
        //returns entire column
        public int[] GetCol(int col)
        {
            int[] result = new int[Size];
            for(int i = 0; i < Size; i++)
            {
                result[i] = grid[i,col].Value;
            }
            return result;
        }
        //count occurance of a value in a given row
        public int CountInRow(int row, int value)
        {
            int count = 0;
            int[] aRow = GetRow(row);
            foreach(int i in aRow)
            {
                if (i == value)
                    count++;
            }
            return count;
        }

        //count occurance of a value in a column
        public int CountInCol(int col, int value)
        {
            int count = 0;
            int[] aCol = GetCol(col);
            foreach(int i in aCol)
            {
                if (i == value)
                    count++;
            }
            return count;
        }
        //checks if the grid is full
        public bool IsFull()
        {
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    if (grid[i,j].IsEmpty())
                        return false;
                }

            }
            return true;
        }
        //Initializes the board to be filled with -1 meaning empty
        private void InitializeToEmpty()
        {
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    grid[i,j] = new Cell();
                }
            
            }
        }
    }
}