using UnityEngine;
using System;

public class PlayerEXP : MonoBehaviour
{
    [Header("Player Level")]
    public int currentLevel = 1;

    [Header("Experience")]
    public int currentEXP = 0;
    public int requiredEXP = 50;

    [Header("Level Scaling")]
    public float expMultiplier = 1.2f;

    [Header("Level Up Upgrades")]
    public int unspentLevelUps = 0;

    public event Action OnEXPChanged;
    public event Action OnLevelUp;
    public event Action OnUpgradesChanged;

    private bool progressInitialized;

    private void Awake()
    {
        // Restore before most scene Start() methods update their HUDs.
        GameProgressManager manager = GameProgressManager.EnsureInstance();
        if (!manager.RestoreEXP(this))
        {
            // Fresh playthrough: capture this prefab's starting values.
            manager.SaveEXP(this);
        }
        progressInitialized = true;
    }

    private void Start()
    {
        // Do not trigger OnLevelUp: restoring a level is not leveling up.
        OnEXPChanged?.Invoke();
        OnUpgradesChanged?.Invoke();
    }

    public void AddEXP(int amount)
    {
        if (amount <= 0)
            return;

        currentEXP += amount;
        Debug.Log("Collected " + amount + " EXP!");

        while (requiredEXP > 0 && currentEXP >= requiredEXP)
            LevelUp();

        SaveProgress();
        OnEXPChanged?.Invoke();
    }

    private void LevelUp()
    {
        currentEXP -= requiredEXP;
        currentLevel++;

        requiredEXP = Mathf.Max(
            requiredEXP + 1,
            Mathf.CeilToInt(requiredEXP * expMultiplier)
        );

        unspentLevelUps++;

        Debug.Log(
            "LEVEL UP! Current Level: " + currentLevel +
            " | Available Upgrades: " + unspentLevelUps
        );

        SaveProgress();
        OnLevelUp?.Invoke();
        OnUpgradesChanged?.Invoke();
    }

    public bool HasAvailableUpgrade()
    {
        return unspentLevelUps > 0;
    }

    public bool SpendUpgradePoint()
    {
        if (unspentLevelUps <= 0)
            return false;

        unspentLevelUps--;
        Debug.Log("Upgrade selected! Remaining: " + unspentLevelUps);

        SaveProgress();
        OnUpgradesChanged?.Invoke();
        OnEXPChanged?.Invoke();
        return true;
    }

    public float GetEXPProgress()
    {
        if (requiredEXP <= 0)
            return 0f;

        return Mathf.Clamp01((float)currentEXP / requiredEXP);
    }

    private void SaveProgress()
    {
        if (progressInitialized)
            GameProgressManager.EnsureInstance().SaveEXP(this);
    }

    private void OnDisable()
    {
        if (progressInitialized && GameProgressManager.Instance != null)
            GameProgressManager.Instance.SaveEXP(this);
    }
}
