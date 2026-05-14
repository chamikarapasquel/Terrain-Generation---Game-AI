using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float sprintSpeed = 12f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float jumpForce = 5f;
    
    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 0.3f;
    
    [Header("Camera Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0, 5, -8);
    
    private Rigidbody rb;
    private bool isGrounded;
    private Vector3 moveDirection;
    private bool isInitialized = false;

    void Awake()
    {
        
        rb = GetComponent<Rigidbody>();
        
        if (rb == null)
        {
            Debug.LogError("ERROR: Player needs a Rigidbody component!");
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        
        rb.constraints = RigidbodyConstraints.FreezeRotationX | 
                        RigidbodyConstraints.FreezeRotationY | 
                        RigidbodyConstraints.FreezeRotationZ;
    }

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
        
        
        Invoke("Initialize", 1f);
    }
    
    void Initialize()
    {
        isInitialized = true;
        Debug.Log("✓ Player initialized!");
        
        if (cameraTransform != null)
        {
            UpdateCameraPosition();
        }
    }

    void Update()
    {
        if (!isInitialized) return;
        
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        moveDirection = new Vector3(horizontal, 0, vertical).normalized;
        
        CheckGrounded();
        
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
        
        if (cameraTransform != null)
        {
            UpdateCameraPosition();
        }
    }

    void FixedUpdate()
    {
        if (!isInitialized || rb == null) return; 
        
        if (moveDirection.magnitude >= 0.1f)
        {
            float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;
            
            Vector3 move = moveDirection * currentSpeed;
            rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
            
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }

    void Jump()
    {
        if (rb == null) return;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void CheckGrounded()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, groundCheckDistance))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    void UpdateCameraPosition()
    {
        if (cameraTransform == null) return;
        
        Vector3 targetPosition = transform.position + cameraOffset;
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, targetPosition, 5f * Time.deltaTime);
        
        Vector3 lookPosition = transform.position + Vector3.up * 2f;
        Quaternion targetRotation = Quaternion.LookRotation(lookPosition - cameraTransform.position);
        cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, targetRotation, 5f * Time.deltaTime);
    }
}