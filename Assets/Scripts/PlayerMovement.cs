using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        rb.MovePosition(transform.position + movement * speed * Time.deltaTime);
    }

    void Move(Vector3 direction)
    {
        rb.MovePosition(transform.position + direction * speed * Time.deltaTime);
    }

}

