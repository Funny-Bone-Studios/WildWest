using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Train : MonoBehaviour
{
    [SerializeField] private Transform stationStopPoint;
    [SerializeField] private Transform exitStopPoint;
    [SerializeField] private float trainSpeed = 0.1f;
    [SerializeField] private float slowDownDistance;
    [SerializeField] private float slowDownSpeed;
    [SerializeField] private float brakeDistance;
    [SerializeField] private AudioClip trainWhistle;
    [SerializeField] private AudioClip trainBrake;
    [SerializeField] private AudioClip trainChug;
    
    
    private float originalTrainSpeed;
    private bool playWishtle = true;
    private bool playBrake = true;
    private AudioSource audioSource;
    private Transform targetDestination;
    private Vector3 spawnPoint;
    private bool moveTrain = false;
    
    private enum TrainState
    {
        AtSpawn,
        MovingToStation,
        AtStation,
        MovingToExit,
        AtExit,
    }

    private TrainState currentState;

    private void Awake()
    {
        originalTrainSpeed = trainSpeed;
        audioSource = GetComponent<AudioSource>();
        targetDestination = stationStopPoint;
        spawnPoint = transform.position;
        currentState = TrainState.AtSpawn;
        GameEvents.OnNextWave.AddListener(NextWave);
    }


    private void Update()
    {
        MoveTrain();
    }
    
    private void NextWave()
    {
        switch (currentState)
        {
            case TrainState.AtSpawn:
                currentState = TrainState.MovingToStation;
                targetDestination = stationStopPoint;
                playWishtle = true;
                playBrake = true;
                audioSource.clip = trainChug;
                audioSource.volume = 1;
                audioSource.time = 0;
                audioSource.Play();
                break;
            case TrainState.AtStation:
                currentState = TrainState.MovingToExit;
                targetDestination = exitStopPoint;
                audioSource.clip = trainChug;
                audioSource.volume = 1;
                audioSource.time = 0;
                audioSource.Play();
                break;
            case TrainState.AtExit:
                currentState = TrainState.AtSpawn;
                transform.position = spawnPoint; // reset the train's position to the spawn point
                targetDestination = stationStopPoint;
                break;
        }
        moveTrain = true;
    }
    
    private void MoveTrain()
    {
        if (!moveTrain) return;

        var targetPosition = new Vector3(transform.position.x, transform.position.y, targetDestination.position.z);
        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

        if (distanceToTarget <= slowDownDistance && playWishtle)
        {
            AudioManager.Instance.Play3DSFX(trainWhistle, transform.position, 24, 67.7f);
            audioSource.Stop();
            playWishtle = false;
        }

        if (distanceToTarget < brakeDistance && playBrake)
        {
            AudioManager.Instance.Play3DSFX(trainBrake, transform.position, 24, 67.7f);
            playBrake = false;
        }

        if (distanceToTarget < brakeDistance)
        {
            audioSource.volume = Mathf.Lerp(audioSource.volume, 0, Time.deltaTime * 2);
        }

        if (distanceToTarget <= 0)
        {
            moveTrain = false;
            switch (currentState)
            {
                case TrainState.MovingToStation:
                    currentState = TrainState.AtStation;
                    break;
                case TrainState.MovingToExit:
                    currentState = TrainState.AtExit;
                    break;
            }
        }

        // Calculate the ratio of the current distance to the slow-down distance
        float slowDownRatio = Mathf.Clamp01(distanceToTarget / slowDownDistance);

        // Use Lerp to gradually change the train speed
        trainSpeed = Mathf.Lerp(slowDownSpeed, originalTrainSpeed, slowDownRatio);

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, trainSpeed * Time.deltaTime);
    }
}
