using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MenuManager : MonoBehaviour
{
    [Header("Scene Configuration")]
    [SerializeField] private string _gameplaySceneName = "Gameplay";

    [Header("Main Screens")]
    [SerializeField] private GameObject _mainPanel;
    [SerializeField] private GameObject _scoresStatsPanel;
    [SerializeField] private GameObject _creditsPanel;

    [Header("Scores & Stats Tabs")]
    [SerializeField] private GameObject _scoresSubPanel;
    [SerializeField] private GameObject _statsSubPanel;
    [SerializeField] private GameObject _scoresUnderline;
    [SerializeField] private GameObject _statsUnderline;

    [Header("Audio Toggle")]
    [SerializeField] private Image _volumeButtonImage;
    [SerializeField] private Sprite _soundOnSprite;
    [SerializeField] private Sprite _soundOffSprite;

    private bool _isMuted = false;

    void Start()
    {
        Time.timeScale = 1f;
        _isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;
        ApplyVolumeState();
        ShowMainMenu();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if ((_scoresStatsPanel != null && _scoresStatsPanel.activeSelf) ||
                (_creditsPanel != null && _creditsPanel.activeSelf))
            {
                ShowMainMenu();
            }
        }
    }
    public void PlayGame()
    {
        SceneManager.LoadScene(_gameplaySceneName);
    }

    public void ShowMainMenu()
    {
        _mainPanel.SetActive(true);
        _scoresStatsPanel.SetActive(false);
        _creditsPanel.SetActive(false);
    }

    public void ShowScoresAndStats()
    {
        _mainPanel.SetActive(false);
        _scoresStatsPanel.SetActive(true);
        _creditsPanel.SetActive(false);
        OpenScoresTab();
    }

    public void ShowCredits()
    {
        _mainPanel.SetActive(false);
        _scoresStatsPanel.SetActive(false);
        _creditsPanel.SetActive(true);
    }

    public void OpenScoresTab()
    {
        _scoresSubPanel.SetActive(true);
        _statsSubPanel.SetActive(false);

        if (_scoresUnderline != null) _scoresUnderline.SetActive(true);
        if (_statsUnderline != null) _statsUnderline.SetActive(false);
    }

    public void OpenStatsTab()
    {
        _scoresSubPanel.SetActive(false);
        _statsSubPanel.SetActive(true);

        if (_scoresUnderline != null) _scoresUnderline.SetActive(false);
        if (_statsUnderline != null) _statsUnderline.SetActive(true);
    }

    public void ToggleVolume()
    {
        _isMuted = !_isMuted;
        PlayerPrefs.SetInt("IsMuted", _isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyVolumeState();
    }

    private void ApplyVolumeState()
    {
        AudioListener.volume = _isMuted ? 0f : 1f;

        if (_volumeButtonImage != null)
        {
            _volumeButtonImage.sprite = _isMuted ? _soundOffSprite : _soundOnSprite;
        }
    }
}
