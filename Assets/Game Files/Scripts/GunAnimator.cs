using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunAnimator : MonoBehaviour
{
    public Animator gunAnimator;
    public Player player;

    void Start()
    {
        // Ensure that player is not null before proceeding
        if (player == null)
        {
            Debug.LogError("Player reference is not assigned in the inspector.");
        }
    }

    void Update()
    {
        // Check if player is not null before accessing CurrentWeapon
        if (player != null)
        {
            GameObject PlayerGun = player.CurrentWeapon;

            // Check if PlayerGun is not null before getting the Animator component
            if (PlayerGun != null)
            {
                gunAnimator = PlayerGun.GetComponent<Animator>();

                // Check if gunAnimator and this component's Animator are not null
                if (gunAnimator != null && this.GetComponent<Animator>() != null)
                {
                    this.GetComponent<Animator>().runtimeAnimatorController = gunAnimator.runtimeAnimatorController;
                }
                else
                {
                    Debug.LogWarning("gunAnimator or this GameObject's Animator component is missing.");
                }
            }
            else
            {
                Debug.LogWarning("Player's CurrentWeapon is null.");
            }
        }
    }
}
