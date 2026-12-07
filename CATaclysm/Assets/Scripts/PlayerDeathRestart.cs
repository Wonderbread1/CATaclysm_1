
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerDeathRestart : MonoBehaviour
{
    [Header("Restart Settings")]
    public float restartDelay = 2f;

    [Header("Level 4 Return Respawn")]
    public string returnSceneName = "level 4";
    public string returnArrivalPointId = "Level4_Top";

    private Health playerHealth;
    private bool isRestarting = false;

    private void Start()
    {
        playerHealth = GetComponent<Health>();
    }

    private void Update()
    {
        if (isRestarting || playerHealth == null)
            return;

        if (playerHealth.curr_Health <= 0)
        {
            RestartLevel();
        }
    }

    public void RestartLevel()
    {
        if (isRestarting)
            return;

        isRestarting = true;
        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSecondsRealtime(restartDelay);

        Time.timeScale = 1f;

        Scene currentScene = SceneManager.GetActiveScene();

        GameProgressManager manager =
            GameProgressManager.EnsureInstance();

        bool hasObjectiveKey = false;

        manager.TryGetObjectiveKeyState(
            out hasObjectiveKey
        );

        // Returning through Level 4 with the main key:
        // Respawn at the upper entrance instead.
        if (currentScene.name == returnSceneName &&
            hasObjectiveKey)
        {
            ReturnDoor.pendingArrivalPointId =
                returnArrivalPointId;

            Debug.Log(
                "Restarting Level 4 at return entrance."
            );
        }
        else
        {
            // Normal restart in every other situation.
            ReturnDoor.pendingArrivalPointId = "";
        }

        SceneManager.LoadScene(currentScene.buildIndex);
    }
}
