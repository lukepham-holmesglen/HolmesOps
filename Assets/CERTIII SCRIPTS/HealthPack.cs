using UnityEngine;

public class HealthPack : MonoBehaviour
{

    private int healthAmount = 50; // amount of health the pack restores to the player
 
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // if tag is player
        {
            other.gameObject.GetComponent<Character>().ChangeCurrentHealth(healthAmount); // increase players health
            Destroy(gameObject); // destroy health pack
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
