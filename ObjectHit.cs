using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectHit : MonoBehaviour
{
	//Triggers when owning object detects a collision has started
	private void OnCollisionEnter(Collision collision)
	{
		//if the object colliding with the object has the 'Player' tag;
		if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Player2"))
		{
			//Change the object's colour to red
			GetComponent<MeshRenderer>().material.color = Color.red;
			//if the object does not yet have the 'Hit' tag, call the TakeDamage function on the p1 or p2 object.
			if (collision.gameObject.CompareTag("Player"))
			{
				if (gameObject.tag != "Hit") collision.gameObject.GetComponent<Scorer>().TakeDamage();
			}
			else
			{
                if (gameObject.tag != "Hit") collision.gameObject.GetComponent<Player2Scorer>().TakeDamage();
            }
			//Change the object's tag to 'Hit'
			gameObject.tag = "Hit";
		}
	}
}
