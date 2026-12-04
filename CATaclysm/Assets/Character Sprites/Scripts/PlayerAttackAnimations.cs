
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttackAnimations : MonoBehaviour
{
    private Animator animate;
    private PlayerBlock playerBlock;
    private PlayerAction playerAction;

    // NEW: Tracks equipped sword.
    private SwordUpgradeManager swordManager;

    [Header("Input System")]
    [SerializeField] private InputActionAsset controls;

    private InputAction attackAction;

    [Header("Rusty Sword Animations (Tier 0)")]
    public string atk_right = "MC_Attack_Right_Clip";
    public string atk_left = "MC_Attack_Left_Clip";
    public string atk_up = "MC_Attack_Up_Clip";
    public string atk_down = "MC_Attack_Down_Clip";

    [Header("Sword 1 Animations (Tier 1)")]
    public string sword1_right = "Sword_1_Right_Clip";
    public string sword1_left = "Sword_1_Left_Clip";
    public string sword1_up = "Sword_1_Up_Clip";
    public string sword1_down = "Sword_1_Down_Clip";

    [Header("Sword 2 Animations (Tier 2)")]
    public string sword2_right = "Sword_2_Right_Clip";
    public string sword2_left = "Sword_2_Left_Clip";
    public string sword2_up = "Sword_2_Up_Clip";
    public string sword2_down = "Sword_2_Down_Clip";

    [Header("Attack Settings")]
    public float atkLength = 0.4f;

    public bool isAtk = false;

    [Header("Inventory Check")]
    public InventorySelector inventorySelector;
    public InventoryManager inventoryManager;

    private void Start()
    {
        animate = GetComponent<Animator>();
        playerBlock = GetComponent<PlayerBlock>();
        playerAction = GetComponent<PlayerAction>();

        // NEW: Find the sword upgrade manager.
        swordManager = GetComponent<SwordUpgradeManager>();

        if (swordManager == null)
        {
            Debug.LogWarning(
                "PlayerAttackAnimations: " +
                "SwordUpgradeManager not found!"
            );
        }

        SetControlMap("Normal_Keyboard");
    }

    private void OnDisable()
    {
        if (attackAction != null)
            attackAction.Disable();

        CancelInvoke(nameof(ResetAtk));
        isAtk = false;
    }

    public void SetControlMap(string mapName)
    {
        if (controls == null)
        {
            Debug.LogError(
                "Animation Controls asset is not assigned!"
            );
            return;
        }

        if (attackAction != null)
            attackAction.Disable();

        InputActionMap map =
            controls.FindActionMap(mapName);

        if (map == null)
        {
            Debug.LogError(
                "Animation Action Map not found: " +
                mapName
            );
            return;
        }

        attackAction = map.FindAction("Attack");

        if (attackAction == null)
        {
            Debug.LogError(
                "Attack action not found in " +
                mapName
            );
            return;
        }

        attackAction.Enable();
    }

    private void Update()
    {
        if (LevelUpManager.IsLevelUpMenuOpen)
            return;

        if (playerBlock != null &&
            playerBlock.isBlock)
            return;

        if (playerAction != null &&
            playerAction.isAction)
            return;

        if (isAtk || attackAction == null)
            return;

        // Only allow sword attack animations
        // while the sword inventory slot is selected.
        if (inventorySelector != null &&
            inventoryManager != null)
        {
            string currentItem =
                inventoryManager.GetSelectedItemType(
                    inventorySelector.selectedIndex
                );

            if (currentItem != "Sword")
                return;
        }

        if (!attackAction.WasPressedThisFrame())
            return;

        Vector2 input =
            attackAction.ReadValue<Vector2>();

        // NEW: Get the equipped sword tier.
        int swordTier = 0;

        if (swordManager != null)
            swordTier = swordManager.GetCurrentSwordTier();

        string selectedAnimation = "";

        // Choose direction and sword tier.
        if (Mathf.Abs(input.y) >= Mathf.Abs(input.x))
        {
            if (input.y > 0f)
            {
                selectedAnimation =
                    GetAttackAnimation(swordTier, "Up");
            }
            else if (input.y < 0f)
            {
                selectedAnimation =
                    GetAttackAnimation(swordTier, "Down");
            }
        }
        else
        {
            if (input.x > 0f)
            {
                selectedAnimation =
                    GetAttackAnimation(swordTier, "Right");
            }
            else if (input.x < 0f)
            {
                selectedAnimation =
                    GetAttackAnimation(swordTier, "Left");
            }
        }

        if (!string.IsNullOrEmpty(selectedAnimation))
        {
            PerformAttack(selectedAnimation);
        }
    }

    // NEW: Select the animation based on
    // the current sword tier and attack direction.
    private string GetAttackAnimation(
        int swordTier,
        string direction)
    {
        switch (swordTier)
        {
            case 2:
                switch (direction)
                {
                    case "Up": return sword2_up;
                    case "Down": return sword2_down;
                    case "Left": return sword2_left;
                    case "Right": return sword2_right;
                }
                break;

            case 1:
                switch (direction)
                {
                    case "Up": return sword1_up;
                    case "Down": return sword1_down;
                    case "Left": return sword1_left;
                    case "Right": return sword1_right;
                }
                break;

            default:
                switch (direction)
                {
                    case "Up": return atk_up;
                    case "Down": return atk_down;
                    case "Left": return atk_left;
                    case "Right": return atk_right;
                }
                break;
        }

        return "";
    }

    private void PerformAttack(string animationName)
    {
        if (animate == null)
            return;

        // Check that the animation state exists.
        int stateHash = Animator.StringToHash(
            "Base Layer." + animationName
        );

        if (!animate.HasState(0, stateHash))
        {
            Debug.LogWarning(
                "Attack animation state not found: " +
                animationName
            );
            return;
        }

        isAtk = true;

        animate.Play(animationName, 0, 0f);

        CancelInvoke(nameof(ResetAtk));
        Invoke(nameof(ResetAtk), atkLength);
    }

    private void ResetAtk()
    {
        isAtk = false;
    }
}
