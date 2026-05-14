using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TMP_Text highScoreUI;
    string newGameScene = "Island";
    [SerializeField] GameObject mainMenuPanel;
    [SerializeField] GameObject instructionsPanel;
    void Start()
    {
        mainMenuPanel = GameObject.Find("mainMenuPanel");
        instructionsPanel = GameObject.Find("instructionsPanel");
        int highScore = SaveLoadManager.Instance.LoadHighScore();
        highScoreUI.text = $"High Score: {highScore}";
        mainMenuPanel.SetActive(true);
        instructionsPanel.SetActive(false);

    }

    public void ShowInstructions()
    {
        mainMenuPanel.SetActive(false);
        instructionsPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        instructionsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void StartNewGame()
    {
        FindObjectOfType<SceneFader>().FadeToScene(newGameScene);
    }

    public void Exit()
    {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
