using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dropper : MonoBehaviour
{
	[SerializeField] DifficultyManager difficultyManager;
	MeshRenderer rendererRef;
	Rigidbody rigid;
	Vector3 downwardForce;

	void Start()
	{
		//Object starts inactive by disabling mesh to hide it and disabling gravity on rigidbody.
		rendererRef = GetComponent<MeshRenderer>();
		rigid = GetComponent<Rigidbody>();

		rendererRef.enabled = false;
		rigid.useGravity = false;

	}

	//Changed from timer to trigger box. When p1 or p2 enters trigger, enables the dropper and gravity. Applies a downward force based on current difficulty.
	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Player2"))
		{
            downwardForce = new Vector3(0, difficultyManager.activeDiffi.downwardForce, 0);
            Debug.Log("Dropping");
            rendererRef.enabled = true;
            rigid.useGravity = true;
			rigid.AddForce(downwardForce, ForceMode.Impulse);
        }
	}
}
