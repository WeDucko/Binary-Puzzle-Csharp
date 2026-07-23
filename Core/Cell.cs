namespace BinaryPuzzleGame.Core
{
    public class Cell
    {
        public const int Empty = -1;
        public const int Zero = 0;
        public const int One = 1;
        //The value that is stored in the cell
        public int Value {get; private set;}
        //This is true if the value should not be change (aka. is part of the initial board presented to the user)
        public bool IsFixed {get; private set;}
        //future values for UI
        

        //Default Constructor
        public Cell()
        {
            Value = Empty;
            IsFixed = false;
        }
        //Allows the setting of Value and IsFixed
        public Cell(int value, bool isFixed = false)
        {
            Value = value;
            IsFixed = isFixed;
            
        }
        //Copy constructor
        public Cell(Cell other)
        {
            Value = other.Value;
            IsFixed = other.IsFixed;
        }
        //Checks if empty
        public bool IsEmpty()
        {
            return Value == Empty;
        }
        //set value if it isnt fixed, returns true if value is changed successfully
        public bool SetValue(int value)
        {
            if (IsFixed)
            {
                return false;
            }
            Value = value;
            return true;
        }
        //Clears the cell
        public bool Clear()
        {
            return SetValue(Empty);
        }
        //Sets cell to be fixed manually
        public void Fix()
        {
            IsFixed = true;
        }

    }
}