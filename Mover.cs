using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mover : MonoBehaviour
{
	int moveSpeed = 0;
	const float yValue = 0f;
    [SerializeField] DifficultyManager difficultyManager;
	[SerializeField] Rigidbody rigidbody;
	[SerializeField] MenuController menuController;
	[SerializeField] GameObject forcePush;
	[SerializeField] GameObject pauseMenu;
	[SerializeField] GameObject rogerHead;
	[SerializeField] float forceTimer = 0f;
	[SerializeField] float forceCooldown = 1000f;
	bool isPauseActive = false;
	public bool isAlive = true;
	public bool isInAir = false;
	public float jumpCooldown = 20f;
	float jumpTimer = 0f;
	[SerializeField] float jumpValue = 20f;
	Vector3 extraGravity = Physics.gravity;
	

    void Start()
	{
		PrintInstructions();
		isAlive = true;
	}

	void Update()
	{
		forceTimer++;
		jumpTimer++;
		//calls MovePlayer every tick
		//3.e - Ensures inputs are detected every tick for quick input response.
		//Good functional place to call it from but possibly expensive, not sure if there is an input-specific function that triggers on detecting input in Unity.
		
		//Allows movement only when isAlive
		if (isAlive)
		{
			//Resets jump cooldown
			if (jumpCooldown < jumpTimer)
			{
				isInAir = false;
				
			}
			MovePlayer();
			//detecting inputs for force repulse on space key, jump on left shift, or menu shenanigans on escape key.
			if (Input.GetKeyDown("space") && forceTimer > forceCooldown) ForcePush();
			if (Input.GetKeyDown("escape") && !isPauseActive) PauseMenu();
			else if (Input.GetKeyDown("escape") && isPauseActive) ClosePauseMenu();
			if (Input.GetKeyDown("left shift") && !isInAir) RogerJump();
			LookAt();
			//Applies a downward acceleration on top of gravity when in air for better descent.
			if (isInAir) rigidbody.AddForce(extraGravity, ForceMode.Acceleration);
        }
    }

	

	void PrintInstructions()
	{
		//prints instructions to console log.
		Debug.Log("Welcome to Two Point Roger!");
		Debug.Log("Use WASD to move Roger to collect the coins and reach the level end.");
		Debug.Log("Try not to hit the obstacles, they'll give Roger a shock!");
		Debug.Log("Left shift will make Roger jump and space will emit a repulse force.");
		Debug.Log("You can enable co-op through the options menu with escape.");
	}

	void MovePlayer()
	{
		//Updates moveSpeed to value contained in active difficulty Scriptable Object
		moveSpeed = difficultyManager.activeDiffi.moveSpeed;
		//gets input values from assigned Inputs and moves the player when a key is down.
		float xValue = Input.GetAxis("Vertical1") * (moveSpeed * Time.deltaTime);
		float zValue = Input.GetAxis("Horizontal1") * (moveSpeed * Time.deltaTime);
		//applies a force instead of translating for smoother movement and no clipping through walls
		rigidbody.AddForce(xValue, yValue, zValue);
    }

	//Changes Roger's facing direction to match velocity
	void LookAt()
	{
		if (rigidbody.linearVelocity.z != 0 || rigidbody.linearVelocity.x != 0)
		{
			Vector3 lookTarget = new Vector3(-rigidbody.linearVelocity.z, 0, rigidbody.linearVelocity.x);
			Quaternion lookAtDirection = Quaternion.LookRotation(lookTarget);
			rogerHead.transform.rotation = lookAtDirection;		
		}
	}

	//Spawns a force repulse around player and resets cooldown
	void ForcePush()
	{
		Instantiate(forcePush, transform.position, Quaternion.identity);
		forceTimer = 0;
	}

	//Pause game and open pause menu
    void PauseMenu()
    {
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
		isPauseActive = true;
    }

	//Close menu or back up in menu
	void ClosePauseMenu()
	{
		if (menuController.isOptionsOpen)
		{
			menuController.CloseOptions();
		}
		else
		{
			menuController.ResumeGame();
			isPauseActive = false;
		}
	}

	//Jumping by applying upward impulse force. Starts jump cooldown.
	void RogerJump()
	{
		Debug.Log("Jumping");
		isInAir = true;
		rigidbody.AddForce(0, jumpValue, 0, ForceMode.Impulse);
		jumpTimer = 0;
	}
}
