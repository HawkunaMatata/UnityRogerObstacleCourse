using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spinner : MonoBehaviour
{
	[SerializeField] float xAngle = 0f;
	[SerializeField] float yAngle = 0f;
	[SerializeField] float zAngle = 0f;
	[SerializeField] DifficultyManager diffiMan;

	protected void Update()
	{
		//Spins the owning object consistently based on the active difficulty.
		transform.Rotate(xAngle * diffiMan.activeDiffi.rotationSpeed, yAngle * diffiMan.activeDiffi.rotationSpeed, zAngle * diffiMan.activeDiffi.rotationSpeed);
	}
}
