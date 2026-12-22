using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shrub : MonoBehaviour, IDamageable
{
    public GameObject leaf;

    public void TakeDamage()
    {
        //position od drop should be the same place it was destroyed
        Vector3 drop = transform.position;
        //y position od the drop
        drop.y = 0.3f;
        //instantiate the dropped item
        Instantiate(leaf, drop, Quaternion.identity);
        //delete this current shrub
        Destroy(gameObject);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
