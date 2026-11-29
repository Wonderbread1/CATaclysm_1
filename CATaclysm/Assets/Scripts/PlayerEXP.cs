
using UnityEngine;
using System;

public class PlayerEXP : MonoBehaviour
{
    //NEW: Player Level
    [Header("Player Level")]
    public int currentLevel = 1;

    //NEW: Experience Tracking
    [Header("Experience")]
    public int currentEXP = 0;
    public int requiredEXP = 50;

    //NEW: Level Scaling
    [Header("Level Scaling")]
    public float expMultiplier = 1.2f;

    //NEW: Notify UI When EXP Changes
    public event Action OnEXPChanged;

    //NEW: Notify Other Systems When Leveling Up
    public event Action OnLevelUp;

    //NEW: Collect Experience
    public void AddEXP(int amount)
    {
        if (amount <= 0)
            return;

        currentEXP += amount;

        Debug.Log("Collected " + amount + " EXP!");

        //NEW: Check For Level Ups
        while (currentEXP >= requiredEXP)
        {
            LevelUp();
        }

        OnEXPChanged?.Invoke();
    }

    //NEW: Increase Player Level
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

        Debug.Log(
            "LEVEL UP! Current Level: " +
            currentLevel
        );

        //NEW: Health/Stamina upgrade menu
        //will connect to this event later.
        OnLevelUp?.Invoke();
    }

    //NEW: Get Experience Bar Progress
    public float GetEXPProgress()
    {
        if (requiredEXP <= 0)
            return 0f;

        return Mathf.Clamp01(
            (float)currentEXP / requiredEXP
        );
    }
}
