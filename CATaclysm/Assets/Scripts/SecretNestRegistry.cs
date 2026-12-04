
using System.Collections.Generic;
using UnityEngine;

public static class SecretNestRegistry
{
    // Scene names must match Unity's actual scene names.
    public static readonly string[] nestScenes =
{
    "Bat_Cave_1",
    "Bat_Cave_2",
    "Bat_Cave_3"
};

    // Cave ID -> assigned nest scene.
    private static readonly Dictionary<string, string>
        assignments = new Dictionary<string, string>();

    // Caves that failed their discovery roll.
    private static readonly HashSet<string>
        failedCaves = new HashSet<string>();

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRegistry()
    {
        assignments.Clear();
        failedCaves.Clear();
    }

    public static bool CanInteract(string caveID)
    {
        if (string.IsNullOrWhiteSpace(caveID))
            return false;

        // A successful entrance is always reusable.
        if (assignments.ContainsKey(caveID))
            return true;

        if (failedCaves.Contains(caveID))
            return false;

        return assignments.Count < nestScenes.Length;
    }

    public static bool TryEnter(
        string caveID,
        float discoveryChance,
        out string destination)
    {
        destination = null;

        if (!CanInteract(caveID))
            return false;

        // Previously discovered:
        // Always return to the same room.
        if (assignments.TryGetValue(
            caveID, out destination))
        {
            return true;
        }

        // First investigation: roll for discovery.
        float roll = Random.Range(0f, 100f);

        if (roll >= discoveryChance)
        {
            failedCaves.Add(caveID);

            Debug.Log(
                "No passage found in cave: " + caveID
            );

            return false;
        }

        // Find rooms that have not been assigned.
        List<string> available =
            new List<string>();

        foreach (string scene in nestScenes)
        {
            if (!assignments.ContainsValue(scene))
                available.Add(scene);
        }

        if (available.Count == 0)
            return false;

        // Assign one available room randomly.
        int index = Random.Range(0, available.Count);

        destination = available[index];

        assignments.Add(caveID, destination);

        Debug.Log(
            caveID + " permanently linked to " +
            destination
        );

        return true;
    }
}
