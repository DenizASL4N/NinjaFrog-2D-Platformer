using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("PANELLER")]
    public GameObject mainPanel;
    public GameObject levelPanel;
    public GameObject shopPanel;
    public GameObject storyPanel; 

    [Header("LEVEL BUTONLARI")]
    public Button[] levelButtons;

    [Header("MARKET AYARLARI")]
    public Text scoreText;
    public Text powerText;
    public int upgradeCost = 50;

    void Start()
    {
        int levelReached = PlayerPrefs.GetInt("levelReached", 1);
        int currentScore = PlayerPrefs.GetInt("TotalScore", 0);
        int currentPower = PlayerPrefs.GetInt("DamageLevel", 1);

        
        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i + 1 > levelReached)
                levelButtons[i].interactable = false;
            else
                levelButtons[i].interactable = true;
        }

        UpdateShopUI(currentScore, currentPower);
    }

    

    public void OpenLevelSelect()
    {
        mainPanel.SetActive(false);
        levelPanel.SetActive(true);
    }

    public void OpenShop()
    {
        mainPanel.SetActive(false);
        shopPanel.SetActive(true);
        UpdateShopUI(PlayerPrefs.GetInt("TotalScore", 0), PlayerPrefs.GetInt("DamageLevel", 1));
    }

    
    public void OpenStory()
    {
        mainPanel.SetActive(false); 
        if (storyPanel != null) storyPanel.SetActive(true); 
    }

    
    public void BackToMain()
    {
        levelPanel.SetActive(false);
        shopPanel.SetActive(false);
        if (storyPanel != null) storyPanel.SetActive(false); 
        mainPanel.SetActive(true); 
    }

    public void LoadLevel(int levelIndex) { SceneManager.LoadScene("Level" + levelIndex); }

    public void QuitGame()
    {
        Debug.Log("OYUN KAPATILIYOR... (Editörde kapanmaz, .exe olunca kapanır)");
        Application.Quit();
    }

    

    public void BuyUpgrade()
    {
        int currentScore = PlayerPrefs.GetInt("TotalScore", 0);
        int currentPower = PlayerPrefs.GetInt("DamageLevel", 1);

        if (currentScore >= upgradeCost)
        {
            currentScore -= upgradeCost;
            currentPower++;
            PlayerPrefs.SetInt("TotalScore", currentScore);
            PlayerPrefs.SetInt("DamageLevel", currentPower);
            UpdateShopUI(currentScore, currentPower);
        }
    }

    void UpdateShopUI(int score, int power)
    {
        if (scoreText != null) scoreText.text = "Point: " + score;
        if (powerText != null) powerText.text = "Power Level: " + power;
    }
}