namespace BinaryPuzzleGame.Core
{
    public class Board
    {
        private int[,] grid;
        public int Size {get;}
        //Default constructor
        public Board(int size)
        {
            this.Size = size;
            grid = new int[size, size];
            InitializeToEmpty(grid);
        }
        //Copy Constructor
        public Board(Board board)
        {
            Size = board.Size;
            
            grid = new int[Size, Size];

            for (int r = 0; r < Size; r++)
            {
                for (int c = 0; c < Size; c++)
                {
                    grid[r, c] = board.grid[r, c];
                }
            }
        }
        //Alows for manual addition of a grid for testing
        public Board(int[,] initialGrid)
        {
            Size = initialGrid.GetLength(0);
            grid = new int[Size,Size];
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j< Size; j++)
                {
                    grid[i,j] = initialGrid[i,j];
                }
            }
        }
        // Gets a value at a certain postion
        public int GetCell(int row, int col)
        {
            return grid[row,col];
        }
        //Set a value at a cell
        public void SetCell(int row, int col, int value)
        {
            grid[row,col] = value;
        }
        //checks if cell is empty
        public bool IsEmpty(int row, int col)
        {
            return grid[row,col] == -1;
        }
        //returns cell to -1 for backtracking
        public void ClearCell(int row, int col)
        {
            grid[row,col] = -1;
        }
        //returns entire row
        public int[] GetRow(int row)
        {
            int[] result = new int[Size];
            for(int i = 0; i < Size; i++)
            {
                result[i] = grid[row,i];
            }
            return result;
        }
        //returns entire column
        public int[] GetCol(int col)
        {
            int[] result = new int[Size];
            for(int i = 0; i < Size; i++)
            {
                result[i] = grid[i,col];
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
                    if (grid[i,j] == -1)
                        return false;
                }

            }
            return true;
        }
        public bool RowsAreEqual(int row1,int row2)
        {
            for (int col = 0; col < Size; col++)
            {
                if(GetCell(row1,col) != GetCell(row2,col))
                    return false;
            }
            return true;

        }
        public bool ColsAreEqual(int col1,int col2)
        {
            for (int row = 0; row < Size; row++)
            {
                if(GetCell(row,col1) != GetCell(row,col2))
                    return false;
            }
            return true;

        }
        
        //Initializes the board to be filled with -1 meaning empty
        private void InitializeToEmpty(int[,] grid)
        {
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    grid[i,j] = -1;
                }
            
            }
        }
    }
}