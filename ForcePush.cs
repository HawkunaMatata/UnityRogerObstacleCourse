using UnityEngine;

public class ForcePush : MonoBehaviour
{
    [SerializeField] SphereCollider sphereCollider;
    [SerializeField] float timeToLive = 1f;
    private float timeLived;
    [SerializeField] float expandRate = 5f;
    Rigidbody rbOther;
    [SerializeField] Transform sphereMesh;

    // Update is called once per frame
    void Update()
    {
        //handles the force push lifetime
        timeLived++;
        if (timeToLive < timeLived) Destroy(gameObject);
        //Quickly expands the sphere collider and the mesh to make it look like a burst.
        sphereCollider.radius += expandRate;
        sphereMesh.localScale = new Vector3(sphereMesh.localScale.x + expandRate, sphereMesh.localScale.y + expandRate, sphereMesh.localScale.z + expandRate);
    }

    //If it detects a 'ball' or 'hit' tag, applies a force to repulse them.
    private void OnTriggerEnter(Collider other)
    {
        Rigidbody rbOther = other.attachedRigidbody;
        if (other.gameObject.CompareTag("Ball") || other.gameObject.CompareTag("Hit"))
        {
            Vector3 forceVector = new Vector3(transform.position.x - other.transform.position.x, transform.position.y - other.transform.position.y, transform.position.z - other.transform.position.z);
            rbOther.AddForce(forceVector * -1000, ForceMode.Force);
        }
    }
}
