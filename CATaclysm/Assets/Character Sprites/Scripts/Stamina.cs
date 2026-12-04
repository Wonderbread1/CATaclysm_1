using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Stamina : MonoBehaviour
{
    public int maxStamina = 3;
    public int currentStamina = 3;
    public float regenCooldown = 15f;

    public Animator[] staminaAnimators;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentStamina = maxStamina;
        UpdateStaminaUI();
    }

    // Update is called once per frame
    void Update()
    {
        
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
        for (int i = 0; i < staminaAnimators.Length; i++)
        {
            if (staminaAnimators[i] != null)
            {
                bool empty = i >= currentStamina;
                staminaAnimators[i].SetBool("IsEmpty", empty);
            }
           
           
        }
    }

}
