using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Highscores : MonoBehaviour
{
    private string filePath;
    public List<int> topScore = new List<int>();

    private void Awake()
    {
        filePath = Path.Combine(Application.persistentDataPath, "highscores.txt");
        LoadScore();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void AddScore(int score)
    {
        topScore.Add(score);

        //sort scores high to low
        topScore.Sort((a, b) => b.CompareTo(a));

        //keep the top 10
        if (topScore.Count > 10)
        {
            topScore = topScore.GetRange(0, 10);
        }

        SaveScore();
    }

    private void SaveScore()
    {
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (int score in topScore)
            {
                writer.WriteLine(score);
            }
        }
    }
    private void LoadScore()
    {
        topScore.Clear();

        if (!File.Exists(filePath))
        {
            return;
        }
        //file exists, read scores
        string[] lines = File.ReadAllLines(filePath);

        foreach (string line in lines)
        {
            if (int.TryParse(line, out int score))
            {
                topScore.Add(score);
            }
        }

        topScore.Sort((a, b) => b.CompareTo(a));

        if (topScore.Count > 10)
        {
            topScore = topScore.GetRange(0, 10);
        }
    }

}
