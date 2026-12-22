using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy : MonoBehaviour, IDamageable
{
    //enemy drops fire, this script is basically identical to the shrub script
    public GameObject fire;

    public void TakeDamage()
    {
        Vector3 drop = transform.position;
        drop.y = 0.3f;
        Instantiate(fire, drop, Quaternion.identity);
        Destroy(gameObject);
    }
}
