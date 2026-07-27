using UnityEngine;

public class CoopMover : MonoBehaviour
{
    int moveSpeed = 0;
    const float yValue = 0f;
    [SerializeField] DifficultyManager difficultyManager;
    [SerializeField] Rigidbody rigidbody;
    [SerializeField] GameObject forcePush;
    [SerializeField] GameObject rogerHead;
    [SerializeField] float forceTimer = 0f;
    [SerializeField] float forceCooldown = 100f;
    public bool isAlive = true;
    public bool isInAir = false;
    public float jumpCooldown = 20f;
    float jumpTimer = 0f;
    [SerializeField] float jumpValue = 20f;
    Vector3 extraGravity = Physics.gravity;

    void Awake()
    {
        //Finds difficulty manager and gets reference.
        difficultyManager = GameObject.Find("DifficultyManager").GetComponent<DifficultyManager>();
        isAlive = true;
    }

    void Update()
    {
        forceTimer++;
        jumpTimer++;
        //to prevent movement etc when dead
        if (isAlive)
        {
            //reset jump cooldown
            if (jumpCooldown < jumpTimer)
            {
                isInAir = false;
            }
            MovePlayer();
            if (Input.GetKeyDown("right shift") && forceTimer > forceCooldown) ForcePush();
            if (Input.GetKeyDown("right ctrl") && !isInAir) RogerJump();
            LookAt();
            //extra downwards acceleration when in air
            if (isInAir) rigidbody.AddForce(extraGravity, ForceMode.Acceleration);

        }
    }

    void MovePlayer()
    {
        //get movespeed from difficulty manager
        moveSpeed = difficultyManager.activeDiffi.moveSpeed;
        //get x and z values from inputs
        float xValue2 = Input.GetAxis("Vertical") * (moveSpeed * Time.deltaTime);
        float zValue2 = Input.GetAxis("Horizontal") * (moveSpeed * Time.deltaTime);
        //apply force based on received x and z values
        rigidbody.AddForce(xValue2, yValue, zValue2);
    }

    void LookAt()
    {
        //as long as player is moving
        if (rigidbody.linearVelocity.z != 0 || rigidbody.linearVelocity.x != 0)
        {
            //gets a target based on the player's velocity and rotates the model's head to face that direction.
            Vector3 lookTarget = new Vector3(-rigidbody.linearVelocity.z, 0, rigidbody.linearVelocity.x);
            Quaternion lookAtDirection = Quaternion.LookRotation(lookTarget);
            rogerHead.transform.rotation = lookAtDirection;
        }
    }

    void ForcePush()
    {
        //spawns a force push prefab and resets timer to put in cooldown
        Instantiate(forcePush, transform.position, Quaternion.identity);
		forceTimer = 0;
    }

    void RogerJump()
    {
        //applies an upward force and resets the jump cooldown
        isInAir = true;
        rigidbody.AddForce(0, jumpValue, 0, ForceMode.Impulse);
        jumpTimer = 0;
    }
}
