using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public int width = 11;
    public int height = 20;

    private Transform[,] grid;

    public static int score;
    public TextMeshProUGUI scoreText, linesClearScoreText, levelText;

    public int lineClearScore, level;
    private void Start()
    {
        grid = new Transform[width, height];
        score = 0;
        level = 1;
        lineClearScore = 0;
    }

    private void Update()
    {
        scoreText.text = "Score: " + score.ToString();
        linesClearScoreText.text = "Lines: " + lineClearScore.ToString();
        levelText.text = "Level: " + level.ToString();
    }
    public void UpdateGrid(Transform block)
    {
        for(int y = 0; y < height; y++)
        {
            for(int x = 0; x < width; x++)
            {
                if(grid[x, y] != null)
                {
                    if(grid[x, y].parent == block)
                    {
                        grid[x, y] = null;
                    }
                }
            }
        }

        foreach(Transform child in block)
        {
            Vector2 pos = Round(child.position);
            if(pos.y < height)
            {
                grid[(int)pos.x, (int)pos.y] = child;
            }
        }
        
        if(IsTopRowOccupied())
        {
            FindObjectOfType<GameManager>().GameOver();
        }
    }

    public bool IsValidPosition(Transform block)
    {
        foreach (Transform child in block)
        {
            Vector2 pos = Round(child.position);
            if(!IsInsideGrid(pos))
            {
                return false;
            }
            if(GetTransformAtGridPosition(pos) != null && GetTransformAtGridPosition(pos) != block)
            {
                 return false;
            }
        }
        return true;
    }

    public Transform GetTransformAtGridPosition(Vector2 pos)
    {
        if(pos.y >= height - 1)
        {
            return null;
        }
        return grid[(int)pos.x, (int)pos.y];
    }
    private bool IsInsideGrid(Vector2 pos)
    {
        return pos.x >= 0 && pos.x < width && pos.y >= 0; 
    }

    private Vector2 Round(Vector3 position)
    {
        return new Vector2(Mathf.Round(position.x), Mathf.Round(position.y));
    }

    public void CheckForLine()
    {
        int lineCount = 0;
        for (int y = 0; y < height; y++)
        {
            if(IsLineFull(y))
            {
                DeleteLine(y);
                MoveLinesDown(y);
                y--;
                lineCount++;
            }
        }
        if(lineCount > 0)
        {
            AudioManager.instance?.PlaySFX(AudioManager.instance.clearLineSound);
            switch (lineCount)
            {
                case 1:
                    score += 100;
                    break;
                case 2:
                    score += 300;
                    break;
                case 3:
                    score += 500;
                    break;
                case 4:
                    score += 800;
                    break;
            }
        }

        lineClearScore += lineCount;
        if(lineClearScore >= level * 5)
        {
            level++;
            FindObjectOfType<GameManager>().currentMovementFrequency = Math.Max(0.1f, FindObjectOfType<GameManager>().currentMovementFrequency - 0.2f);
            Debug.Log(FindObjectOfType<GameManager>().currentMovementFrequency);
        }
    }

    private void MoveLinesDown(int startRow )
    {
        for(int y = startRow; y < height; y++)
        {
            for(int x = 0; x < width; x++)
            {
                if(grid[x, y] != null)
                {
                    grid[x, y - 1] = grid[x, y];
                    grid[x, y] = null;
                    grid[x, y - 1].position += Vector3.down;
                }
            }
        }
    }

    private void DeleteLine(int y)
    {
        for(int x = 0; x < width; x++)
        {
            Destroy(grid[x, y].gameObject);
            grid[x, y] = null;
        }
    }

    private bool IsLineFull(int y)
    {
        for(int x = 0; x < width; x++)
        {
            if(grid[x, y] == null)
            {
                return false;
            }
        }
        return true;
    }

    private bool IsTopRowOccupied()
    {
        for(int x = 0; x < width; x++)
        {
            if(grid[x, height - 1] != null)
            {
                return true;
            }
        }
        return false;
    }
}
