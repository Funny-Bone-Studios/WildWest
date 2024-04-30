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

    private void Awake()
    {
        originalTrainSpeed = trainSpeed;
        audioSource = GetComponent<AudioSource>();
        targetDestination = stationStopPoint;
        spawnPoint = transform.position;
        GameEvents.OnNextWave.AddListener(StartTrain);
    }

    private void Update()
    {
        MoveTrain();
    }
    
    public void StartTrain()
    {
        targetDestination = stationStopPoint;
        transform.position = spawnPoint;
        playWishtle = true;
        playBrake = true;
        audioSource.Stop();
        audioSource.time = 0;
        audioSource.Play();
        moveTrain = true;
    }
    
    private void MoveTrain()
    {
        if (!moveTrain) return;
        
        
        var targetPosition = new Vector3(transform.position.x, transform.position.y, targetDestination.position.z);
        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

        if (distanceToTarget <= slowDownDistance && playWishtle)
        {
            AudioManager.Instance.Play3DSFX(trainWhistle, transform.position, 63.34f, 100);
            audioSource.Stop();
            playWishtle = false;
        }

        if (distanceToTarget < brakeDistance && playBrake)
        {
            AudioManager.Instance.Play3DSFX(trainBrake, transform.position, 63.34f, 100);
            playBrake = false;
        }

        if (distanceToTarget < brakeDistance)
        {
            //audioSource.volume = Mathf.Lerp(audioSource.volume, 0, Time.deltaTime * 2);
        }

        if (distanceToTarget <= 0)
        {
            StartCoroutine(TrainExitDelay());
        }

        // Calculate the ratio of the current distance to the slow-down distance
        float slowDownRatio = Mathf.Clamp01(distanceToTarget / slowDownDistance);

        // Use Lerp to gradually change the train speed
        trainSpeed = Mathf.Lerp(slowDownSpeed, originalTrainSpeed, slowDownRatio);

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, trainSpeed * Time.deltaTime);
    }

    IEnumerator TrainExitDelay()
    {
        yield return new WaitForSeconds(5f);
        audioSource.Stop();
        audioSource.volume = 1;
        audioSource.time = 0;
        audioSource.loop = true;
        double scheduledTime = AudioSettings.dspTime + 0.01; // Schedule to start in 0.1 seconds
        audioSource.PlayScheduled(scheduledTime);
        targetDestination = exitStopPoint;
        
        // Wait for the train to reach the exit point
        yield return new WaitUntil(() => Vector3.Distance(transform.position, targetDestination.position) <= 0);

        // Reset the train's position and target destination
        transform.position = spawnPoint;
        targetDestination = stationStopPoint;

        // Reset the flags so the sounds can play again
        playWishtle = true;
        playBrake = true;
        
        moveTrain = false;
    }
}
