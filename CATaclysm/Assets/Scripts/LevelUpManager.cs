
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
        if (menuClosing)
            return;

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

        if (Input.GetKeyDown(KeyCode.A))
        {
            selectedOption = 0;
            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            selectedOption = 1;
            UpdateSelection();
        }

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

        Health health = playerEXP.GetComponent<Health>();
        Stamina stamina = playerEXP.GetComponent<Stamina>();

        GameProgressManager manager =
            GameProgressManager.EnsureInstance();

        if (selectedOption == 0)
        {
            if (health == null)
            {
                Debug.LogWarning(
                    "Cannot upgrade HP: Health missing!"
                );
                return;
            }

            health.UpgradeMaxHealth();
            manager.AddHealthUpgrade();

            Debug.Log("HEALTH UP selected!");
        }
        else
        {
            if (stamina == null)
            {
                Debug.LogWarning(
                    "Cannot upgrade stamina: Stamina missing!"
                );
                return;
            }

            stamina.UpgradeMaxStamina();
            manager.AddStaminaUpgrade();

            Debug.Log("STAMINA UP selected!");
        }

        playerEXP.SpendUpgradePoint();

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

        Time.timeScale = 1f;

        Debug.Log("Level Up Menu Closed!");
    }

    private void OnDestroy()
    {
        if (menuOpen)
            Time.timeScale = 1f;

        IsLevelUpMenuOpen = false;
    }
}
