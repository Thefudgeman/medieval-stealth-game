using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float jumpHeight = 2.0f;
    [SerializeField] private Transform cameraTransform;

    private Vector3 moveInput;
    private Vector3 velocity;
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        Vector3 moveDir = forward * moveInput.y +  right * moveInput.x;

        if (moveInput != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(moveDir, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 10.0f * Time.deltaTime);
        }



        Vector3 currentVelocity = rb.linearVelocity;

        currentVelocity.x = moveDir.x * speed;
        currentVelocity.z = moveDir.z * speed;

        rb.linearVelocity = currentVelocity;

       // rb.MovePosition(rb.position +moveDir * speed * Time.deltaTime);
        //transform.position += moveDir * speed * Time.deltaTime;
    }

    public bool isGrounded()
    {
        return Physics.Raycast(transform.position, -Vector3.up, capsuleCollider.bounds.extents.y + 0.1f);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if(context.performed && isGrounded())
        {
            rb.AddForce(Vector3.up * 300.0f);
            Debug.Log("Jumping");
        }
    }
}
