using System.Collections.Generic;
using UnityEngine;

public class WordChecker : MonoBehaviour
{
    private HashSet<string> wordSet = new HashSet<string>();

    void Awake()
    {
        LoadWords();
    }
    
    private void LoadWords()
    {
        TextAsset wordFile = Resources.Load<TextAsset>("wordlist"); // Move wordlist.txt to Resources
        string[] words = wordFile.text.Split('\n');
        foreach (string word in words)
        {
            wordSet.Add(word.Trim().ToUpper());
        }
    }

    public bool IsValidWord(string word)
    {
        return wordSet.Contains(word.ToUpper());
    }
}
