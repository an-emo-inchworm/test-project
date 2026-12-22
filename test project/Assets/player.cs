using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player : MonoBehaviour
{
    //you can change all these fields in the inspector
    public float speed = 5f;
    public float mouseSensitivity = 2f;
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;
    //positioning for the camera
    public Camera playerCamera;

    private CharacterController controller;
    private float verticalRotation = 0f;
    private float verticalVelocity = 0f;
    //range of clicking
    public float interactRange = 5f;
    private bool isDead = false;

    //boomerang
    public GameObject heldBoomerang;
    public GameObject boomerangPrefab;
    public Transform boomerangHolder;

    //headbobbing speed and amount of bob
    public float bobSpeed = 10f;
    public float bobAmt = 0.05f;
    //time it takes for one haedbob cycle
    private float bobTimer = 0f;
    private Vector3 camPos;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        //die if touched by enemy
        if (hit.collider.GetComponentInParent<enemy>() != null)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        Debug.Log("dead");
    }

    // Start is called before the first frame update
    void Start()
    {
        //camera position
        camPos = playerCamera.transform.localPosition;
        controller = GetComponent<CharacterController>();

        //hides the cursor and makes sure it all stays in one place for optimal first person viewing
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    //^this means every function here is continuously checked, which is why its good for looking for any player input
    void Update()
    { 
        //cant move when crafting or during dialogue exchanges
        if(craftingUI.Instance != null && craftingUI.Instance.isOpen){
            return;
        }
        if (dialogue.Instance != null && dialogue.Instance.isOpen){
            return;
        }
        Move();
        HeadBob();
        Look();  
        //checks for a left click, interact with npcs/crafting tables
        if (Input.GetMouseButtonDown(0))
        {
            Interact();
        }
        //right click to attack (throws the boomerang)
        if(Input.GetMouseButtonDown(1)){
            ThrowBoomerang();
        }
    }

    //movement script
    void Move()
    {
        //x axis movement
        float x = Input.GetAxis("Horizontal");
        //z axis movement
        float z = Input.GetAxis("Vertical");

        //vector youre moving in the the direction of
        Vector3 movement = transform.right * x
                        + transform.forward * z;

        //make sure youre not moving too fast when two directions are clicked (clamps to 1)
        //needed since the player can click a horizontal and vertical button at the same time to move diagonally
        movement = Vector3.ClampMagnitude(movement, 1f);

        //if player is on the ground, make vertical velocity small (it is okay to set this to 0 for now since 
        //the map is a flat surface, but setting vertical velocity to a negative number helps the player stick to the
        //ground better if there are steep slopes to prevent the player from 'flying' up)
        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }
        //if the player presses space and the player is on the ground, jump
        if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        //makes the player go down over time
        verticalVelocity += gravity * Time.deltaTime;
        //move at the speed of the player
        movement *= speed;
        //make sure the player can jump while moving horizontally/vertically
        movement.y = verticalVelocity;
        //moves the player over time
        controller.Move(movement * Time.deltaTime);
    }

    //controlls the players camera movement vertically to simulate bobbing up and down while walking
    public void HeadBob(){
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        //if player is on the ground and is actually moving
        if(controller.isGrounded && (x != 0 || z != 0)){
            bobTimer += Time.deltaTime * bobSpeed;
            //moves the player camera up and down like a sin wave with a cycle taking bobTimer amount of time
            playerCamera.transform.localPosition = new Vector3(camPos.x,camPos.y + Mathf.Sin(bobTimer) * bobAmt,camPos.z);
        } else {
            //if not moving, set time to 0
            bobTimer = 0f;
            //smoothly returns camera back to its original position
            playerCamera.transform.localPosition = Vector3.Lerp(playerCamera.transform.localPosition,camPos,Time.deltaTime * 10f);
        }
    }

    void Look()
    {
        //how much the mouse has moved in each direction
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        //neg rotaion = upwards, positive = downwards
        verticalRotation -= mouseY;
        //make sure you cant look up past 90 degrees or down below -90 degrees
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f);
        //rotate only camera vertically
        playerCamera.transform.localRotation =
            Quaternion.Euler(verticalRotation, 0f, 0f);
        //rotate entire player horizontally. horizontal and vertical rotations are different bc we want
        //entire player as well as camera to rotate horizontally but we dont want to move the player vertically when
        //you look up/down
        transform.Rotate(Vector3.up * mouseX);
    }

    void Interact()
    {
        //regardless of camera/player location, always set the ray to be the center of the screen. this is where crosshair should be
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );
        //stores info about what this raycast hit
        RaycastHit hit;
        //if this raycast actually hit something within interact range
        if (Physics.Raycast(ray, out hit, interactRange))
        {
            //the object that got hit
            IInteractable interactable =
                hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                //interact with this using the interactable intergface
                interactable.Interact();
            }
        }
    }

    void ThrowBoomerang(){
        //dont do anything if no boomerang (if it hasnt come back to you yet)
        if(!heldBoomerang.activeSelf){
            return;
        }
        //creates the thrown boomerang
        GameObject thrown = Instantiate(boomerangPrefab, heldBoomerang.transform.position, heldBoomerang.transform.rotation);
        thrown.GetComponent<Boomerang>().Initialize(heldBoomerang.transform,playerCamera.transform.forward,heldBoomerang);
        //disables the one youre currently holding
        heldBoomerang.SetActive(false);
    }
}