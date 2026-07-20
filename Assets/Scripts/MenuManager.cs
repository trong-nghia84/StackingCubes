using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public string sceneName = "SampleScene";
    public Button volumeBut;
    public Sprite soundOn;
    public Sprite soundOff;

    public bool isMuted = false;
    private Image buttonImage;

    // Start is called before the first frame update
    void Start()
    {
        if(volumeBut != null)
        {
            buttonImage = volumeBut.GetComponent<Image>();
        }

        isMuted = PlayerPrefs.GetInt("isMuted", 0) == 1 ? true : false;
        ApplyAudioState();
    }

    private void ApplyAudioState()
    {
        AudioListener.pause = isMuted;

        if (buttonImage != null)
        {
            if (isMuted)
            {
                if (soundOff != null) buttonImage.sprite = soundOff;
            }
            else
            {
                if (soundOn != null) buttonImage.sprite = soundOn;
            }
        }
    }

    public void ToggleVolume()
    {
        isMuted = !isMuted;

        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        PlayerPrefs.Save();

        ApplyAudioState();
    }
    public void StartGame()
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
