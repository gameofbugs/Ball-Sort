using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject HomePage;
    public GameObject gameManager;
    public GameObject Menu;
    public GameObject Setting;
    public GameObject LeaderBoardPanel;

    int currentLevel;


    public TextMeshProUGUI curentLevelText;
    public TextMeshProUGUI LevelText;

    private static bool hasSeenHomePage = false;

  
    private void Start()
    {
        currentLevel = PlayerPrefs.GetInt("CurrentLevel", 0) + 1;
        if (!hasSeenHomePage)
        {
            HomePage.SetActive(true);
            curentLevelText.text = currentLevel.ToString();
            Menu.SetActive(false);
            hasSeenHomePage = true;
        }
        else
        {
            HomePage.SetActive(false);
            gameManager.SetActive(true);
            Menu.SetActive(true);
        }
        LevelText.text = "LEVEL : "+currentLevel.ToString();
    }

    public void PlayButton()
    {
        HomePage.SetActive(false);
        gameManager.SetActive(true);
        Menu.SetActive(true);
    }

    public void Next()
    {
        Menu.SetActive(false);
        GameManager.Instance.LoadNextLevel();
    }

    public void Cleared()
    {
        //GameManager.Instance.ResetLevel();
        GameManager.Instance.LevelIndex = 0;
        PlayerPrefs.SetInt("CurrentLevel", GameManager.Instance.LevelIndex);
        GameManager.Instance.allLevelClearedPanel.SetActive(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CommingSoon()
    {
        Setting.SetActive(true);
    }
    public void CloseButton()
    {
        Setting.SetActive(false);
        LeaderBoardPanel.SetActive(false);
    }

    public void OnHomeButtonClick()
    {
        HomePage.SetActive(true);
        curentLevelText.text = currentLevel.ToString();
        Menu.SetActive(false);
    }
    public void LeaderBoardButton()
    {
        LeaderBoardPanel.SetActive(true);
        LeaderBoard.Instance.GetHighScores(100);
    }
}
