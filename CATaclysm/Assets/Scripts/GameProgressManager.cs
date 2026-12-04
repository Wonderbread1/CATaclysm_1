
using System.Collections.Generic;
using UnityEngine;

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    [System.Serializable]
    public class WaveProgress
    {
        public int completedWaves;
        public bool encounterFinished;
        public bool keyDropped;
        public bool keyCollected;
        public Vector3 keyDropPosition;
    }

    [System.Serializable]
    public class EXPProgress
    {
        public int currentLevel;
        public int currentEXP;
        public int requiredEXP;
        public float expMultiplier;
        public int unspentLevelUps;
    }

    private readonly Dictionary<string, WaveProgress> waveProgress =
        new Dictionary<string, WaveProgress>();

    private bool hasSavedObjectiveKey;
    private bool savedHasObjectiveKey;

    private bool hasSavedLevel1Key;
    private bool savedHasLevel1Key;

    private bool hasSavedEXP;
    private EXPProgress savedEXP = new EXPProgress();

    // NEW: Permanent upgrades for this playthrough.
    public int healthUpgradeCount = 0;
    public int staminaUpgradeCount = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    public static GameProgressManager EnsureInstance()
    {
        if (Instance != null)
            return Instance;

        GameObject managerObject = new GameObject("GameProgressManager");
        return managerObject.AddComponent<GameProgressManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddHealthUpgrade()
    {
        healthUpgradeCount++;
    }

    public void AddStaminaUpgrade()
    {
        staminaUpgradeCount++;
    }

    public void SaveObjectiveKeyState(bool hasKey)
    {
        savedHasObjectiveKey = hasKey;
        hasSavedObjectiveKey = true;
    }

    public bool TryGetObjectiveKeyState(out bool hasKey)
    {
        hasKey = savedHasObjectiveKey;
        return hasSavedObjectiveKey;
    }

    public void SaveLevel1KeyState(bool hasKey)
    {
        savedHasLevel1Key = hasKey;
        hasSavedLevel1Key = true;
    }

    public bool TryGetLevel1KeyState(out bool hasKey)
    {
        hasKey = savedHasLevel1Key;
        return hasSavedLevel1Key;
    }

    public void SaveEXP(PlayerEXP player)
    {
        if (player == null)
            return;

        savedEXP.currentLevel = player.currentLevel;
        savedEXP.currentEXP = player.currentEXP;
        savedEXP.requiredEXP = player.requiredEXP;
        savedEXP.expMultiplier = player.expMultiplier;
        savedEXP.unspentLevelUps = player.unspentLevelUps;
        hasSavedEXP = true;
    }

    public bool RestoreEXP(PlayerEXP player)
    {
        if (player == null || !hasSavedEXP)
            return false;

        player.currentLevel = savedEXP.currentLevel;
        player.currentEXP = savedEXP.currentEXP;
        player.requiredEXP = savedEXP.requiredEXP;
        player.expMultiplier = savedEXP.expMultiplier;
        player.unspentLevelUps = savedEXP.unspentLevelUps;
        return true;
    }

    public WaveProgress GetWaveProgress(string encounterId)
    {
        if (string.IsNullOrWhiteSpace(encounterId))
        {
            Debug.LogWarning("GameProgressManager: Encounter ID is blank!");
            encounterId = "UNNAMED_ENCOUNTER";
        }

        if (!waveProgress.TryGetValue(encounterId, out WaveProgress progress))
        {
            progress = new WaveProgress();
            waveProgress.Add(encounterId, progress);
        }

        return progress;
    }

    public void MarkKeyCollected(string encounterId)
    {
        WaveProgress progress = GetWaveProgress(encounterId);
        progress.keyCollected = true;
        progress.keyDropped = true;
    }
}
