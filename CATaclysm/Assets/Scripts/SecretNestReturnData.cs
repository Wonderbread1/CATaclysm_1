
using UnityEngine;

public static class SecretNestReturnData
{
    // The scene the player entered from.
    public static string returnSceneName = "";

    // The player's position before entering.
    public static Vector3 returnPosition;

    // Whether a valid return location exists.
    public static bool hasReturnLocation = false;

    // Called when entering a secret Bat Nest.
    public static void SaveReturnLocation(
        string sceneName,
        Vector3 playerPosition)
    {
        returnSceneName = sceneName;
        returnPosition = playerPosition;
        hasReturnLocation = true;

        Debug.Log(
            "Bat Nest return location saved: " +
            sceneName + " at " + playerPosition
        );
    }

    // Called after the player returns.
    public static void ClearReturnLocation()
    {
        returnSceneName = "";
        returnPosition = Vector3.zero;
        hasReturnLocation = false;
    }

    // Reset data when starting a new Play session.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetData()
    {
        ClearReturnLocation();
    }
}
