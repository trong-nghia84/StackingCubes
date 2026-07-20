using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject[] blocks;

    public GameObject currentBlock;
    public GameObject nextBlock;
    public Vector3 spawnpos = new Vector3(0, 10, 0);
    public float movementFrequency = 0.9f;
    public float currentMovementFrequency;
    public float passedTime = 0f;

    public int currentBlockIndex, nextBlockIndex;
    public bool isRotating = true;

    public GameObject gameOverPanel;
    public bool isGameOver = false;
    public TextMeshProUGUI scoreTextFinal;

    public GameObject pausePanel;
    public static bool isPaused = false;
    // Start is called before the first frame update
    void Start()
    {
        currentMovementFrequency = movementFrequency;
        Time.timeScale = 1f;
        isPaused = false;
        isGameOver = false;
        if(gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        SpawnBlock();
        
    }

    private void Update()
    {
        passedTime += Time.deltaTime;
        if (passedTime >= movementFrequency)
        {
            passedTime -= movementFrequency;
            BlockMovement(Vector3.down);
        }
        UserInput();
    }
    private void SpawnBlock()
    {
        if(isGameOver)
        {
            return;
        }

        int[] index =
        {
            Random.Range(0, blocks.Length),
            Random.Range(0, blocks.Length),
            Random.Range(0, blocks.Length)
        };

        if(nextBlock == null)
        {
            currentBlock = Instantiate(blocks[index[0]], spawnpos, Quaternion.identity);
            currentBlockIndex = index[0];
            nextBlock = Instantiate(blocks[index[1]], new Vector3(15, 13, 0), Quaternion.identity);
            nextBlockIndex = index[1];
        }
        else
        {
            currentBlock = nextBlock;
            currentBlock.transform.position = spawnpos;
            currentBlockIndex = nextBlockIndex;
            nextBlock = Instantiate(blocks[index[2]], new Vector3(15, 13, 0), Quaternion.identity);
            nextBlockIndex = index[2];

            if(currentBlockIndex == 3)
            {
                isRotating = false;
            } else
            {
                isRotating = true;
            }
        }
        if(!IsValidPosition())
        {
            GameOver();
        }
    }  
    
    private void BlockMovement(Vector3 direction)
    {
        currentBlock.transform.position += direction;
        if(!IsValidPosition())
        {
            currentBlock.transform.position -= direction;
            if(direction == Vector3.down)
            {
                GetComponent<Grid>().UpdateGrid(currentBlock.transform);
                SpawnBlock();
                CheckForLines();
            }
        }
        
    }   
    
    private void UserInput()
    {
        if(isPaused || isGameOver) return;
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.moveSound);
            BlockMovement(Vector3.left);
        }
        if(Input.GetKeyDown(KeyCode.RightArrow))
        {
            AudioManager.instance.PlaySFX(AudioManager.instance.moveSound);
            BlockMovement(Vector3.right);
        }
        
        if(Input.GetKeyDown(KeyCode.UpArrow))
        {
            RotateBlock();
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            movementFrequency = 0.2f;
        }
        else
        {
            movementFrequency = currentMovementFrequency;
        }
    }

    private void RotateBlock()
    {
        if(isRotating)
        {
            currentBlock.transform.Rotate(0, 0, 90);
            if (!IsValidPosition())
            {
                currentBlock.transform.position += new Vector3(1, 0, 0);
                if (!IsValidPosition())
                {
                    currentBlock.transform.position += new Vector3(-2, 0, 0);
                    if (!IsValidPosition())
                    {
                        currentBlock.transform.position += new Vector3(1, 0, 0);
                        currentBlock.transform.Rotate(0, 0, -90);
                    }
                }
            }
        }
    }

    bool IsValidPosition()
    {
        return GetComponent<Grid>().IsValidPosition(currentBlock.transform);
    }

    void CheckForLines()
    {
        GetComponent<Grid>().CheckForLine();
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        AudioManager.instance?.PlaySFX(AudioManager.instance.gameOverSound);
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if(scoreTextFinal != null)
        {
            scoreTextFinal.text = "Score: " + Grid.score.ToString();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PauseGame()
    {         
        isPaused = true;
        Time.timeScale = 0f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
    }

    public void GotoMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        SceneManager.LoadScene("StartScene");
    }
}
