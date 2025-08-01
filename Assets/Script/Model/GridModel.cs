using UnityEngine;

[System.Serializable]
public class GridModel
{
    public int rows = 4;
    public int cols = 4;
    public float spacing = 50;

    public char GetRandomLetter()
    {
        // You can customize this logic
        string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        int index = Random.Range(0, letters.Length);
        return letters[index];
    }
}
