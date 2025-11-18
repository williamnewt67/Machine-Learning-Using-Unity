using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

public class RandomAgent : Agent
{
    [SerializeField] private Transform targettranform;
    [SerializeField] private Material winMaterial;
    [SerializeField] private Material loseMaterial;
    [SerializeField] private MeshRenderer FloorMeshRenderer;

    public override void OnEpisodeBegin()
    {
        //resets the agent position and the goal position at the start of every episode
        //transform.localPosition = Vector3.one;
        transform.localPosition = new Vector3(Random.Range(+6f, -1f), 1, Random.Range(-4f, +5f));
        targettranform.localPosition = new Vector3(Random.Range(-3f, -6f), 1, Random.Range(-4f, +5f));
    }
    public override void CollectObservations(VectorSensor sensor)
    {
        //observations for the agent and the goals position
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(targettranform.localPosition);
    }
    public override void OnActionReceived(ActionBuffers actions)
    {

           
        float moveX = actions.ContinuousActions[0]; //gives us values for the movex of the agent
        float moveZ = actions.ContinuousActions[1]; //gives us values for the movez of the agent
        float moveSpeed = 1f;

        float noiseScale = 1f; 
        float randomMoveX = moveX + Random.Range(-noiseScale, noiseScale);
        float randomMoveZ = moveZ + Random.Range(-noiseScale, noiseScale);

        transform.localPosition += new Vector3(randomMoveX, 0, randomMoveZ) * Time.deltaTime * moveSpeed; //calculates movement based on the recieved movement and speed

        
    }
    public override void Heuristic(in ActionBuffers actionsOut)
    {
       ActionSegment<float> continuousActions = actionsOut.ContinuousActions;
       continuousActions[0] = Input.GetAxisRaw("Horizontal");
       continuousActions[1] = Input.GetAxisRaw("Vertical");

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Goal>(out Goal goal))  //all of the diffirent win states and loose states are defined by a colour for easier visualization
        {
            SetReward(1f); 
            FloorMeshRenderer.material = winMaterial;   // +1 score if the agent hits the goal
            EndEpisode();
        }
        if (other.TryGetComponent<Wall>(out Wall wall))
        {
            SetReward(-1f);
            FloorMeshRenderer.material = loseMaterial;  //-1 score if the agent hits the walls 
            EndEpisode();
        }
        if (other.TryGetComponent<Seeker>(out Seeker seeker))
                   
        {
            SetReward(-1f);
            FloorMeshRenderer.material = loseMaterial;  //-1 score if the seeker hits the agent
            EndEpisode();
        }


    }
}
