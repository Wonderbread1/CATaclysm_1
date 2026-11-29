
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;

public class FindMissingScripts
{
    [MenuItem("Tools/Find Missing Scripts")]
    public static void FindMissing()
    {
        int missingCount = 0;

        for (int s = 0; s < SceneManager.sceneCount; s++)
        {
            Scene scene = SceneManager.GetSceneAt(s);

            if (!scene.isLoaded)
                continue;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Transform[] objects =
                    root.GetComponentsInChildren<Transform>(true);

                foreach (Transform obj in objects)
                {
                    int count = GameObjectUtility
                        .GetMonoBehavioursWithMissingScriptCount(
                            obj.gameObject
                        );

                    if (count > 0)
                    {
                        missingCount += count;

                        Debug.LogWarning(
                            "MISSING SCRIPT FOUND ON: " +
                            obj.gameObject.name,
                            obj.gameObject
                        );
                    }
                }
            }
        }

        Debug.Log(
            "Missing script scan complete. Found: " +
            missingCount
        );
    }
}
