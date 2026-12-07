using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public string MenuSceneName = "MainMenu";
    public GameObject PausePanel;
    public Slider VolumeSlider;

    private bool m_Paused;

    void Start()
    {
        float volume = PlayerPrefs.GetFloat("Volume", 1f);
        VolumeSlider.value = volume;
        AudioListener.volume = volume;

        SetPaused(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetPaused(!m_Paused);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    void SetPaused(bool paused)
    {
        m_Paused = paused;
        PausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(MenuSceneName);
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}