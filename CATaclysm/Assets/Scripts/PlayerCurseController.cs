
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerCurseController : MonoBehaviour
{
    private Player_Movement movement;
    private Player_Attack attack;
    private PlayerAttackAnimations attackAnimations;
    private PlayerAnimation movementAnimations;

    private PlayerKeyInventory keyInventory;

    private void Awake()
    {
        movement = GetComponent<Player_Movement>();
        attack = GetComponent<Player_Attack>();
        attackAnimations = GetComponent<PlayerAttackAnimations>();
        movementAnimations = GetComponent<PlayerAnimation>();

        keyInventory = GetComponent<PlayerKeyInventory>();
    }

    private void Start()
    {
        // Wait for the key persistence and movement
        // scripts to finish initializing.
        StartCoroutine(RestoreCurseAfterLoading());
    }

    private IEnumerator RestoreCurseAfterLoading()
    {
        // Wait until the next frame.
        yield return null;

        RestoreCurseFromInventory();

        // Reapply after frame initialization in case
        // another component initialized its controls.
        yield return new WaitForEndOfFrame();

        RestoreCurseFromInventory();
    }

    public void RestoreCurseFromInventory()
    {
        if (keyInventory == null)
            keyInventory = GetComponent<PlayerKeyInventory>();

        if (keyInventory == null)
            return;

        if (keyInventory.hasObjectiveKey)
        {
            SetInvertedCurse();

            Debug.Log(
                "Objective key restored! " +
                "Inverted controls activated."
            );
        }
    }

    private void Update()
    {
        // Existing temporary testing shortcuts.
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.f1Key.wasPressedThisFrame)
            SetNormalControls();

        if (Keyboard.current.f2Key.wasPressedThisFrame)
            SetSwappedCurse();

        if (Keyboard.current.f3Key.wasPressedThisFrame)
            SetInvertedCurse();

        if (Keyboard.current.f4Key.wasPressedThisFrame)
            SetChaosCurse();
    }

    public void SetNormalControls()
    {
        ChangeControls("Normal_Keyboard");
    }

    public void SetSwappedCurse()
    {
        ChangeControls("Curse_Swapped_Keyboard");
    }

    public void SetInvertedCurse()
    {
        ChangeControls("Curse_Inverted_Keyboard");
    }

    public void SetChaosCurse()
    {
        ChangeControls("Curse_CHAOS_Keyboard");
    }

    private void ChangeControls(string mapName)
    {
        if (movement == null)
            movement = GetComponent<Player_Movement>();

        if (attack == null)
            attack = GetComponent<Player_Attack>();

        if (attackAnimations == null)
            attackAnimations =
                GetComponent<PlayerAttackAnimations>();

        if (movementAnimations == null)
            movementAnimations =
                GetComponent<PlayerAnimation>();

        if (movement != null)
            movement.SetControlMap(mapName);

        if (attack != null)
            attack.SetControlMap(mapName);

        if (attackAnimations != null)
            attackAnimations.SetControlMap(mapName);

        if (movementAnimations != null)
            movementAnimations.SetControlMap(mapName);

        Debug.Log("Controls changed to: " + mapName);
    }
}
