using UnityEngine;

public class BossTriggerPlate : MonoBehaviour
{
    [SerializeField] BossController bossCont;

    //If p1 or p2 step on a plate, reduce the boss' health and destroy the trigger.
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") ||  other.gameObject.CompareTag("Player2"))
        {
            bossCont.ReduceBossHealth();
            Destroy(gameObject);
        }
    }
}
