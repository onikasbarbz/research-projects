using UnityEngine;

public class VehicleDelivery : MonoBehaviour
{
    public GameObject parcelPrefab;
    public Transform dropPoint;

    private bool hasDelivered = false;

    [SerializeField] private float dropHeight = 1.5f;       // Height above vehicle
    [SerializeField] private float sideOffset = 1f;         // Offset to the side of vehicle
    [SerializeField] private float forwardThrowForce = 2f;  // Forward push
    [SerializeField] private float upwardThrowForce = 2f;   // Upward push
    [SerializeField] private float spinForce = 100f;        // Angular rotation

    public void DeliverNow()
    {
        if (hasDelivered) return;

        // Spawn position: above and to the side of the vehicle
        Vector3 spawnPos = dropPoint.position + Vector3.up * dropHeight + transform.right * sideOffset;

        // Instantiate parcel
        GameObject parcel = Instantiate(parcelPrefab, spawnPos, dropPoint.rotation);

        // Add Rigidbody
        Rigidbody rb = parcel.AddComponent<Rigidbody>();

        // Forward + upward velocity to feel like a throw
        Vector3 throwVelocity = transform.forward * forwardThrowForce + Vector3.up * upwardThrowForce;
        rb.velocity = throwVelocity;

        // Add angular velocity for tumbling
        rb.angularVelocity = new Vector3(
            Random.Range(-spinForce, spinForce),
            Random.Range(-spinForce, spinForce),
            Random.Range(-spinForce, spinForce)
        ) * Mathf.Deg2Rad;

        // Ignore collisions with the vehicle
        Collider vehicleCollider = GetComponent<Collider>();
        Collider parcelCollider = parcel.GetComponent<Collider>();
        if (vehicleCollider != null && parcelCollider != null)
        {
            Physics.IgnoreCollision(parcelCollider, vehicleCollider);
        }

        hasDelivered = true;
        Debug.Log("Parcel Thrown!");
    }
}