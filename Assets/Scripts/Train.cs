using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Train : MonoBehaviour
{
    [SerializeField] private Transform trainStopPoint;
    [SerializeField] private float trainSpeed = 0.1f;
    [SerializeField] private float slowDownDistance;
    [SerializeField] private float slowDownSpeed;
    [SerializeField] private AudioClip trainWhistle;
    private float originalTrainSpeed;
    private bool playWishtle = true;
    private AudioSource audioSource;

    private void Awake()
    {
        originalTrainSpeed = trainSpeed;
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        MoveTrain();
    }
    
    private void MoveTrain()
    {
        var targetPosition = new Vector3(transform.position.x, transform.position.y, trainStopPoint.position.z);
        float distanceToTarget = Vector3.Distance(transform.position, targetPosition);

        if (distanceToTarget <= slowDownDistance && playWishtle)
        {
            AudioManager.Instance.Play3DSFX(trainWhistle, transform.position, 7.5f, 68.6f);
            audioSource.Stop();
            playWishtle = false;
        }

        // Calculate the ratio of the current distance to the slow-down distance
        float slowDownRatio = Mathf.Clamp01(distanceToTarget / slowDownDistance);

        // Use Lerp to gradually change the train speed
        trainSpeed = Mathf.Lerp(slowDownSpeed, originalTrainSpeed, slowDownRatio);

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, trainSpeed * Time.deltaTime);
    }
}
