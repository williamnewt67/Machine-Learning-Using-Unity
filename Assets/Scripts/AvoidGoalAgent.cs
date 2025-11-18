using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class AvoidGoalAgent : Agent
{
    [SerializeField] private Transform targettranform;
    [SerializeField] private Material winMaterial;
    [SerializeField] private Material loseMaterial;
    [SerializeField] private MeshRenderer FloorMeshRenderer;
    [SerializeField] private Transform Seekerloc;

    public override void OnEpisodeBegin()
    {
        //transform.localPosition = Vector3.one;
        transform.localPosition = new Vector3(Random.Range(+6f, -1f), 1, Random.Range(-4f, +5f));
        targettranform.localPosition = new Vector3(Random.Range(-3f, -6f), 1, Random.Range(-4f, +5f));
    }
    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(targettranform.localPosition);
        sensor.AddObservation(Seekerloc.localPosition);
    }
    public override void OnActionReceived(ActionBuffers actions)
    {
        float moveX = actions.ContinuousActions[0];
        float moveZ = actions.ContinuousActions[1];
        float moveSpeed = 1f;
        transform.localPosition += new Vector3(moveX, 0, moveZ) * Time.deltaTime * moveSpeed;
    }
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        ActionSegment<float> continuousActions = actionsOut.ContinuousActions;
        continuousActions[0] = Input.GetAxisRaw("Horizontal");
        continuousActions[1] = Input.GetAxisRaw("Vertical");

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Goal>(out Goal goal))
        {
            SetReward(1f);
            FloorMeshRenderer.material = winMaterial;
            EndEpisode();
        }
        if (other.TryGetComponent<Wall>(out Wall wall))
        {
            SetReward(-1f);
            FloorMeshRenderer.material = loseMaterial;
            EndEpisode();
        }
        if (other.TryGetComponent<Seeker>(out Seeker seeker))
                   
        {
            SetReward(-1f);
            FloorMeshRenderer.material = loseMaterial;
            EndEpisode();
        }


    }
}
