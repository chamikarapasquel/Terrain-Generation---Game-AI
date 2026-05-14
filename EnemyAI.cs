using UnityEngine;
using UnityEngine.AI;
using TMPro;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState { Patrol, Search, Chase, Attack, Retreat }
    public EnemyState currentState;

    [Header("References")]
    public Transform player;
    public NavMeshAgent agent;
    public TMP_Text label;
    public Transform shootPoint;
    public GameObject bulletPrefab;

    [Header("Stats")]
    public int HP = 100;
    public float viewDistance = 25f;
    public float attackDistance = 10f;
    public float retreatHealth = 30f;
    public float retreatDistance = 15f;

    private EnemyHealth enemyHealth;

    [Header("Patrol")]
    public Transform[] patrolPoints;
    int patrolIndex = 0;

    [Header("Attack Settings")]
    public float fireRate = 2f;
    float nextShot = 0f;

    float searchTimer = 0f;
    float retreatTimer = 0f;
    Vector3 retreatTarget;

    void Start()
    {
        currentState = EnemyState.Patrol;
        enemyHealth = GetComponent<EnemyHealth>();
        agent = GetComponent<NavMeshAgent>();

        FixAgentPlacement();
    }

    void Update()
    {
        if (!AgentReady()) return;

        UpdateLabel();

        switch (currentState)
        {
            case EnemyState.Patrol:  Patrol();  break;
            case EnemyState.Search:  Search();  break;
            case EnemyState.Chase:   Chase();   break;
            case EnemyState.Attack:  Attack();  break;
            case EnemyState.Retreat: Retreat(); break;
        }
    }


    void FixAgentPlacement()
    {
        // Snap to NavMesh automatically on start
        if (!agent.isOnNavMesh)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(transform.position, out hit, 3f, NavMesh.AllAreas))
            {
                agent.Warp(hit.position);
            }
        }
    }

    bool AgentReady()
    {
        return agent != null && agent.isOnNavMesh;
    }

    bool SafeSetDestination(Vector3 target)
    {
        if (!AgentReady()) return false;

        if (agent.pathPending) return false;

        NavMeshPath path = new NavMeshPath();
        if (agent.CalculatePath(target, path) && path.status == NavMeshPathStatus.PathComplete)
        {
            agent.SetDestination(target);
            return true;
        }

        return false;
    }


    /* =========================================================
     *                    STATES
     * ========================================================= */

    void Patrol()
    {
        searchTimer = 0f;

        if (patrolPoints.Length == 0) return;

        agent.speed = 8f;

        SafeSetDestination(patrolPoints[patrolIndex].position);

        if (Vector3.Distance(transform.position, patrolPoints[patrolIndex].position) < 2f)
        {
            patrolIndex = Random.Range(0, patrolPoints.Length);
        }

        if (PlayerVisible())
            currentState = EnemyState.Chase;
    }


    void Search()
    {
        SafeSetDestination(transform.position);
        transform.Rotate(Vector3.up * 40f * Time.deltaTime);

        if (PlayerVisible())
        {
            searchTimer = 0f;
            currentState = EnemyState.Chase;
            return;
        }

        searchTimer += Time.deltaTime;

        if (searchTimer >= 4f)
        {
            searchTimer = 0f;
            currentState = EnemyState.Patrol;
        }
    }


    void Chase()
    {
        searchTimer = 0f;

        if (!PlayerVisible())
        {
            currentState = EnemyState.Search;
            return;
        }

        agent.speed = 8f;
        SafeSetDestination(player.position);

        if (Vector3.Distance(transform.position, player.position) <= attackDistance)
            currentState = EnemyState.Attack;
    }


    void Attack()
    {
        searchTimer = 0f;

        SafeSetDestination(transform.position);
        transform.LookAt(player);

        if (Time.time >= nextShot)
        {
            Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
            nextShot = Time.time + fireRate;
        }

        if (HP <= retreatHealth)
        {
            currentState = EnemyState.Retreat;
            retreatTimer = 0f;
            return;
        }

        if (Vector3.Distance(transform.position, player.position) > attackDistance)
            currentState = EnemyState.Chase;
    }


    void Retreat()
    {
        searchTimer = 0f;

        Vector3 directionAway = (transform.position - player.position).normalized;
        retreatTarget = transform.position + directionAway * retreatDistance;

        agent.speed = 10f;
        SafeSetDestination(retreatTarget);

        retreatTimer += Time.deltaTime;
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer > 20f || retreatTimer >= 3f)
        {
            retreatTimer = 0f;
            currentState = EnemyState.Search;
        }
    }



    bool PlayerVisible()
    {
        return Vector3.Distance(transform.position, player.position) <= viewDistance;
    }

    public void TakeDamage(int dmg)
    {
        HP -= dmg;
        if (HP <= 0)
        {
            Destroy(gameObject);
            enabled = false;
            return;
        }
    }

    void UpdateLabel()
    {
        if (label != null)
        {
            label.text =
                "ID: Bot1\n" +
                "STATE: " + currentState + "\n" +
                "HP: " + enemyHealth.GetCurrentHealth() + "\n";
        }
    }
}
