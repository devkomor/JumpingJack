using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Scene Configuration")]
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    [Header("UI Panels")]
    [SerializeField] private GameObject _pauseMenuPanel;
    [SerializeField] private GameObject _hudPanel;
    [SerializeField] private GameObject _confirmExitPanel;

    public bool IsGamePaused { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(_confirmExitPanel != null && _confirmExitPanel.activeSelf)
            {
                CloseExitConfirmation();
                return;
            }
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (IsGamePaused) { ResumeGame(); }
        else { PauseGame(); }
    }

    public void PauseGame()
    {
        IsGamePaused = true;
        Time.timeScale = 0f;
        
        if (_pauseMenuPanel != null) { _pauseMenuPanel.SetActive(true); }
        if (_hudPanel != null) { _hudPanel.SetActive(false); }
        if (_confirmExitPanel != null) { _confirmExitPanel.SetActive(false); }
    }

    public void ResumeGame()
    {
        IsGamePaused = false;
        Time.timeScale = 1f;
        if (_confirmExitPanel != null) { _confirmExitPanel.SetActive(false); }
        if (_pauseMenuPanel != null) { _pauseMenuPanel.SetActive(false); }
        if (_hudPanel != null) { _hudPanel.SetActive(true); }
    }

    public void OpenExitConfirmation()
    {
        if (_confirmExitPanel != null) { _confirmExitPanel.SetActive(true); }
    }

    public void CloseExitConfirmation()
    {
        if (_confirmExitPanel != null) { _confirmExitPanel.SetActive(false); }  
    }
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneName);
    }
}
