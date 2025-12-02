using UnityEngine;

public class AmmoPack : MonoBehaviour
{

    private int ammoAmount = 30; // ammo to give player

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // if tag is player
        {
            other.gameObject.GetComponent<Character>().equippedWeapon.AmmoPickup(ammoAmount); // give ammo to player
            Destroy(gameObject); // destroy ammo pack
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
