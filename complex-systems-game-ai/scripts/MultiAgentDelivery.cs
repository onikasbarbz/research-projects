using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class ParcelData
{
    public GameObject parcelPrefab;
}

public class MultiAgentDelivery : MonoBehaviour
{
    [Header("Route")]
    public GameObject start;
    public GameObject goal;

    private GameObject lastReachedWaypoint;
    private int currentTargetIndex = 0;

    [Header("Parcels")]
    public List<ParcelData> parcels;
    private int parcelsDelivered;
    private int totalParcels;

    [Header("Movement")]
    public float baseMaxSpeed = 10f;
    public float rotationSpeed = 5f;
    private float currentMaxSpeed;
    private float currentSpeed = 0f;

    private bool isMoving = false;
    private bool simFinished = false;

    [Header("Collision Avoidance")]
    public float detectionDistance = 7.5f;
    public float agentRadius = 1.2f; 
    public float sideStepStrength = 3f; 
    public float sideStepDistance = 2.5f;
    public float yieldSideSpeed = 6f;
    public float clearanceDistance = 4.5f;
    public float yieldTimeout = 3f;
    public float collisionMessageDuration = 4f;

    [Header("Safety Zone")]
    public float cautionRadius = 5f;
    public float stopRadius = 2f;
    public float minCautionSpeedFactor = 0.3f;

    [Header("Timing")]
    public float waitAtGoalTime = 3f;

    [Header("UI")]
    public string agentName = "Agent"; 
    public TextMeshProUGUI agentNameText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI distanceText;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI parcelText;
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI collisionText;

    private AStarManager aStarManager = new AStarManager();
    private List<GameObject> waypoints = new List<GameObject>();
    private List<Connection> path = new List<Connection>();

    private float elapsedTime = 0f;
    private float totalDistanceTravelled = 0f;
    private Vector3 lastFramePosition;

    private string collisionInfo = "None";
    private bool isYielding = false;
    private float yieldTimer = 0f; 
    private Vector3 yieldOffset;
    private MultiAgentDelivery yieldingToAgent;
    private Coroutine collisionTextCoroutine;
    private VehicleDelivery vehicleDelivery;

    void Start()
    {
        if (agentName == "Agent") agentName = gameObject.name;
        
        totalParcels = parcels.Count;
        parcelsDelivered = totalParcels; 
        ApplyCompoundingPenalty();
        vehicleDelivery = GetComponent<VehicleDelivery>();
        BuildGraph();
        lastReachedWaypoint = start;
        CalculatePathTo(goal);
        lastFramePosition = transform.position;
        UpdateStatus("Delivering"); 
        StartCoroutine(StartAfterDelay(0.5f));
    }

    void Update()
    {
        if (simFinished) return;
        elapsedTime += Time.deltaTime;

        float frameDistance = Vector3.Distance(transform.position, lastFramePosition);
        totalDistanceTravelled += frameDistance;
        lastFramePosition = transform.position;

        // FIX: Only apply separation if NOT yielding to stop the jitter glitch
        if (!isYielding) ApplySeparation();
        
        DetectIncomingAgent();

        if (HandleYielding())
        {
            UpdateAgentUI();
            return;
        }

        HandleSafetyZoneSpeed();
        if (isMoving) MoveAlongPath();
        UpdateAgentUI();
    }

