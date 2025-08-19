using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;


public class Gun:MonoBehaviour
{
    //Weapon Properties
    [Header("Weapon Properties")]
    [SerializeField] float FireRate;
    [SerializeField] float AimSpeed;
    [SerializeField] float RotationSpeed;
    [SerializeField] float BulletRange;
    [SerializeField] float NextFireTime = 0f;
    [SerializeField] float WeaponDamage;
    [SerializeField] float RecoilAmount;
    [SerializeField] float GunMovementSpeed;
    [SerializeField] float TimeToReload;
    public float WeaponCost;
    public bool WeaponPurchased;

    //Ammo Variables
    [Header("Ammo")]
    public float AmmoInThePack;
    public float ExtraAmmoAmount;
    [SerializeField] float MaxInAmmoInClip;
    public float CurrentAmmo;

    //Vectors
    [Header("Vectors")]
    [SerializeField] Vector3 AimPosition;
    [SerializeField] Vector3 OriginalPos;
    [SerializeField] Vector3 RecoilDirection;
    [SerializeField] Vector3 MovingDirection;

    //Sound Effects
    [Header("Sound Effects")]
    [SerializeField] AudioSource GunShot;


    [Header("Weapon Components")]
    [SerializeField] GameObject Bullet;
    [SerializeField] Player Player;
    [SerializeField] Transform BulletOrigin;
    [SerializeField] Animator Anim;
    [SerializeField] UIManager uiManager;
    [SerializeField] GunAnimator GunAnimator;
    public GameObject Panel;

    void Start()
    {
        OriginalPos = transform.localPosition;
        CurrentAmmo = MaxInAmmoInClip;
        Player = GameObject.FindAnyObjectByType<Player>();
        uiManager.UpdateAmmoUI();
       
    }

    // Update is called once per frame
    void Update()
    {
        Shooting();
        Aim();
        WalkingWithWeapon();
        uiManager.UpdateAmmoUI();
        Reload();
       

    }


    void Shooting()
    {
        if (Input.GetButton("Fire1") && Time.time >= NextFireTime && CurrentAmmo > 0)
        {
            GameObject Projectile = Instantiate(Bullet, BulletOrigin.position, Quaternion.identity);
            Projectile.transform.localRotation = BulletOrigin.rotation;
            Projectile.GetComponent<Rigidbody>().velocity = BulletOrigin.transform.forward * BulletRange;
            Projectile.GetComponent<Bullets>().SetDamage(WeaponDamage);
            GunShot.Play();
            Destroy(Projectile, 2f);
            NextFireTime = Time.time + FireRate;
            Recoil();
            CurrentAmmo--;
            uiManager.UpdateAmmoUI();
            
        }

       

    }

    void WalkingWithWeapon()
    {
        bool PlayerIsWalking = Player.GetComponent<Player>().isWalking;
        bool PlayerIsRunning = Player.GetComponent<Player>().isRunning;
        float PlayerSpeed = Player.GetComponent<Player>().Speed;

        if(PlayerIsWalking && !PlayerIsRunning)
        {
            GunAnimator.GetComponent<Animator>().SetBool("Walk", true);
            GunAnimator.GetComponent<Animator>().SetBool("Sprint", false);
        }

        if (!PlayerIsWalking && PlayerIsRunning)
        {
            GunAnimator.GetComponent<Animator>().SetBool("Sprint", true);
        }

        if (!PlayerIsRunning && !PlayerIsWalking)
        {
            GunAnimator.GetComponent<Animator>().SetBool("Walk", false);
            GunAnimator.GetComponent<Animator>().SetBool("Sprint", false); 
        }




    }

    void Recoil()
    {
        //transform.position -= RecoilDirection * Time.deltaTime * RecoilAmount;
        float interpolationFactor = Time.deltaTime * RecoilAmount;

        if (Input.GetButton("Fire1"))
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, RecoilDirection, interpolationFactor);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, OriginalPos, interpolationFactor);
        }

    }

    void Reload()
    {

        if(Input.GetKey(KeyCode.R))
        {
            uiManager.UpdateAmmoUI();
   
            float AmmoNeededToReload = MaxInAmmoInClip - CurrentAmmo;

            if (AmmoInThePack >= AmmoNeededToReload)
            {
                AmmoInThePack -= AmmoNeededToReload;
                CurrentAmmo += AmmoNeededToReload;
            }

            else
            {
                CurrentAmmo += AmmoInThePack;
                AmmoInThePack = 0;

            }
        }

       


    }

   

    void Aim()
    {
        float interpolationFactor = Time.deltaTime * AimSpeed;

        if (Input.GetKey(KeyCode.Mouse1))
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, AimPosition, interpolationFactor);
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, OriginalPos, interpolationFactor);
        }
    }

   
}
