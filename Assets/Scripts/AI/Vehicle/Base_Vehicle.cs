using System.Collections;
using UnityEngine;

public enum VehicleState
{
    Reaching,
    Moving,
    Retreating,
    Destroyed
}
public class Base_Vehicle : MonoBehaviour
{
    [Header("Vehicle Speed Settings")]
    [SerializeField] private Vector2 moveSpeedRange = new Vector2(2f, 4f);
    private float moveSpeed;
    [SerializeField] private float fakeDestroySpeed = -10f;

    [Header("Vehicle State Settings")]
    private VehicleState currentVehicleState;

    [Header("Vehicle Initialization Settings")]
    [SerializeField] private Vector2 initialMovementDelayRange = new Vector2(0f, 5f);
    
    [Header("Vehicle Retreat Settings")]
    [SerializeField] private float retreatSpeed = 4f;
    [SerializeField] private Vector2 retreatTargetLocation = new Vector2(-5f, -20f);

    [SerializeField] private Transform[] raidersPositions;
    [SerializeField] private GameObject[] raidersPrefabs;

    [SerializeField] private Vector3 localTargetPosition;
    private Vector3 worldTargetPosition;

    private void Start()
    {
        worldTargetPosition = transform.position + localTargetPosition;
        moveSpeed = 0f; // Start with zero speed until the delay is over
        InitVehicle(worldTargetPosition, VehicleState.Reaching);
        StartCoroutine(DelayInitialMovementCoroutine());
    }
    public void InitVehicle(Vector3 targetPosition, VehicleState initialState)
    {
        this.localTargetPosition = targetPosition;
        ChangeState(initialState);
        SpawnRiders();
    }
    private void ChangeState(VehicleState newState)
    {
        if(currentVehicleState != newState)
        {
            OnStateExit();
            currentVehicleState = newState;
            OnStateEnter();
        }
    }
    private void Update()
    {

        if (transform.position == worldTargetPosition && currentVehicleState == VehicleState.Reaching)
        {
            ChangeState(VehicleState.Moving);
        }

        switch (currentVehicleState)
        {
            case VehicleState.Reaching:
                HandleReaching();
                break;
            case VehicleState.Moving:
                HandleMovement();
                break;
            case VehicleState.Retreating:
                HandleRetreat();
                break;
            case VehicleState.Destroyed:
                HandleDestroy();
                
                break;
        }
    }
    private void OnStateEnter()
    {
        switch (currentVehicleState)
        {
            case VehicleState.Reaching:
                OnReachingEnter();
                break;
            case VehicleState.Moving:
                OnMovingEnter();
                break;
            case VehicleState.Retreating:
                OnRetreatingEnter();
                break;
            case VehicleState.Destroyed:
                OnDestroyedEnter();
                

                break;
        }
    }
    private void OnStateExit()
    {
        switch (currentVehicleState)
        {
            case VehicleState.Reaching:
                OnReachingExit();
                break;
            case VehicleState.Moving:
                OnMovingExit();
                break;
            case VehicleState.Retreating:
                OnRetreatingExit();
                break;
            case VehicleState.Destroyed:
                OnDestroyedExit();
                break;
        }
    }


    private void HandleReaching()
    {
        transform.position = Vector3.MoveTowards(transform.position, worldTargetPosition, moveSpeed * Time.deltaTime);
    }
    private void HandleMovement()
    {
        CheckRemainingRiders();
    }
    private void HandleRetreat()
    {
        Retreat();
    }
    public void HandleDestroy()
    {
        // Move the vehicle downwards to simulate destruction
        transform.position = Vector3.MoveTowards(transform.position, new Vector3(-20f, 0f, 0f), fakeDestroySpeed * Time.deltaTime);
    }


    protected virtual void OnReachingEnter()
    {
        // Custom behavior for when the vehicle enters the Reaching state
    }
    protected virtual void OnReachingExit()
    {
        // Custom behavior for when the vehicle exits the Reaching state
    }
    protected virtual void OnMovingEnter()
    {
        TellRidersToAttack();
    }
    protected virtual void OnMovingExit()
    {
        // Custom behavior for when the vehicle exits the Moving state
    }
    protected virtual void OnRetreatingEnter()
    {
        Destroy(gameObject, 5f); // Destroy the vehicle after 5 seconds of retreating
    }
    protected virtual void OnRetreatingExit()
    {
        // Custom behavior for when the vehicle exits the Retreating state
    }
    protected virtual void OnDestroyedEnter()
    {
        // Custom behavior for when the vehicle enters the Destroyed state
    }
    protected virtual void OnDestroyedExit()
    {
        // Custom behavior for when the vehicle exits the Destroyed state
    }


    private void SpawnRiders()
    {
        for (int i = 0; i < raidersPositions.Length; i++)
        {
            if (i < raidersPrefabs.Length)
            {
                Instantiate(raidersPrefabs[i], raidersPositions[i].transform);
            }
        }
    }
    public bool VehicleHasRiders()
    {
        return raidersPositions.Length > 0 && raidersPrefabs.Length > 0;
    }

    private void TellRidersToAttack()
    {
        foreach (Transform riderPosition in raidersPositions)
        {
            if (riderPosition.childCount > 0)
            {
                Base_EnemyBehavior rider = riderPosition.GetChild(0).GetComponent<Base_EnemyBehavior>();
                if (rider != null)
                {
                    rider.StartCombat();
                }
            }
        }
    }

    private void CheckRemainingRiders()
    {
        foreach (Transform riderPosition in raidersPositions)
        {
            if (riderPosition.childCount > 0)
            {
                for (int i = 0; i < riderPosition.childCount; i++)
                {
                    if (riderPosition.GetChild(i).gameObject.activeInHierarchy)
                    {
                        return; // Still have a rider
                    }
                }
            }
        }

        // No active riders remain
        ChangeState(VehicleState.Retreating);
    }
    private void Retreat()
    {
        transform.position = Vector3.MoveTowards(transform.position, new Vector3(retreatTargetLocation.x, retreatTargetLocation.y, transform.position.z), retreatSpeed * Time.deltaTime);
    }

    private IEnumerator DelayInitialMovementCoroutine()
    {
        float delay = Random.Range(initialMovementDelayRange.x, initialMovementDelayRange.y);
        yield return new WaitForSeconds(delay);
        moveSpeed = GetRandomMoveSpeed();
    }
    private float GetRandomMoveSpeed()
    {
        return Random.Range(moveSpeedRange.x, moveSpeedRange.y);
    }
}
