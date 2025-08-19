using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Player : MonoBehaviour
{
    [Header("Player properties")]
    public float Speed;
    [SerializeField] float Distance;
    [SerializeField] float CurrentHealth;
    [SerializeField] float MaxHealth;
    [SerializeField] float ExtraHealthAmount;
    [SerializeField] float ThrowSpeed;
    [SerializeField] int Grenades;
    public float Points;

    [Header("Components needed")]
    [SerializeField] Rigidbody rb;
    [SerializeField] Transform RayOrigin;
    [SerializeField] Transform WeaponManager;
    [SerializeField] Transform GernadePos;
    [SerializeField] Transform CurrentWeaponTransform;
    [SerializeField] Rigidbody CurrentWeaponRigidBody;
    public GameObject CurrentWeapon = null;
    [SerializeField] GameObject Gernade;
    private GameObject lastHitItem = null;
    [SerializeField] Image HealthBar;
    [SerializeField] TextMeshProUGUI PointsUI;
    public GameObject LoseMenu;
    [SerializeField] GameObject PauseMenuUI;

    [Header("Flags")]
    public bool CanGrabGun = true;
    public bool GunEquipped = false;
    public bool isWalking;
    public bool isRunning;
    public bool PlayerSpeedAdded;
    public bool GernadeThrowed;
    public bool GameIsPaused = false;




    void Start()
    {
        //Setting the current health to the max one 
        CurrentHealth = MaxHealth;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Calling the actions
        Move();
        DetectGun();
        UpdateHealthUI();
        DetectHealthAndAmmo();
        DisplayPoints();
        PlayerDied();
        Sprint();

        //Checking if the player can grab the weapon
        if (CanGrabGun && Input.GetKeyDown(KeyCode.E) && CurrentWeapon != null)
        {
            Gun gunScript = CurrentWeapon.GetComponent<Gun>();
            if (gunScript != null)
            {
                if (!gunScript.WeaponPurchased && Points >= gunScript.WeaponCost)
                {
                    GrabGun();
                    Points -= gunScript.WeaponCost;
                    gunScript.WeaponPurchased = true;
                }
                else if (gunScript.WeaponPurchased)
                {
                    GrabGun();
                }
            }
        }


        //Checking if the player can drop the gun
        if (Input.GetKey(KeyCode.Q))
        {
            //Calling the drop gun function
            DropGun();
        }
    }

    void Move()
    {
        //Storing the Horizontal axis value into a variable
        float Horizontal = Input.GetAxis("Horizontal");

        //Storing the Vertical axis value into a variable
        float Vertical = Input.GetAxis("Vertical");

        //Setting the direction that the player will move to
        Vector3 Direction = transform.right * Horizontal + transform.forward * Vertical;

        //Moving the player by assigning the direction vector
        //To the velocity vector of the rigid body component
        rb.velocity = Direction * Speed;
    }

    void Sprint()
    {
        if (rb.velocity.magnitude > 0.1)
        {
            isRunning = false;
            isWalking = true;

            if(Input.GetKey(KeyCode.LeftShift))
            {
                isRunning = true;
                isWalking = false;

                if(!PlayerSpeedAdded)
                {
                    Speed += 3;
                    PlayerSpeedAdded = true;
                }
            }

            if(Input.GetKeyUp(KeyCode.LeftShift))
            {
                isRunning = false;
                isWalking = true;

                if(PlayerSpeedAdded)
                {
                    Speed = 5;
                    PlayerSpeedAdded = false;

                }
            }
        }

        else
        {
            isWalking = false; 
            isRunning = false;
        }
    }

    void DetectGun()
    {
        //Initializing a new ray
        //Setting the ray properties
        Ray ray = new Ray(RayOrigin.position, RayOrigin.forward);

        //Initializing a RaycastHit
        RaycastHit hit;

        Debug.DrawLine(ray.origin, ray.origin + ray.direction * Distance);


        //Checking if the ray is hitting something
        if (Physics.Raycast(ray, out hit, Distance))
        {
            //Checking the ray is hitting a game object tagged weapon
            if (hit.collider.CompareTag("Weapon") && !GunEquipped)
            {

                if(hit.collider.GetComponent<Gun>().WeaponPurchased == true)
                {
                    //Setting the CanGrabGun flag to true
                    CanGrabGun = true;
                    //Setting the current weapon to the detected weapon 
                    CurrentWeapon = hit.transform.gameObject;
                    //Set the flag of weapon purchased to true
                    CurrentWeapon.GetComponent<Gun>().WeaponPurchased = true;
                }

                if (hit.collider.GetComponent<Gun>().WeaponPurchased == false)
                {
                    //Setting the CanGrabGun flag to true
                    CanGrabGun = true;
                    //Setting the current weapon to the detected weapon 
                    CurrentWeapon = hit.transform.gameObject;


                }
            }
        }
        //Setting the CanGrabGun flag to false
        else
        {
            CanGrabGun = false;
        }
    }

    void DetectHealthAndAmmo()
    {
        //Initializing a new ray
        //Setting the ray properties
        Ray ray = new Ray(RayOrigin.position, RayOrigin.forward);
        RaycastHit hit;

        Debug.DrawLine(ray.origin, ray.origin + ray.direction * Distance);

        //Checking if the ray is hitting something
        if (Physics.Raycast(ray, out hit, Distance))
        {
            //Checking if the ray is hitting a game object tagged with health
            if (hit.collider.CompareTag("Health"))
            {
                if (lastHitItem != null && lastHitItem != hit.collider.gameObject)
                {
                    lastHitItem.GetComponent<Item>().Panel.SetActive(false);
                }

                hit.collider.gameObject.GetComponent<Item>().Panel.SetActive(true);
                lastHitItem = hit.collider.gameObject;

                if (CurrentHealth < MaxHealth && Input.GetKey(KeyCode.E))
                {
                    //Calculate the health needed so it maxes the current health
                    float HealthNeeded = MaxHealth - CurrentHealth;
                    //Increasing the player health by the needed amount
                    CurrentHealth += HealthNeeded;
                    //Decrementing the number of points from the player
                    Points -= 1000;
                }
            }
            else
            {
                if (lastHitItem != null)
                {
                    lastHitItem.GetComponent<Item>().Panel.SetActive(false);
                    lastHitItem = null;
                }
            }

            
        
        }
        else
        {
            if (lastHitItem != null)
            {
                lastHitItem.GetComponent<Item>().Panel.SetActive(false);
                lastHitItem = null;
            }
        }
    }

    void UpdateHealthUI()
    {
        //Tweaking the health bar using this formula
        HealthBar.fillAmount = CurrentHealth / MaxHealth;
    }

    public void DisplayPoints()
    {
        //Displaying the points
        PointsUI.text = "Points : " + Points;
    }

    

    void GrabGun()
    {
        //Checking if the gun is not equipped
        if (!GunEquipped)
        {
            //Enabling the gun script 
            CurrentWeapon.GetComponent<Gun>().enabled = true;
            CurrentWeapon.GetComponent<Animator>().enabled = true;

            //Tweaking the flags
            CanGrabGun = false;
            GunEquipped = true;

            //Transform part 
            CurrentWeaponTransform = CurrentWeapon.GetComponentInParent<Transform>();
            CurrentWeaponTransform.parent = WeaponManager.transform;
            CurrentWeaponTransform.localPosition = Vector3.zero;
            CurrentWeaponTransform.localEulerAngles = Vector3.zero;

            //Physics part 
            CurrentWeaponRigidBody = CurrentWeapon.GetComponentInParent<Rigidbody>();
            CurrentWeaponRigidBody.isKinematic = true;
            CurrentWeaponRigidBody.useGravity = false;
        }
    }

  

    
    void PlayerDied()
    {
        if(CurrentHealth <= 0)
        {
            LoseMenu.SetActive(true);
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    void DropGun()
    {
        
        if(CurrentWeaponTransform != null)
        {
            CurrentWeaponTransform.SetParent(null, true);
            CurrentWeaponTransform.GetComponent<Gun>().enabled = false;
            CurrentWeaponTransform.GetComponent<Animator>().enabled = false;
        }
        
        GunEquipped = false;
        CanGrabGun = true;

        if(CurrentWeaponRigidBody != null)
        {
            CurrentWeaponRigidBody.velocity = Vector3.zero;
            CurrentWeaponRigidBody.isKinematic = false;
            CurrentWeaponRigidBody.useGravity = true;
            CurrentWeaponRigidBody.AddForce(this.transform.forward * 5, ForceMode.Impulse);
        }
       
        CurrentWeapon = null;
        CurrentWeaponTransform = null;
        CurrentWeaponRigidBody = null;
    }

    public void DecreasePlayerHealth(float Damage)
    {
        //Decreasing the player health
        CurrentHealth -= Damage;
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Ammo"))
        {
            if (Input.GetKeyDown(KeyCode.E) && CurrentWeapon != null && Points >= 300)
            {
                //Storing the gun script into a variable 
                Gun gunScript = CurrentWeapon.GetComponent<Gun>();
                //Checking if the gun script is not null
                if (gunScript != null)
                {
                    //Incrementing the ammo of the weapon by the extra amount
                    gunScript.AmmoInThePack += gunScript.ExtraAmmoAmount;
                    //Decrementing the number of points
                    Points -= 300;
                }
            }
        }
        
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Ammo"))
        {
            if (Input.GetKeyDown(KeyCode.E) && CurrentWeapon != null && Points >= 300)
            {
                //Storing the gun script into a variable 
                Gun gunScript = CurrentWeapon.GetComponent<Gun>();
                //Checking if the gun script is not null
                if (gunScript != null)
                {
                    //Incrementing the ammo of the weapon by the extra amount
                    gunScript.AmmoInThePack += gunScript.ExtraAmmoAmount;
                    //Decrementing the number of points
                    Points -= 300;
                }
            }
        }
    }
}
