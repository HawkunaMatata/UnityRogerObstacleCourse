using UnityEngine;

public class Chaser : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] DifficultyManager diffiMan;
    [SerializeField] Rigidbody rigidbody;
    int moveSpeed = 0;
    int randomValue = 0;
    public bool isActivated = false;
    
    void Start()
    {
        //random value to be added to enemy speed for variation
        randomValue = Random.Range(-8, 8);
    }

    void Update()
    {
        //disables chasers after they have scored a hit or if they are not present on level
        if (gameObject.tag != "Hit" && isActivated)
        {
            //sets enemy move speed as determined by active difficulty level
            moveSpeed = diffiMan.activeDiffi.enemyMoveSpeed;
            //updates target with player's location
            Vector3 targetLocation = player.transform.position;
            //determines the force vector to be applied
            Vector3 targetForce = new Vector3(targetLocation.x - transform.position.x, targetLocation.y, targetLocation.z - transform.position.z);
            //applies that force with random value added for variation
            rigidbody.AddForce(targetForce * Time.deltaTime * (moveSpeed + randomValue), ForceMode.Force);
        }
    }
}

