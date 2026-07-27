using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] GameObject roger;

    //If coin detects p1 or p2, increases score through p1 Scorer script and destroys itself.
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Player2"))
        {
            roger.GetComponent<Scorer>().ScorePlus();
            Destroy(gameObject);
        }
    }   
}
