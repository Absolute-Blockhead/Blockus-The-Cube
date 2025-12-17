using UnityEngine;

public class FinishLineBehaviour : MonoBehaviour {
	
	//=======================
	// INSTANTIATE VARIABLES
	//=======================
	private AudioSource source;
	public AudioClip victoryMusic;
	
	
	//==================
	// DEFINE FUNCTIONS
    //==================
	private void Start() {
		
		source = GetComponent<AudioSource>();
		
	}//End of Function
	
    private void OnTriggerEnter(Collider other) {
		
		if (other.name == "PlayerObject") {
			
			source.PlayOneShot(victoryMusic, 1.0f);
			Time.timeScale = 0;
			
		}//End of If-Statement
		
	}//End of Function
	
}//End of Class