using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Bot2AI : MonoBehaviour
{
    public enum State
    {
        Idle,
        Pathfind,
        Move,
        Attack
    }

    public State currentState = State.Idle;

    [Header("Refs")]
    public Transform player;
    public Transform shootPoint;
    public GameObject bulletPrefab;
    public TMP_Text label;

    [Header("Stats")]
    public float detectDistance = 18f;
    public float attackDistance = 12f;
    public float fireRate = 1.2f;
    public float moveSpeed = 10f;

    private EnemyHealth enemyHealth;

    void Start()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    float nextShotTime;
    List<Vector3> path = new List<Vector3>();
    int pathIndex = 0;

    void Update()
    {
        if (player == null || GridManager.Instance == null) return;

        switch (currentState)
        {
            case State.Idle:
                IdleState();
                break;

            case State.Pathfind:
                PathfindState();
                break;

            case State.Move:
                MoveState();
                break;

            case State.Attack:
                AttackState();
                break;
        }

        UpdateLabel();
    }

    // =============================
    // STATE LOGIC
    // =============================

    void IdleState()
    {
        float d = Vector3.Distance(transform.position, player.position);
        if (d <= detectDistance)
        {
            currentState = State.Pathfind;
        }
    }

    void PathfindState()
    {
        path = AStarPath(transform.position, player.position);
        pathIndex = 0;

        if (path.Count > 0)
        {
            currentState = State.Move;
        }
        else
        {
            currentState = State.Idle;
        }
    }

    void MoveState()
    {
        if (pathIndex >= path.Count)
        {
            currentState = State.Pathfind;
            return;
        }

        float d = Vector3.Distance(transform.position, player.position);
        if (d <= attackDistance)
        {
            currentState = State.Attack;
            return;
        }

        Vector3 target = path[pathIndex];
        target.y = transform.position.y;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            moveSpeed * Time.deltaTime
        );

        Vector3 dir = target - transform.position;
        if (dir.sqrMagnitude > 0.0001f)
        {
            transform.forward = dir.normalized;
        }

        if (Vector3.Distance(transform.position, target) < 0.1f)
            pathIndex++;
    }

    void AttackState()
    {
        float d = Vector3.Distance(transform.position, player.position);
        if (d > attackDistance)
        {
            currentState = State.Pathfind;
            return;
        }

        // Look at player
        Vector3 look = player.position - transform.position;
        look.y = 0;
        transform.forward = look.normalized;

        // Shooting
        if (bulletPrefab == null) return;

        if (Time.time >= nextShotTime)
        {
            GameObject b = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
            Bullet bullet = b.GetComponent<Bullet>();
            bullet.targetTag = "Player";       // 🔥 MOST IMPORTANT FIX
            nextShotTime = Time.time + fireRate;
        }
    }

    void UpdateLabel()
    {
        if (label != null)
        {
            label.text =
                "ID: Bot2\n" +
                "STATE: " + currentState + "\n" +
                "HP: " + enemyHealth.GetCurrentHealth() + "\n";
        }
    }

    // == A* PATHFINDING

    class Node
    {
        public int x, y;
        public int gCost;
        public int hCost;
        public int fCost => gCost + hCost;
        public Node parent;

        public Node(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

    List<Vector3> AStarPath(Vector3 startWorld, Vector3 targetWorld)
    {
        GridManager grid = GridManager.Instance;

        grid.WorldToGrid(startWorld, out int sx, out int sy);
        grid.WorldToGrid(targetWorld, out int tx, out int ty);

        var open = new List<Node>();
        var closed = new HashSet<(int, int)>();

        Node start = new Node(sx, sy);
        start.gCost = 0;
        start.hCost = H(sx, sy, tx, ty);

        open.Add(start);

        Node target = null;

        while (open.Count > 0)
        {
            Node c = Lowest(open);
            open.Remove(c);
            closed.Add((c.x, c.y));

            if (c.x == tx && c.y == ty)
            {
                target = c;
                break;
            }

            foreach (Node n in N(c, grid))
            {
                if (closed.Contains((n.x, n.y))) continue;

                int g = c.gCost + 10;
                Node exist = open.Find(o => o.x == n.x && o.y == n.y);

                if (exist == null)
                {
                    n.gCost = g;
                    n.hCost = H(n.x, n.y, tx, ty);
                    n.parent = c;
                    open.Add(n);
                }
                else if (g < exist.gCost)
                {
                    exist.gCost = g;
                    exist.parent = c;
                }
            }
        }

        if (target == null) return new List<Vector3>();

        List<Vector3> p = new List<Vector3>();
        Node w = target;

        while (w != null)
        {
            p.Add(grid.GridToWorld(w.x, w.y));
            w = w.parent;
        }

        p.Reverse();
        return p;
    }

    Node Lowest(List<Node> L)
    {
        Node b = L[0];

        for (int i = 1; i < L.Count; i++)
        {
            if (L[i].fCost < b.fCost ||
                (L[i].fCost == b.fCost && L[i].hCost < b.hCost))
                b = L[i];
        }

        return b;
    }

    List<Node> N(Node n, GridManager g)
    {
        var r = new List<Node>();
        A(n.x + 1, n.y, g, r);
        A(n.x - 1, n.y, g, r);
        A(n.x, n.y + 1, g, r);
        A(n.x, n.y - 1, g, r);
        return r;
    }

    void A(int x, int y, GridManager g, List<Node> r)
    {
        if (g.IsWalkable(x, y))
            r.Add(new Node(x, y));
    }

    int H(int x1, int y1, int x2, int y2)
    {
        return (Mathf.Abs(x1 - x2) + Mathf.Abs(y1 - y2)) * 10;
    }
}
