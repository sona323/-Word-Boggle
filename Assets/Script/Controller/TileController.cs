using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class TileController : MonoBehaviour, IPointerClickHandler
{
    private TileModel model;
    [SerializeField] TileView view;
    private GameController gameController;

    [SerializeField] private TextMeshProUGUI letterText; // 💡 Drag in Unity
    private char letter;

    // Called during tile setup
    public void Setup(TileModel model, GameController controller)
    {
        this.model = model;
        this.gameController = controller;

        this.view = GetComponent<TileView>();
        view.Setup(model, controller);
    }

    // When user clicks the tile
    public void OnPointerClick(PointerEventData eventData)
    {
        if (gameController != null)
        {
            gameController.SelectTile(this);
        }
        else
        {
            Debug.LogError("GameController not assigned to TileController");
        }
    }

    // Return the model
    public TileModel GetModel()
    {
        return model;
    }

    // Return the stored letter
    /* public char GetLetter()
     {
         return letter;
     }

     // Set the letter and update UI
     public void SetLetter(char c)
     {
         letter = c;
         if (letterText != null)
             letterText.text = c.ToString();
         else
             Debug.LogWarning("letterText reference not set on TileController");
     }*/

    public void SetLetter(char c)
    {
        letter = c;
        Debug.Log("Letter set on tile: " + c); // 🔍
        view.SetLetter(c);
    }

    public char GetLetter()
    {
        return letter;

    }
}