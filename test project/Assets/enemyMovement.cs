using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    //the player
    public Transform player;
    //how close the player can get before being chased
    public float detectionRadius = 5f;
    //how far away a random position it roams to can be
    public float roamRadius = 10f;
    public float roamSpeed = 2f;
    public float chaseSpeed = 4f;
    //navmesh is the area it can navigate to. currently its just the entire plane
    private NavMeshAgent agent;
    private Vector3 startingPosition;
    private bool isChasing = false;

    void Start(){
        agent = GetComponent<NavMeshAgent>();
        startingPosition = transform.position;
        //initially its just roaming around
        Roam();
    }

    void Update(){
        if(player == null || !agent.isOnNavMesh){
            return;
        }
        //distance player is from this enemy
        float distance = Vector3.Distance(transform.position, player.position);
        //if p[layer is too close, start chasing
        if(distance <= detectionRadius){
            isChasing = true;
            Chase();
        } 
        else {
            //pplayer has escaped chase radius, go back to roaming
            if(isChasing){
                isChasing = false;
                Roam();
            } //approaching end of roam destination, find a new place to roam to
            else if(!agent.pathPending && agent.remainingDistance <= 0.5f){
                Roam();
            }
        }
    }
    //chase to players position at chasespeed
    void Chase(){
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

    void Roam(){
        agent.speed = roamSpeed;
        //find a random position in the radius of roamradius
        Vector3 randomPosition = startingPosition + Random.insideUnitSphere * roamRadius;
        NavMeshHit hit;
        //sets this to the position if it is in the navmesh
        if(NavMesh.SamplePosition(randomPosition,out hit,roamRadius,NavMesh.AllAreas)){
            agent.SetDestination(hit.position);
        }
    }
}