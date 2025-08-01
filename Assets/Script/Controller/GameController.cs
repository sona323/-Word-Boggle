using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public TextMeshProUGUI currentText;
    private string currentWord = "";
    private HashSet<string> dictionary = new HashSet<string>();

    public Color validColor = Color.green;
    public Color invalidColor = Color.red;
    public Color defaultColor = Color.black;

    private void Start()
    {
        LoadDictionary();
        ResetWord();
    }

    public void SelectTile(TileController tile)
    {
        Debug.Log("Tile clicked: " + tile.GetLetter());
        char letter = tile.GetLetter();
        currentWord += letter;
        currentText.text = currentWord;

        if (dictionary.Contains(currentWord.ToLower()))
        {
            currentText.color = validColor;
        }
        else
        {
            currentText.color = invalidColor;
        }
    }

    public void ResetWord()
    {
        currentWord = "";
        currentText.text = "";
        currentText.color = defaultColor;
    }

    /* void LoadDictionary()
     {

         TextAsset wordListFile = Resources.Load<TextAsset>("wordlist");

         if (wordListFile != null)
         {
             string[] words = wordListFile.text.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);
             // do something with words...
         }
         else
         {
             Debug.LogError("wordlist.txt not found!");
         }
     }*/
    void LoadDictionary()
    {
        TextAsset wordListFile = Resources.Load<TextAsset>("wordlist");

        if (wordListFile != null)
        {
            string[] words = wordListFile.text.Split(new[] { '\n', '\r' }, System.StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                dictionary.Add(word.Trim().ToLower()); // 🔁 Add words to the dictionary
            }

            Debug.Log("Words loaded: " + dictionary.Count); // ✅ Optional log
        }
        else
        {
            Debug.LogError("wordlist.txt not found!");
        }
    }

}
