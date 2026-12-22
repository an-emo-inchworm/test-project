using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boomerang : MonoBehaviour
{
    public float speed = 12f;
    public float returnSpeed = 15f;
    public float maxDistance = 8f;
    //might be easier to make rotation just an animation from whatever animation software youre gonna use
    // public float rotationSpeed = 1000f;
    //position the boomerang returns to
    private Transform holder;
    private Vector3 direction;
    private Vector3 startPosition;

    private bool returning = false;

    private GameObject heldBoomerang;
    //the boomerang can hit multiple objects at once, so create a set of all object it hits
    private HashSet<IDamageable> hitObjects = new HashSet<IDamageable>();

    public void Initialize(Transform holder, Vector3 direction, GameObject heldBoomerang){
        this.holder = holder;
        this.direction = direction.normalized;
        this.heldBoomerang = heldBoomerang;

        startPosition = transform.position;
    }

    void FixedUpdate(){
        //if the holder is null (maybe player is dead) destroy this
        if(holder == null){
            Destroy(gameObject);
            return;
        }
        //if throwing the boomearng, position is going away from you
        if(!returning){
            transform.position += direction * speed * Time.fixedDeltaTime;
            //if it has travelled too far from start position, it comes back to you
            if(Vector3.Distance(startPosition,transform.position) >= maxDistance){
                returning = true;
            }
        } 
        //returning boomerang
        else {
            transform.position = Vector3.MoveTowards(
                transform.position,
                holder.position,
                returnSpeed * Time.fixedDeltaTime
            );

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                heldBoomerang.transform.rotation,
                720f * Time.fixedDeltaTime
            );

            //if it is near the starting position, destroy this active flying boomerang and make it look like the player is holding it again
            if(Vector3.Distance(transform.position, holder.position) <= 0.01f){
                heldBoomerang.SetActive(true);
                Destroy(gameObject);
            }
        }
    }
    //if a damageable object collides with this boomerang
    void OnTriggerEnter(Collider other){
        //what it collided with
        IDamageable target = other.GetComponentInParent<IDamageable>();
        if(target != null && !hitObjects.Contains(target)){
            //adds this to list of objects that should be destroyed
            hitObjects.Add(target);
            //damage this object
            target.TakeDamage();
            //immediately make this boomerang return once it hits something
            returning = true;
        }
    }
}