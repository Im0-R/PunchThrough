using UnityEngine;
using UnityEngine.SceneManagement;

public class SetGameDifficulty : MonoBehaviour
{
    //Change player prefs to set game difficulty

    public void SetSimpleDifficulty()
    {
        PlayerPrefs.SetInt("GameDifficulty", 0);
        SceneManager.LoadScene("GameScene");
    }
    public void SetDoubleDifficulty()
    {
        PlayerPrefs.SetInt("GameDifficulty", 1);
        SceneManager.LoadScene("GameScene");
    }
}
