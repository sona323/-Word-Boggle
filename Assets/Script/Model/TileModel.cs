// Scripts/Model/TileModel.cs
public class TileModel
{
    public char Letter;
    public int Row;
    public int Col;
    public TileType Type;

    public TileModel(char letter, int row, int col, TileType type = TileType.Normal)
    {
        Letter = letter;
        Row = row;
        Col = col;
        Type = type;
    }
}
