using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

//[RequireComponent(typeof(CharacterController))]

public class FPSinput : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 6.0f;

    public float jumph = 50.0f;

    public float gravity = -9.8f;
    private CharacterController characterController;
    public float verticallift = 0f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        
    }

    // Update is called once per frame
    void Update()
    {
        float deltaX = Input.GetAxis("Horizontal") * speed;
        float deltaZ = Input.GetAxis("Vertical") * speed;
        Vector3 movement = new Vector3(deltaX, 0, deltaZ);
        movement = Vector3.ClampMagnitude(movement, speed);

        if (characterController.isGrounded)
        {
            if(verticallift < -15)
            {
                AkUnitySoundEngine.PostEvent("Landing", gameObject);
            }
            verticallift = 0;
            if (Input.GetAxis("Jump") == 1)
            {
                verticallift = jumph;
                AkUnitySoundEngine.PostEvent("Jumps", gameObject);
            }
        }

        movement.y = verticallift;
        verticallift += (gravity * Time.deltaTime);
        
        movement *= Time.deltaTime;
        movement = transform.TransformDirection(movement);
        characterController.Move(movement);
    }
}
