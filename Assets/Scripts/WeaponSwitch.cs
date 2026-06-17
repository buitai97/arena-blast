using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwitch : MonoBehaviour
{
    public GameObject[] weapons;
    private int currentWeapon = 0;

    void Start()
    {
        SetWeapon(currentWeapon);
    }

    void Update()
    {
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            currentWeapon++;

            if (currentWeapon >= weapons.Length)
                currentWeapon = 0;

            SetWeapon(currentWeapon);
        }
    }

    void SetWeapon(int index)
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            weapons[i].SetActive(i == index);
        }
    }
}