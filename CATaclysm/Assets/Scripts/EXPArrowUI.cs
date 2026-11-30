
using UnityEngine;
using UnityEngine.UI;

public class EXPArrowUI : MonoBehaviour
{
    [Header("Player Experience")]
    public PlayerEXP playerEXP;

    [Header("Arrow Display")]
    public Image arrowImage;

    [Header("Arrow Animation Frames")]
    public Sprite[] arrowFrames;

    private void Start()
    {
        if (playerEXP == null ||
            arrowImage == null ||
            arrowFrames == null ||
            arrowFrames.Length == 0)
        {
            Debug.LogWarning(
                "EXPArrowUI: Missing references!"
            );
            return;
        }

        // Listen for EXP and upgrade changes
        playerEXP.OnEXPChanged += UpdateArrow;
        playerEXP.OnUpgradesChanged += UpdateArrow;

        UpdateArrow();
    }

    public void UpdateArrow()
    {
        if (playerEXP == null ||
            arrowImage == null ||
            arrowFrames == null ||
            arrowFrames.Length == 0)
            return;

        int frameIndex;

        // NEW: Keep arrow fully golden while upgrades are available
        if (playerEXP.HasAvailableUpgrade())
        {
            frameIndex = arrowFrames.Length - 1;
        }
        else
        {
            // Otherwise show current EXP progress
            float progress = playerEXP.GetEXPProgress();

            frameIndex = Mathf.Clamp(
                Mathf.FloorToInt(
                    progress * (arrowFrames.Length - 1)
                ),
                0,
                arrowFrames.Length - 1
            );
        }

        arrowImage.sprite = arrowFrames[frameIndex];
    }

    private void OnDestroy()
    {
        if (playerEXP != null)
        {
            playerEXP.OnEXPChanged -= UpdateArrow;
            playerEXP.OnUpgradesChanged -= UpdateArrow;
        }
    }
}
