using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TopHighScore : MonoBehaviour
{
    public TextMeshProUGUI topHighScoreText;
    List<int> highScores = new List<int>();
    // Start is called before the first frame update
    void Awake()
    {
        for(int i = 0; i < 5; i++)
        {
            highScores.Add(PlayerPrefs.GetInt("HighScore" + (i+1), 0));
        }
        AddHighScore(Grid.score);
    }

    // Update is called once per frame
    void Update()
    {
        topHighScoreText.text = "Top High Score:\n";
        for(int i = 0; i < 5; i++)
        {
            topHighScoreText.text += (i+1) + ". " + highScores[i] + "\n";
        }
    }

    private void AddHighScore(int score)
    {
        highScores.Add(score);
        highScores.Sort();
        highScores.Reverse();

        for(int i = 0; i < Mathf.Min(5, highScores.Count); i++)
        {
            PlayerPrefs.SetInt("HighScore" + (i+1), highScores[i]);
        }
    }

    
}
