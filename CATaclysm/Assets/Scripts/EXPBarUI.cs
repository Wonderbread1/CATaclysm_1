
using UnityEngine;
using UnityEngine.UI;

public class EXPBarUI : MonoBehaviour
{
    [Header("EXP References")]
    public PlayerEXP playerEXP;
    public Slider expSlider;

    //NEW: Reference To The Gold Fill Image
    [Header("Fill Visual")]
    public Image fillImage;

    void Start()
    {
        if (playerEXP == null ||
            expSlider == null ||
            fillImage == null)
        {
            Debug.LogWarning(
                "EXPBarUI: Missing references!"
            );
            return;
        }

        //NEW: Configure EXP bar.
        expSlider.minValue = 0f;
        expSlider.maxValue = 1f;
        expSlider.interactable = false;

        //NEW: Listen for EXP changes.
        playerEXP.OnEXPChanged += UpdateEXPBar;

        UpdateEXPBar();
    }

    //NEW: Update bar when EXP changes.
    public void UpdateEXPBar()
    {
        if (playerEXP == null ||
            expSlider == null ||
            fillImage == null)
            return;

        float progress =
            playerEXP.GetEXPProgress();

        //NEW: Update Slider progress.
        expSlider.value = progress;

        //NEW: Hide gold fill completely at zero.
        fillImage.enabled = progress > 0f;
    }

    void OnDestroy()
    {
        if (playerEXP != null)
        {
            playerEXP.OnEXPChanged -= UpdateEXPBar;
        }
    }
}
