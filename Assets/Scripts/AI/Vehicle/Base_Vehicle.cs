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
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float fakeDestroySpeed = -10f;
    [SerializeField] private float retreatSpeed = 4f;

    [Header("Vehicle State Settings")]
    private VehicleState currentVehicleState;
    [SerializeField] private VehicleState initialVehicleState = VehicleState.Reaching;

    [SerializeField] private Transform[] raidersPositions;
    [SerializeField] private GameObject[] raidersPrefabs;

    [SerializeField] private Vector2 targetPosition;

    private void Start()
    {
        InitVehicle(targetPosition, initialVehicleState);
    }
    public void InitVehicle(Vector2 targetPosition, VehicleState initialState)
    {
        this.targetPosition = targetPosition;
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
        Debug.Log($"Current Vehicle State: {currentVehicleState}");

        if (transform.position == (Vector3)targetPosition && currentVehicleState == VehicleState.Reaching)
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
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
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
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(-20f, 0f), fakeDestroySpeed * Time.deltaTime);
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
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(-10f, -10f), retreatSpeed * Time.deltaTime);
    }
}
