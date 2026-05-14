using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    Vector3 move;

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        move = new Vector3(h, 0, v).normalized;

        // movement
        transform.position += move * speed * Time.deltaTime;

        // rotation
        if (move != Vector3.zero)
        {
            transform.forward = move;
        }
    }
}
