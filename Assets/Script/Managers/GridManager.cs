using UnityEngine;

public class GridController : MonoBehaviour
{
    [SerializeField] private GridModel model;
    [SerializeField] private GridView view;

    private void Start()
    {
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        for (int row = 0; row < model.rows; row++)
        {
            for (int col = 0; col < model.cols; col++)
            {
                Vector2 position = new Vector2(col * model.spacing, -row * model.spacing);
                char letter = model.GetRandomLetter();

                // ✅ Create TileModel for each tile
                TileModel tileModel = new TileModel(letter, row, col, TileType.Normal);

                // ✅ Create tile via GridView
                view.CreateTile(position, tileModel);
            }
        }

        view.CenterGrid(model.rows, model.cols, model.spacing);
    }
}
