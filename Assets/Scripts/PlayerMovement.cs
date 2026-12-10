using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour {

    public float speed;
    public float tilt;
    public SimpleTouchPad touchPad;

    private Rigidbody rb;

    // Use this for initialization
    void Start () {
        rb = GetComponent<Rigidbody>();
	}
	
	// Update is called once per frame
	void Update () {
        



	}

    private void FixedUpdate()
    {
        Vector2 keyboardDirection = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );
        Vector2 direction = touchPad != null ? touchPad.GetDirection() : Vector2.zero;
        if (keyboardDirection.sqrMagnitude > 0f)
        {
            direction = Vector2.ClampMagnitude(keyboardDirection, 1f);
        }

        if (gameObject.activeSelf)
        {
            Vector3 movement = new Vector3(direction.x, 0f, direction.y);

            rb.linearVelocity = movement * speed;

            rb.MoveRotation(Quaternion.Euler(0f, 0f, rb.linearVelocity.x * -tilt));

            rb.position = new Vector3(
                Mathf.Clamp(rb.position.x, -GameController.xAxis, GameController.xAxis),
                0f,
                Mathf.Clamp(rb.position.z, -GameController.zAxis, GameController.zAxis)
            );
        }
    }

    
}
