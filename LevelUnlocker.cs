using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelUnlocker : MonoBehaviour
{
    public static LevelUnlocker Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    public void UnlockNextLevel()
    {
        int current = SceneManager.GetActiveScene().buildIndex;
        int unlocked = PlayerPrefs.GetInt("UnlockedLevel", 1);

        if (current >= unlocked)
        {
            PlayerPrefs.SetInt("UnlockedLevel", current + 1);
        }
    }

    public bool IsLevelUnlocked(int levelIndex)
    {
        return levelIndex <= PlayerPrefs.GetInt("UnlockedLevel", 1);
    }
}