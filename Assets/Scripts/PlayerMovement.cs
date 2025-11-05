using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Transform orientation;
    public GameObject player;
    float horizontalInput;
    float verticalInput;
    float moveSpeed = 20f;
    float jumpHeight = 7.5f;
    Rigidbody rb;
    bool isGrounded;
    public LayerMask groundMask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponentInChildren<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        isGrounded = Physics.Raycast(player.transform.position, Vector3.down, 1, groundMask);

        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpHeight, ForceMode.Impulse);
            isGrounded = false;
        }
        //transform.position = rb.transform.position;
    }

    private void FixedUpdate()
    {
        if (player == null) return;

        Vector3 direction = verticalInput * orientation.forward + horizontalInput * orientation.right;
        rb.AddForce(direction * moveSpeed);
    }

}
