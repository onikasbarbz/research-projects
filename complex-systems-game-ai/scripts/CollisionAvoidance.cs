using UnityEngine;

public class CollisionAvoidance : MonoBehaviour
{
    [Header("Detection")]
    public LayerMask agentMask;
    public float detectDistance = 12f;
    public float sphereRadius = 1.2f;
    public float stopDistance = 3.5f;

    [Header("Avoidance")]
    public float laneOffset = 1.6f;
    public float offsetLerpSpeed = 6f;
    public float avoidHoldTime = 0.8f;

    [Header("Speed Control")]
    [Range(0f, 1f)] public float slowMultiplier = 0.4f;

    public float SpeedMultiplier { get; private set; } = 1f;
    public Vector3 Offset => currentOffset;

    private float holdTimer;
    private Vector3 currentOffset;
    private CollisionAvoidance currentThreat;

    private Part2AgentInfo info;

    private bool wasAvoiding = false;

    void Start()
    {
        info = GetComponent<Part2AgentInfo>();

        if (agentMask.value == 0)
        {
            int layer = LayerMask.NameToLayer("Agents");
            agentMask = (layer >= 0) ? (1 << layer) : agentMask;
        }
    }

    void Update()
    {
        FindMostDangerousAgent(out CollisionAvoidance danger, out float distance);

        if (danger != null)
        {
            bool iYield = ShouldYieldTo(danger);

            if (iYield)
            {
                SpeedMultiplier = (distance <= stopDistance) ? 0f : slowMultiplier;

                // stable side offset
                Vector3 side = Vector3.Cross(Vector3.up, transform.forward).normalized;
                currentOffset = Vector3.Lerp(
                    currentOffset,
                    side * laneOffset,
                    Time.deltaTime * offsetLerpSpeed
                );

                holdTimer = avoidHoldTime;
                currentThreat = danger;

                // ✅ Don't change status after delivered
                if (info != null && !info.delivered) info.status = "Avoiding";
            }
            else
            {
                SpeedMultiplier = 1f;
                ClearAvoidance();
            }
        }
        else
        {
            SpeedMultiplier = 1f;
            holdTimer -= Time.deltaTime;

            if (holdTimer <= 0f)
                ClearAvoidance();
        }

        // ✅ One-time log when avoidance starts/stops
        bool nowAvoiding = (SpeedMultiplier < 1f || currentOffset.sqrMagnitude > 0.001f);

        if (!wasAvoiding && nowAvoiding && currentThreat != null)
        {
            Part2UIManager.Instance?.Log($"{MyName()} avoided collision with {currentThreat.MyName()}");
        }

        if (wasAvoiding && !nowAvoiding)
        {
            Part2UIManager.Instance?.Log($"{MyName()} cleared collision.");
        }

        wasAvoiding = nowAvoiding;
    }

    void ClearAvoidance()
    {
        currentOffset = Vector3.Lerp(
            currentOffset,
            Vector3.zero,
            Time.deltaTime * offsetLerpSpeed
        );

        currentThreat = null;

        // ✅ Don't override Delivered status
        if (info != null && !info.delivered && info.status == "Avoiding")
            info.status = "In Progress";
    }

    void FindMostDangerousAgent(out CollisionAvoidance danger, out float bestDistance)
    {
        danger = null;
        bestDistance = Mathf.Infinity;

        Vector3 origin = transform.position + Vector3.up * 0.6f;
        Collider[] hits = Physics.OverlapSphere(origin, detectDistance, agentMask);

        foreach (var col in hits)
        {
            if (!col) continue;

            var other = col.GetComponentInParent<CollisionAvoidance>();
            if (!other || other == this) continue;

            Vector3 toOther = other.transform.position - transform.position;

            // front cone
            if (Vector3.Dot(transform.forward, toOther.normalized) < 0.2f)
                continue;

            float d = toOther.magnitude;
            if (d < bestDistance)
            {
                bestDistance = d;
                danger = other;
            }
        }

        if (danger != null)
            Debug.DrawLine(origin, danger.transform.position, Color.red);
    }

    bool ShouldYieldTo(CollisionAvoidance other)
    {
        float mySpeed = info ? info.currentSpeed : 0f;
        float otherSpeed = other.info ? other.info.currentSpeed : 0f;

        // ✅ slower yields to faster
        if (mySpeed < otherSpeed) return true;
        if (mySpeed > otherSpeed) return false;

        // stable tie-break
        return GetInstanceID() > other.GetInstanceID();
    }

    string MyName()
    {
        return (info && !string.IsNullOrEmpty(info.agentName)) ? info.agentName : name;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.6f, detectDistance);
    }
}
