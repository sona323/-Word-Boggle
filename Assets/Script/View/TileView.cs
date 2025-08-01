// Scripts/View/TileView.cs
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TileView : MonoBehaviour
{
    public TextMeshProUGUI letterText;
    public Image tileBackground;
    public Image bonusIcon;
    public Image blockedOverlay;

    private TileModel model;

    public void Setup(TileModel model, GameController controller)
    {
        this.model = model;
        letterText.text = model.Letter.ToString();

        bonusIcon.gameObject.SetActive(model.Type == TileType.Bonus);
        blockedOverlay.gameObject.SetActive(model.Type == TileType.Blocked);
    }
    public void SetLetter(char c)
    {
        letterText.text = c.ToString();
    }

    public TileModel GetModel() => model;
}
