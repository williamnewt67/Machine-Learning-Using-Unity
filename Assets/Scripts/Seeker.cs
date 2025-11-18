using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Seeker : MonoBehaviour
{
    public float minSpeed = 1f;
    public float maxSpeed = 5f;
    public Vector2 planeSize = new Vector2(15f, 15f); // Size of the plane in X and Z axes
    public float boundaryPadding = 1f; // Padding to keep the obstacles away from the boundaries

    private Vector3 targetPosition;
    private Vector3 direction;

    void Start()
    {
        MoveToRandomPosition();
    }

    void Update()
    {
        float speed = Random.Range(minSpeed, maxSpeed);
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.localPosition, targetPosition) < 0.1f)
        {
            MoveToRandomPosition();
        }
    }

    private void MoveToRandomPosition()
    {
        float randomX = Random.Range(-planeSize.x / 2f + boundaryPadding, planeSize.x / 2f - boundaryPadding);
        float randomZ = Random.Range(-planeSize.y / 2f + boundaryPadding, planeSize.y / 2f - boundaryPadding);

        targetPosition = new Vector3(randomX, 1f, randomZ);
    }
}

