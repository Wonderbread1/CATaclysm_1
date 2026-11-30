
using UnityEngine;
using System.Collections;

public class LevelUpManager : MonoBehaviour
{
    [Header("Player Experience")]
    public PlayerEXP playerEXP;

    [Header("Level Up Menu")]
    public GameObject levelUpCanvas;

    [Header("Upgrade Options")]
    public RectTransform healthOption;
    public RectTransform staminaOption;

    [Header("Selection Border")]
    public RectTransform selectionBorder;

    // 0 = Health, 1 = Stamina
    private int selectedOption = 0;

    private bool menuOpen = false;
    private bool menuClosing = false;

    private Vector2 originalBorderPosition;

    public static bool IsLevelUpMenuOpen { get; private set; }

    private void Start()
    {
        IsLevelUpMenuOpen = false;

        if (selectionBorder != null)
        {
            originalBorderPosition =
                selectionBorder.anchoredPosition;
        }

        if (levelUpCanvas != null)
        {
            levelUpCanvas.SetActive(false);
        }
    }

    private void Update()
    {
        // Ignore input while the menu is closing
        if (menuClosing)
            return;

        // Open the menu with L when upgrades are available
        if (!menuOpen)
        {
            if (Input.GetKeyDown(KeyCode.L) &&
                playerEXP != null &&
                playerEXP.HasAvailableUpgrade())
            {
                OpenMenu();
            }

            return;
        }

        // Select Health
        if (Input.GetKeyDown(KeyCode.A))
        {
            selectedOption = 0;
            UpdateSelection();
        }

        // Select Stamina
        if (Input.GetKeyDown(KeyCode.D))
        {
            selectedOption = 1;
            UpdateSelection();
        }

        // NEW: Confirm upgrade with E instead of Space
        if (Input.GetKeyDown(KeyCode.E))
        {
            ConfirmUpgrade();
        }
    }

    private void OpenMenu()
    {
        if (levelUpCanvas == null ||
            selectionBorder == null ||
            healthOption == null ||
            staminaOption == null)
        {
            Debug.LogWarning(
                "LevelUpManager: Missing menu references!"
            );
            return;
        }

        menuOpen = true;
        menuClosing = false;
        IsLevelUpMenuOpen = true;

        selectedOption = 0;
        UpdateSelection();

        levelUpCanvas.SetActive(true);

        // Pause gameplay
        Time.timeScale = 0f;

        Debug.Log("Level Up Menu Opened!");
    }

    private void UpdateSelection()
    {
        if (selectionBorder == null ||
            healthOption == null ||
            staminaOption == null)
            return;

        if (selectedOption == 0)
        {
            selectionBorder.anchoredPosition =
                originalBorderPosition;
        }
        else
        {
            Vector2 offset =
                staminaOption.anchoredPosition -
                healthOption.anchoredPosition;

            selectionBorder.anchoredPosition =
                originalBorderPosition + offset;
        }
    }

    private void ConfirmUpgrade()
    {
        if (playerEXP == null ||
            !playerEXP.HasAvailableUpgrade())
            return;

        if (selectedOption == 0)
        {
            Debug.Log("HEALTH UP selected!");
        }
        else
        {
            Debug.Log("STAMINA UP selected!");
        }

        // Spend one upgrade point
        playerEXP.SpendUpgradePoint();

        // Keep menu open if more upgrades are available
        if (playerEXP.HasAvailableUpgrade())
        {
            selectedOption = 0;
            UpdateSelection();
        }
        else
        {
            StartCoroutine(CloseMenuAtEndOfFrame());
        }
    }

    private IEnumerator CloseMenuAtEndOfFrame()
    {
        menuClosing = true;

        // Prevent gameplay inputs from reacting
        // during the same frame as confirmation
        yield return new WaitForEndOfFrame();

        CloseMenu();
    }

    private void CloseMenu()
    {
        if (levelUpCanvas != null)
        {
            levelUpCanvas.SetActive(false);
        }

        menuOpen = false;
        menuClosing = false;
        IsLevelUpMenuOpen = false;

        // Resume gameplay
        Time.timeScale = 1f;

        Debug.Log("Level Up Menu Closed!");
    }

    private void OnDestroy()
    {
        if (menuOpen)
        {
            Time.timeScale = 1f;
        }

        IsLevelUpMenuOpen = false;
    }
}
