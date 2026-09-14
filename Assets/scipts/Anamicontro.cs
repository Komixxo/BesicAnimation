using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class Anamicontro : MonoBehaviour
{
    float speed = 1f;
    Rigidbody rb;
    Animator anim;
    NavMeshAgent agent;
    [SerializeField]
    List<Transform> wayPoints = new List<Transform>();
    [SerializeField]
    float waitTimeAtPoint = 2f;
    bool patrolInloop = true;
    bool isWaiting = false;
    bool movingForward = true;
    private int currentWaypointIndex;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        if (wayPoints == null || wayPoints.Count == 0) return;
        GoToCurrentWaypoint();
    }

    private void Update()
    {
        if (wayPoints.Count == 0 || isWaiting) return;
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            anim.SetTrigger("Stop");
            agent.speed = 0;
            StartCoroutine(WaitAtWaypoint());
        }

    }

    private void GoToCurrentWaypoint()
    {
        if (wayPoints.Count == 0) return;
        agent.SetDestination(wayPoints[currentWaypointIndex].position);
    }

    void SelectNextWayPoint()
    {
        currentWaypointIndex = (currentWaypointIndex + 1) % wayPoints.Count;
    }

    IEnumerator WaitAtWaypoint()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTimeAtPoint);
        SelectNextWayPoint();
        anim.SetTrigger("Walk");
        agent.speed = speed;
        GoToCurrentWaypoint();
        isWaiting = false;
    }
    private void FixedUpdate()
    {
        //Vector3 forwardMove = transform.forward * speed;
        //rb.linearVelocity = new Vector3(forwardMove.x, rb.linearVelocity.y, forwardMove.z);
    }

}