using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseLook : MonoBehaviour
{
    public float sensitivity = 100f;

    public Transform player;
    private float rotation = 0f;

    

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime ;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime ;

        rotation -= mouseY;
        rotation = Mathf.Clamp( rotation, -90f ,90f);
        transform.localRotation = Quaternion.Euler(rotation, 0f, 0f);
        player.Rotate(player.up * mouseX);


    }
  
}
