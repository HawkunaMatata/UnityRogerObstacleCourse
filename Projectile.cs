using UnityEngine;

public class Projectile : MonoBehaviour
{   
    //When the projectile collides with either p1 or p2, deals damage, otherwise destroys itself. Does not trigger on the boss itself.
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Boss"))
        {
            if (other.gameObject.CompareTag("Player"))
            {
                other.gameObject.GetComponent<Scorer>().TakeDamage();
            }
            else if (other.gameObject.CompareTag("Player2"))
            {
                other.gameObject.GetComponent<Player2Scorer>().TakeDamage();
            }
            Destroy(gameObject);
        }
    }
}
