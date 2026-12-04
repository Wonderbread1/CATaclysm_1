
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Stamina : MonoBehaviour
{
    public int maxStamina = 3;
    public int currentStamina = 3;
    public float regenCooldown = 15f;

    public Animator[] staminaAnimators;

    private void Start()
    {
        // Restore purchased upgrades when a scene loads.
        GameProgressManager manager =
            GameProgressManager.EnsureInstance();

        maxStamina += manager.staminaUpgradeCount;
        currentStamina = maxStamina;

        UpdateStaminaUI();
    }

    public void UpgradeMaxStamina()
    {
        maxStamina += 1;
        currentStamina = Mathf.Min(
            currentStamina + 1,
            maxStamina
        );

        UpdateStaminaUI();

        Debug.Log("Maximum stamina increased to " + maxStamina);
    }

    public bool UseStamina()
    {
        if (currentStamina > 0)
        {
            currentStamina--;
            UpdateStaminaUI();

            StopAllCoroutines();
            StartCoroutine(RegenerateStaminaAfterDelay());
            return true;
        }

        return false;
    }

    private IEnumerator RegenerateStaminaAfterDelay()
    {
        yield return new WaitForSeconds(regenCooldown);

        if (currentStamina < maxStamina)
        {
            currentStamina++;
            UpdateStaminaUI();
        }
    }

    private void UpdateStaminaUI()
    {
        if (staminaAnimators == null)
            return;

        for (int i = 0; i < staminaAnimators.Length; i++)
        {
            if (staminaAnimators[i] == null)
                continue;

            // Reveal only the icons the player has unlocked.
            staminaAnimators[i].gameObject.SetActive(
                i < maxStamina
            );

            if (i < maxStamina)
            {
                bool empty = i >= currentStamina;
                staminaAnimators[i].SetBool("IsEmpty", empty);
            }
        }
    }
}
