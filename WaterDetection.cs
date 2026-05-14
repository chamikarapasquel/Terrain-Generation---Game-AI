using UnityEngine;

public class WaterDetection : MonoBehaviour
{
    [Header("Water Detection")]
    [SerializeField] private float waterCheckDistance = 1f;
    [SerializeField] private LayerMask waterLayer;
    [SerializeField] private bool useTagDetection = true;
    
    [Header("Water Behavior")]
    [SerializeField] private bool preventWaterWalking = true;
    [SerializeField] private bool sinkInWater = false;
    [SerializeField] private float sinkSpeed = 2f;
    [SerializeField] private float waterPushBackForce = 5f;
    
    private Rigidbody rb;
    private bool isInWater = false;
    private Vector3 lastSafePosition;
    private float timeSinceLastSafe = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lastSafePosition = transform.position;
    }

    void Update()
    {
        CheckForWater();
        
        if (!isInWater)
        {
            
            timeSinceLastSafe += Time.deltaTime;
            if (timeSinceLastSafe > 0.5f)
            {
                lastSafePosition = transform.position;
                timeSinceLastSafe = 0f;
            }
        }
    }

    void CheckForWater()
    {
        
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, waterCheckDistance + 2f))
        {
            if (useTagDetection && hit.collider.CompareTag("Water"))
            {
                isInWater = true;
                HandleWaterContact(hit);
            }
            else
            {
                isInWater = false;
            }
        }
        else
        {
            isInWater = false;
        }
    }

    void HandleWaterContact(RaycastHit hit)
    {
        if (preventWaterWalking)
        {
            // Push player back to last safe position
            Vector3 pushDirection = (lastSafePosition - transform.position).normalized;
            pushDirection.y = 0; // Keep horizontal
            
            if (rb != null)
            {
                rb.AddForce(pushDirection * waterPushBackForce, ForceMode.Acceleration);
            }
            
            Debug.Log("⚠ Cannot walk on water! Pushing back...");
        }
        
        if (sinkInWater)
        {
            // Make player sink
            if (rb != null)
            {
                rb.AddForce(Vector3.down * sinkSpeed, ForceMode.Acceleration);
            }
        }
    }

    void OnCollisionStay(Collision collision)
    {
        // Additional check when player touches water
        if (collision.gameObject.CompareTag("Water"))
        {
            isInWater = true;
            
            if (preventWaterWalking && rb != null)
            {
                // Stop movement on water
                Vector3 vel = rb.linearVelocity;
                vel.x *= 0.5f; // Slow down horizontal movement
                vel.z *= 0.5f;
                rb.linearVelocity = vel;
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Water"))
        {
            isInWater = false;
        }
    }

    // Visual debugging
    void OnDrawGizmos()
    {
        Gizmos.color = isInWater ? Color.red : Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        // Draw line to last safe position
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, lastSafePosition);
    }
}