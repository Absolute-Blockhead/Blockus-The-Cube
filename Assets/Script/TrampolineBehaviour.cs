using UnityEngine;

public class TrampolineBehaviour : MonoBehaviour {
	
	//=======================
	// INSTANTIATE VARIABLES
	//=======================
	[Header("Bouciness")]
	public float upwardsForce;
	
	
	//==================
	// DEFINE FUNCTIONS
    //==================
	private void OnTriggerEnter(Collider other) {
		
		if (other.name == "PlayerObject") {
			
			Transform orientation = other.GetComponent<GravitationalMovement>().orientation;
			other.GetComponent<GravitationalMovement>().GetComponent<Rigidbody>().AddForce(orientation.up.normalized * upwardsForce, ForceMode.Impulse); 
			
		}//End of If-Statement
		
	}//End of Function
  
}//End of Class