    void ApplySeparation()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, agentRadius);
        foreach (Collider col in nearby)
        {
            if (col.CompareTag("Agent") && col.gameObject != gameObject)
            {
                Vector3 pushDir = transform.position - col.transform.position;
                pushDir.y = 0f;
                float dist = pushDir.magnitude;
                if (dist < 0.01f) continue;
                float force = (agentRadius - dist) / agentRadius;
                transform.position += pushDir.normalized * force * sideStepStrength * Time.deltaTime;
            }
        }
    }

    void HandleSafetyZoneSpeed()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, cautionRadius);
        float closestDist = float.MaxValue;
        foreach (Collider col in nearby)
        {
            if (col.CompareTag("Agent") && col.gameObject != gameObject)
            {
                float d = Vector3.Distance(transform.position, col.transform.position);
                if (d < closestDist) closestDist = d;
            }
        }
        ApplyCompoundingPenalty();
        if (closestDist == float.MaxValue) return;
        float t = Mathf.InverseLerp(cautionRadius, stopRadius, closestDist);
        float speedFactor = Mathf.Lerp(1f, minCautionSpeedFactor, t);
        currentMaxSpeed *= speedFactor;
    }

    void ApplyCompoundingPenalty()
    {
        float calculatedSpeed = baseMaxSpeed;
        if (parcelsDelivered > 0)
        {
            for (int i = 0; i < totalParcels; i++) { calculatedSpeed *= 0.90f; }
        }
        currentMaxSpeed = calculatedSpeed;
    }

    void MoveAlongPath()
    {
        if (path == null || currentTargetIndex >= path.Count) return;
        Vector3 target = path[currentTargetIndex].ToNode.transform.position;
        target.y = transform.position.y;
        Vector3 dir = target - transform.position;
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion rot = Quaternion.LookRotation(dir.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, rotationSpeed * Time.deltaTime);
        }
        currentSpeed = Mathf.MoveTowards(currentSpeed, currentMaxSpeed, 15f * Time.deltaTime);
        transform.position += dir.normalized * currentSpeed * Time.deltaTime;
        if (Vector3.Distance(transform.position, target) < 0.8f)
        {
            lastReachedWaypoint = path[currentTargetIndex].ToNode;
            currentTargetIndex++;
            if (currentTargetIndex >= path.Count) OnReachedWaypoint();
        }
    }

    void DetectIncomingAgent()
    {
        if (isYielding) return;
        RaycastHit hit;
        Vector3 origin = transform.position + Vector3.up * 0.5f;

        if (Physics.SphereCast(origin, agentRadius, transform.forward, out hit, detectionDistance))
        {
            if (hit.collider.CompareTag("Agent") && hit.collider.gameObject != gameObject)
            {
                MultiAgentDelivery other = hit.collider.GetComponent<MultiAgentDelivery>();
                if (other != null)
                {
                    bool iShouldYield = false;
                    string reason = "";

                    if (this.currentMaxSpeed < other.currentMaxSpeed - 0.1f)
                    {
                        iShouldYield = true;
                        reason = "(Slower)";
                    }
                    else if (Mathf.Abs(this.currentMaxSpeed - other.currentMaxSpeed) < 0.2f)
                    {
                        if (gameObject.GetInstanceID() > other.gameObject.GetInstanceID())
                        {
                            iShouldYield = true;
                            reason = "(Negotiated)";
                        }
                    }

                    if (iShouldYield)
                    {
                        isYielding = true;
                        yieldingToAgent = other;
                        yieldTimer = 0f;
                        float side = Random.value > 0.5f ? 1f : -1f;
                        yieldOffset = transform.right * side * sideStepDistance;
                        
                        ShowCollisionUI($"{this.agentName} {reason} avoids {other.agentName}");
                        UpdateStatus("Collaborating");
                    }
                }
            }
        }
    }

    bool HandleYielding()
    {
        if (!isYielding) return false;
        yieldTimer += Time.deltaTime;
        
        currentSpeed = Mathf.MoveTowards(currentSpeed, currentMaxSpeed * 0.5f, 10f * Time.deltaTime);
        
        // Use MoveTowards for the sidestep to keep it smooth without changing rotation logic
        transform.position = Vector3.MoveTowards(transform.position, transform.position + yieldOffset, yieldSideSpeed * Time.deltaTime);
        
        if (yieldingToAgent == null || Vector3.Distance(transform.position, yieldingToAgent.transform.position) > clearanceDistance || yieldTimer > yieldTimeout)
        {
            isYielding = false;
            yieldingToAgent = null;
            UpdateStatus(parcelsDelivered > 0 ? "Delivering" : "Returning");
        }
        return true;
    }

    IEnumerator DeliverParcels()
    {
        if (vehicleDelivery != null) vehicleDelivery.DeliverNow();
        yield return new WaitForSeconds(waitAtGoalTime);
        parcelsDelivered = 0;
        CalculatePathTo(start);
        isMoving = true;
    }

    void CalculatePathTo(GameObject target) { if (target != null) path = aStarManager.PathfindAStar(lastReachedWaypoint, target); currentTargetIndex = 0; }
    void UpdateStatus(string msg) { if (statusText != null) statusText.text = "Status: " + msg; }
    void ShowCollisionUI(string info) { collisionInfo = info; if (collisionTextCoroutine != null) StopCoroutine(collisionTextCoroutine); collisionTextCoroutine = StartCoroutine(ClearUI(collisionMessageDuration)); }
    IEnumerator ClearUI(float d) { yield return new WaitForSeconds(d); collisionInfo = "None"; }
    IEnumerator StartAfterDelay(float d) { yield return new WaitForSeconds(d); isMoving = true; }

    void UpdateAgentUI()
    {
        if (agentNameText) agentNameText.text = "Agent: " + agentName;
        if (timeText) timeText.text = "Time: " + elapsedTime.ToString("F1") + " s";
        if (distanceText) distanceText.text = "Distance: " + totalDistanceTravelled.ToString("F1") + " m";
        if (speedText) speedText.text = "Speed: " + currentSpeed.ToString("F1") + " m/s";
        if (parcelText) parcelText.text = "Parcels: " + parcelsDelivered + " / " + totalParcels;
        if (collisionText) collisionText.text = "Collision: " + collisionInfo;
    }

    void OnReachedWaypoint()
    {
        if (lastReachedWaypoint == goal && parcelsDelivered > 0)
        {
            isMoving = false;
            StartCoroutine(DeliverParcels());
        }
        else if (lastReachedWaypoint == start && parcelsDelivered == 0)
        {
            isMoving = false;
            simFinished = true;
            UpdateStatus("Finished");
        }
    }

    void BuildGraph()
    {
        foreach (GameObject wp in GameObject.FindGameObjectsWithTag("Waypoint"))
        {
            var m = wp.GetComponent<VisGraphWaypointManager>();
            if (m != null) waypoints.Add(wp);
        }
        foreach (GameObject wp in waypoints)
        {
            var m = wp.GetComponent<VisGraphWaypointManager>();
            foreach (var c in m.Connections)
                aStarManager.AddConnection(new Connection { FromNode = wp, ToNode = c.ToNode });
        }
    }
}