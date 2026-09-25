using System.Collections.Generic;
using UnityEngine;

public class TrainController : MonoBehaviour
{
    [Header("Train")]
    [SerializeField] private GameObject trainPrefab;
    [SerializeField] private GameObject[] wagonPrefabs;

    [Header("Enemy Spawner")]
    [SerializeField] private EnemySpawner[] enemySpawners;
    [SerializeField] private float spawnPadding = 5f;

    private readonly List<TrainPiece> trainPieces = new();

    private TrainPiece lastTrainPiece;

    private void Start()
    {
        LoadTrain(wagonPrefabs);
    }

    private void LoadTrain(GameObject[] wagons)
    {
        // Spawn locomotive
        GameObject trainObject = Instantiate(
            trainPrefab,
            transform.position,
            Quaternion.identity
        );

        lastTrainPiece = trainObject.GetComponent<TrainPiece>();

        if (lastTrainPiece == null)
        {
            Debug.LogError("Train prefab is missing a TrainPiece component.");
            return;
        }

        trainPieces.Add(lastTrainPiece);

        // Add wagons
        if (wagons != null && wagons.Length > 0)
        {
            foreach (GameObject wagon in wagons)
            {
                AddWagon(wagon);
            }
        }

        // Update enemy spawning area
        UpdateEnemySpawner();
    }

    private void AddWagon(GameObject wagonPrefab)
    {
        if (wagonPrefab == null)
            return;

        // Create wagon
        GameObject wagonObject = Instantiate(
            wagonPrefab,
            Vector3.zero,
            Quaternion.identity
        );

        TrainPiece wagonPiece = wagonObject.GetComponent<TrainPiece>();

        if (wagonPiece == null)
        {
            Debug.LogError(
                $"Wagon prefab '{wagonPrefab.name}' is missing a TrainPiece component."
            );

            Destroy(wagonObject);
            return;
        }

        // Connect wagon to previous train piece
        ConnectPieces(lastTrainPiece, wagonPiece);

        // This wagon is now the last piece
        lastTrainPiece = wagonPiece;

        // Add it to the train
        trainPieces.Add(wagonPiece);
    }

    private void ConnectPieces(
        TrainPiece previousPiece,
        TrainPiece newPiece)
    {
        Transform previousConnection =
            previousPiece.RearConnection;

        Transform newConnection =
            newPiece.FrontConnection;

        // Move the new piece so its front connection
        // exactly matches the previous piece's rear connection.
        Vector3 offset =
            previousConnection.position -
            newConnection.position;

        newPiece.transform.position += offset;
    }

    private float CalculateTrainLength()
    {
        if (trainPieces.Count == 0)
            return 0f;

        Transform firstConnection =
            trainPieces[0].FrontConnection;

        Transform lastConnection =
            trainPieces[^1].RearConnection;

        return Vector3.Distance(
            firstConnection.position,
            lastConnection.position
        );
    }

    private void UpdateEnemySpawner()
    {
        if (enemySpawners == null)
            return;

        float trainLength = CalculateTrainLength();

        // Move spawner to the left as the train gets longer.
        foreach (EnemySpawner enemySpawner in enemySpawners)
        {
            enemySpawner.transform.position =
                enemySpawner.transform.position +
                Vector3.left * (trainLength/2  + spawnPadding);

            // Make the spawn area wider as the train gets longer.
            enemySpawner.SetSpawnWidth(trainLength + spawnPadding * 2f);
            
        }
    }
}