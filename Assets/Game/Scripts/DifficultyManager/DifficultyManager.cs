using System.Runtime.CompilerServices;
using UnityEngine;

public enum DifficultyLevel
{
    Easy,
    Normal,
    Hard
}

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set; }
    public DifficultyLevel CurrentDifficulty { get; private set; } = DifficultyLevel.Normal;

    [Header("Character Settings")]

    public int easyCharacterLifes = 5;
    public int normalCharacterLifes = 3;
    public int hardCharacterLifes = 1;

    [Header("Attack Cooldown")]
    public float easyCooldown = 0.1f;
    public float normalCooldown = 0.3f;
    public float hardCooldown = 0.5f;

    [Header("Enemy Settings")]
    public int easyEnemyCountMain = 1;
    public int normalEnemyCountMain = 2;
    public int hardEnemyCountMain = 2;

    public int easyEnemyCountPlatforms = 2;
    public int normalEnemyCountPlatforms = 3;
    public int hardEnemyCountPlatforms = 4;

    private const string DifficultyKey = "Difficulty";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        string alpha = PlayerPrefs.GetString(DifficultyKey, "Normal");

        switch (alpha)
        {
            case "Easy":
                {
                    CurrentDifficulty = DifficultyLevel.Easy;
                    break;
                }
            case "Normal":
                {
                    CurrentDifficulty = DifficultyLevel.Normal;
                    break;
                }
            case "Hard":
                {
                    CurrentDifficulty = DifficultyLevel.Hard;
                    break;
                }
        }   
    }

    public void SetDifficulty(DifficultyLevel difficulty)
    {
        CurrentDifficulty = difficulty;

        PlayerPrefs.SetString(DifficultyKey, CurrentDifficulty.ToString());
        PlayerPrefs.Save();
    }

    public int GetCharacterLifes()
    {
        switch (CurrentDifficulty)
        {
            case DifficultyLevel.Easy:
                return easyCharacterLifes;

            case DifficultyLevel.Normal:
                return normalCharacterLifes;

            case DifficultyLevel.Hard:
                return hardCharacterLifes;

            default:
                return normalCharacterLifes;
        }
    }

    public float GetAttackCooldown()
    {
        switch (CurrentDifficulty)
        {
            case DifficultyLevel.Easy:
                return easyCooldown;

            case DifficultyLevel.Normal:
                return normalCooldown;

            case DifficultyLevel.Hard:
                return hardCooldown;

            default:
                return normalCooldown;
        }
    }

    public int GetEnemyNumberMain()
    {
        switch (CurrentDifficulty)
        {
            case DifficultyLevel.Easy:
                return easyEnemyCountMain;

            case DifficultyLevel.Normal:
                return normalEnemyCountMain;

            case DifficultyLevel.Hard:
                return hardEnemyCountMain;

            default:
                return normalEnemyCountMain;
        }
    }

    public int GetEnemyNumberPlatforms()
    {
        switch (CurrentDifficulty)
        {
            case DifficultyLevel.Easy:
                return easyEnemyCountPlatforms;

            case DifficultyLevel.Normal:
                return normalEnemyCountPlatforms;

            case DifficultyLevel.Hard:
                return hardEnemyCountPlatforms;

            default:
                return normalEnemyCountPlatforms;
        }
    }
}
