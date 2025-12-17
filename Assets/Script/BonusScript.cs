using UnityEngine;
using System;

public class BonusScript : MonoBehaviour {
	
	//==================
	// DEFINE FUNCTIONS
    //==================
	private void Start() {
		
		System.Random rand = new System.Random();
		int shouldCoinSpawn = rand.Next(100);
		if (shouldCoinSpawn <= 50) { Destroy(gameObject); }
		else {}
		
	}//End of Function
	
	private void OnTriggerEnter(Collider other) {
		
		if (other.name == "PlayerObject") {
			
			// Add 1 to points
			other.GetComponent<PlayerScore>().score++;
			Destroy(gameObject);
			
		}//End of If-Statement
		
	}//End of Function
	
}//End of Class