
using UnityEngine;

public class EXPPickup : MonoBehaviour
{
    //NEW: EXP Pickup Value
    [Header("EXP Settings")]
    public int expValue = 5;

    //NEW: Prevent Duplicate Collection
    private bool collected = false;

    //NEW: Automatically Collect EXP On Touch
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        //NEW: Look For PlayerEXP
        //Works if the collider is on a child
        //of the player GameObject.
        PlayerEXP playerEXP =
            other.GetComponentInParent<PlayerEXP>();

        if (playerEXP == null)
            return;

        collected = true;

        //NEW: Give EXP To Player
        playerEXP.AddEXP(expValue);

        //NEW: Remove Collected Orb
        Destroy(gameObject);
    }
}
