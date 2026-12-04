
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelTransition : MonoBehaviour
{
    public Image fadeScreen;
    public string nextSceneName;

    public float doorDelay = 3f;
    public float fadeDuration = 1f;

    private bool transitioning = false;

    private IEnumerator Start()
    {
        if (fadeScreen == null)
            yield break;

        Color color = fadeScreen.color;
        color.a = 1f;
        fadeScreen.color = color;

        yield return Fade(0f);
    }

    // Existing normal door behavior.
    public void BeginTransition()
    {
        BeginTransition(nextSceneName);
    }

    // NEW: Allows a specific destination scene.
    public void BeginTransition(string destinationScene)
    {
        if (transitioning)
            return;

        if (string.IsNullOrEmpty(destinationScene))
        {
            Debug.LogWarning(
                "LevelTransition: No destination scene!"
            );
            return;
        }

        StartCoroutine(Transition(destinationScene));
    }

    private IEnumerator Transition(string destinationScene)
    {
        transitioning = true;

        yield return new WaitForSeconds(doorDelay);

        if (fadeScreen != null)
        {
            yield return Fade(1f);
        }

        SceneManager.LoadScene(destinationScene);
    }

    private IEnumerator Fade(float targetAlpha)
    {
        if (fadeScreen == null)
            yield break;

        float startAlpha = fadeScreen.color.a;
        float elapsed = 0f;

        if (fadeDuration <= 0f)
        {
            Color instantColor = fadeScreen.color;
            instantColor.a = targetAlpha;
            fadeScreen.color = instantColor;
            yield break;
        }

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            Color color = fadeScreen.color;
            color.a = alpha;
            fadeScreen.color = color;

            yield return null;
        }

        Color finalColor = fadeScreen.color;
        finalColor.a = targetAlpha;
        fadeScreen.color = finalColor;
    }
}
