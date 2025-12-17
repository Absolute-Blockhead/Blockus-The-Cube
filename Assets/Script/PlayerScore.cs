using UnityEngine;

public class PlayerScore : MonoBehaviour {
	
	//=======================
	// INSTANTIATE VARIABLES
	//=======================
	public int score = 0;
	
	
	//==================
	// DEFINE FUNCTIONS
    //==================
	private void OnGUI() {
		
		GUI.Label(new Rect(10, 10, 100, 20), "Score: " + score);
		
	}//End of Function
	
}//End of Class