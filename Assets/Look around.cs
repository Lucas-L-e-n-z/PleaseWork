using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Spin : MonoBehaviour {
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public enum RotationAxes
    {

        MouseXandY = 0,
        MouseX= 1,
        MouseY = 2,
    }
    public RotationAxes axes = RotationAxes.MouseXandY;
    public float sensitivityHorizontal = 9.0f;
    public float sensitivityVertical = 9.0f;
    public float minimumVertical = -80.0f;
    public float maximumVertical = 80.0f;
    public float verticalRotation = 0.0f;
    void Start()
    {
        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null)
        {
            body.freezeRotation = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (axes == RotationAxes.MouseX)
        {
            //horixontal rotation
            transform.Rotate(0, Input.GetAxis("Mouse X") * sensitivityHorizontal, 0);
        }
        else if (axes == RotationAxes.MouseY)
        {
            //vertical
            verticalRotation -= Input.GetAxis("Mouse Y") * sensitivityVertical;
            verticalRotation = Mathf.Clamp(verticalRotation, minimumVertical, maximumVertical);
            float horizontalRotation = transform.localEulerAngles.y;
            transform.localEulerAngles = new Vector3(verticalRotation, horizontalRotation, 0);
        }
        else
        {
            //both
            verticalRotation -= Input.GetAxis("Mouse Y") * sensitivityVertical;
            verticalRotation = Mathf.Clamp(verticalRotation, minimumVertical, maximumVertical);

            float delta = Input.GetAxis("Mouse X") * sensitivityHorizontal;
            float horizontalRotation = transform.localEulerAngles.y + delta;
            transform.localEulerAngles = new Vector3(verticalRotation, horizontalRotation, 0);
        }
    }
}