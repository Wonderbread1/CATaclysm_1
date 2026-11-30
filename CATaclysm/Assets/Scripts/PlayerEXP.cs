
using UnityEngine;
using System;

public class PlayerEXP : MonoBehaviour
{
    // Player Level
    [Header("Player Level")]
    public int currentLevel = 1;

    // Experience Tracking
    [Header("Experience")]
    public int currentEXP = 0;
    public int requiredEXP = 50;

    // Level Scaling
    [Header("Level Scaling")]
    public float expMultiplier = 1.2f;

    // NEW: Available Level-Up Upgrades
    [Header("Level Up Upgrades")]
    public int unspentLevelUps = 0;

    // Notify UI When EXP Changes
    public event Action OnEXPChanged;

    // Notify Other Systems When Leveling Up
    public event Action OnLevelUp;

    // NEW: Notify UI When Upgrade Points Change
    public event Action OnUpgradesChanged;

    // Collect Experience
    public void AddEXP(int amount)
    {
        if (amount <= 0)
            return;

        currentEXP += amount;

        Debug.Log("Collected " + amount + " EXP!");

        // Check For Level Ups
        while (currentEXP >= requiredEXP)
        {
            LevelUp();
        }

        OnEXPChanged?.Invoke();
    }

    // Increase Player Level
    private void LevelUp()
    {
        currentEXP -= requiredEXP;
        currentLevel++;

        requiredEXP = Mathf.Max(
            requiredEXP + 1,
            Mathf.CeilToInt(
                requiredEXP * expMultiplier
            )
        );

        // NEW: Earn one upgrade point
        unspentLevelUps++;

        Debug.Log(
            "LEVEL UP! Current Level: " +
            currentLevel +
            " | Available Upgrades: " +
            unspentLevelUps
        );

        OnLevelUp?.Invoke();
        OnUpgradesChanged?.Invoke();
    }

    // NEW: Check Whether An Upgrade Is Available
    public bool HasAvailableUpgrade()
    {
        return unspentLevelUps > 0;
    }

    // NEW: Spend One Upgrade Point
    public bool SpendUpgradePoint()
    {
        if (unspentLevelUps <= 0)
            return false;

        unspentLevelUps--;

        Debug.Log(
            "Upgrade selected! Remaining: " +
            unspentLevelUps
        );

        OnUpgradesChanged?.Invoke();

        // Refresh the arrow after spending an upgrade
        OnEXPChanged?.Invoke();

        return true;
    }

    // Get Experience Progress
    public float GetEXPProgress()
    {
        if (requiredEXP <= 0)
            return 0f;

        return Mathf.Clamp01(
            (float)currentEXP / requiredEXP
        );
    }
}
