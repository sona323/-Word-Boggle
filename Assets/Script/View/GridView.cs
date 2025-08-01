using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class GridView : MonoBehaviour
{
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private Transform gridParent;
    public GameController gameController; // Inspector se assign karo

    public void CenterGrid(int rows, int cols, float spacing)
    {
        float width = (cols - 1) * spacing;
        float height = (rows - 1) * spacing;
      //  gridParent.localPosition = new Vector3(-width / 2f, height / 2f, 0);
    }
    public TileController CreateTile(Vector2 position, TileModel model)
    {
        GameObject tileGO = Instantiate(tilePrefab, gridParent);
        tileGO.transform.localPosition = position;

        TileController controller = tileGO.GetComponent<TileController>();
       // TileController tile = tileObj.GetComponent<TileController>();
        // 🔧 Assign model and GameController properly to TileController
        controller.Setup(model, gameController);
        controller.SetLetter(model.Letter);
        return controller;
    }
}
