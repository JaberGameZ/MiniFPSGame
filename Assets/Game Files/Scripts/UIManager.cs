using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI ammoText;
    public Gun currentGun;
    public Player player;
    public GameObject GunHolder;
    public GameManager manager;

    void Start()
    {
        // Assign currentGun only if it's not null and available in the GunHolder
        AssignCurrentGun();
        UpdateAmmoUI();

        if (manager != null)
        {
            manager.ResetZombieProperties();
        }

        Time.timeScale = 1.0f;
    }

    private void Update()
    {
        // Reassign currentGun only if necessary, like if player can switch guns
        if (currentGun == null || player.CanGrabGun)
        {
            AssignCurrentGun();
            if (currentGun == null)
            {
                TurnAmmoZero();
            }
            else
            {
                UpdateAmmoUI();
            }
        }
    }

    void AssignCurrentGun()
    {
        if (GunHolder != null)
        {
            currentGun = GunHolder.GetComponentInChildren<Gun>();
            if (currentGun == null)
            {
                Debug.LogWarning("No Gun component found in GunHolder's children.");
            }
        }
        else
        {
            Debug.LogError("GunHolder is not assigned in the UIManager.");
        }
    }

    public void UpdateAmmoUI()
    {
        if (currentGun != null)
        {
            Debug.Log("Update Ammo");
            ammoText.text = "Ammo: " + currentGun.CurrentAmmo + " / " + currentGun.AmmoInThePack;
        }
        else
        {
            TurnAmmoZero();
        }
    }

    public void Replay()
    {
        int CurrentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(CurrentIndex);
    }

    public void Map1()
    {
        SceneManager.LoadScene("Map1");
    }

    public void Map2()
    {
        SceneManager.LoadScene("Map2");
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void Play()
    {
        SceneManager.LoadScene("Maps");
    }

    public void Quit()
    {
        Application.Quit();
    }

    void TurnAmmoZero()
    {
        ammoText.text = "Ammo: 0";
    }
}
