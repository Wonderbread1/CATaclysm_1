using UnityEngine;

public class Dodge : MonoBehaviour
{
    private Animator animator;
    private PlayerAnimation playerAni;
    private PlayerAction playerAction;
    private PlayerAttackAnimations playerAtk;
    private Stamina playerStamina;
    private Rigidbody2D rb;

    //animations for block
    public string dodge_right = "Dodge_Right_Clip";
    public string dodge_left = "Dodge_Left_Clip";
    public string dodge_up = "Dodge_Up_Clip";
    public string dodge_down = "Dodge_Down_Clip";

    public float DodgeLength = 0.4f;
    public float normalSpeed = 1.8f;
    public float dodgeSpeed = 2.4f;

    public bool isDodge = false;
    private Vector2 dodgeDir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        playerAni = GetComponent<PlayerAnimation>();
        playerAction = GetComponent<PlayerAction>();
        playerAtk = GetComponent<PlayerAttackAnimations>();
        playerStamina = GetComponent<Stamina>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerAtk != null && playerAtk.isAtk)
        {
            return;
        }
        if (playerAction != null && playerAction.isAction)
        {
            return;
        }

        if (!isDodge && Input.GetKeyDown(KeyCode.F))
        {
            PerformDodge();
        }
    }

    void PerformDodge()
    {

        if (playerStamina != null)
        {
            if (!playerStamina.UseStamina())
            {
                return;
            }
        }

        isDodge = true;

        string statePlay = "";

        //finds the last direction to play the right block animation that faces the same direction
        switch (playerAni.lastDir)
        {
            case "right":
                statePlay = (dodge_right);
                dodgeDir = Vector2.right;
                break;
            case "left":
                statePlay = (dodge_left);
                dodgeDir = Vector2.left;
                break;
            case "up":
                statePlay = (dodge_up);
                dodgeDir = Vector2.up;
                break;
            case "down":
                statePlay = (dodge_down);
                dodgeDir = Vector2.down;
                break;
        }

        if (!string.IsNullOrEmpty(statePlay))
        {
            animator.Play(statePlay, 0, 0f);

        }

        if (rb != null)
        {
            rb.linearVelocity = dodgeDir * dodgeSpeed;
        }

        Invoke(nameof(ResetDodge), DodgeLength);


    }

    private void ResetDodge()
    {
        isDodge = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }
}
