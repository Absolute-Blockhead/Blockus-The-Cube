using UnityEngine;
using UnityEngine.InputSystem;

public class GravitationalMovement : MonoBehaviour {
	
	//=======================
	// INSTANTIATE VARIABLES
	//=======================
	private Rigidbody rigidbody;
	public Transform orientation;
	
	[Header("Custom Gravity")]
	public float gravityForceValue;
	private Vector3 gravityForceDirection;
	private ConstantForce gravity;
	
	[Header("Movement")]
	private bool readyToJump;
	public float forwardSpeed;//Blockus is always moving forwards, this is needed to ensure it moves forward faster than it does sideways.
	public float movementSpeed;
	public float groundDrag;// Drag force to apply on Blockus when grounded, so this doesn't turn into a game about the fastest penguin sliding on ice.
	public float jumpForce;
	public float jumpCooldown;
	public float airMultiplier;
	
	[Header("Ground Check")]
	private bool grounded;
	public float playerHeight;
	public LayerMask whatIsGround;
	
	[Header("Input")]
	private PlayerInput playerInput;
	private InputAction movementAction;
	public KeyCode jumpKey = KeyCode.Space;
	
	
	//==================
	// DEFINE FUNCTIONS
    //==================
	private void Start() {
		
		rigidbody = GetComponent<Rigidbody>();
		//rigidbody.freezeRotation = true;
		
		playerInput = GetComponent<PlayerInput>();
		movementAction = playerInput.actions.FindAction("Move");
		
		gravity = GetComponent<ConstantForce>();
		
		gravityForceDirection = new Vector3(0.0f, gravityForceValue, 0.0f);
		readyToJump = true;
		
	}//End of Function
	
	private void Update() {
		
		grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);
		
		collectInput();
		clampSpeed();
		
		// Apply gravity
		gravity.force = gravityForceDirection;
		
		if (grounded) rigidbody.linearDamping = groundDrag;
		else rigidbody.linearDamping = 0;
		
	}//End of Function
	
	private void FixedUpdate() {
		
		Vector2 directionVector = movementAction.ReadValue<Vector2>();
		
		rigidbody.AddForce(orientation.forward.normalized * forwardSpeed * 10.0f, ForceMode.Force);
		rigidbody.AddForce(new Vector3(directionVector.x, 0.0f, directionVector.y).normalized * movementSpeed * 10.0f, ForceMode.Force);
		
	}//End of Function
	
	// Collects input data from the old input system.
	private void collectInput() {
		
		if (Input.GetKey(jumpKey) && readyToJump && grounded) {
			
			readyToJump = false;
			jump();
			Invoke(nameof(resetJump), jumpCooldown);
			
		}//End of If-Statement
		
	}//End of Function
	
	private void clampSpeed() {
		
		Vector3 flatVelocity = new Vector3(rigidbody.linearVelocity.x, 0.0f, rigidbody.linearVelocity.z);
		
		// Clamp
		if (flatVelocity.magnitude > forwardSpeed) {
			
			Vector3 clampedVelocity = flatVelocity.normalized * forwardSpeed;
			rigidbody.linearVelocity = new Vector3(clampedVelocity.x, rigidbody.linearVelocity.y, clampedVelocity.z);
			
		}//End of If-Statement
		
	}//End of Function
	
	private void jump() {
		
		// Set vertical velocity to zero to ensure the player jumps the same height every time.
		rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, 0.0f, rigidbody.linearVelocity.z);
		rigidbody.AddForce(orientation.up * jumpForce, ForceMode.Impulse);
		
	}//End of Function
	
	private void resetJump() { readyToJump = true; }
	
}//End of Class