using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public string GameSceneName = "Main";
    public GameObject MainPanel;
    public GameObject SettingsPanel;
    public Slider VolumeSlider;

    void Start()
    {
        Time.timeScale = 1f;

        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        VolumeSlider.value = volume;
        AudioListener.volume = volume;

        ShowMain();
    }

    public void Play()
    {
        SceneManager.LoadScene(GameSceneName);
    }

    public void ShowSettings()
    {
        MainPanel.SetActive(false);
        SettingsPanel.SetActive(true);
    }

    public void ShowMain()
    {
        MainPanel.SetActive(true);
        SettingsPanel.SetActive(false);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void Quit()
    {
        Application.Quit();
    }
}