using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gernades : MonoBehaviour
{
    [SerializeField] GameObject Effect;
    [SerializeField] AudioSource Explosion;
    [SerializeField] float radius;
    [SerializeField] float force;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Explode()
    {
        GameObject GernadeEffect = Instantiate(Effect,transform.position,Quaternion.identity);
        Destroy(GernadeEffect,1.5f);

        Collider[] Colliders = Physics.OverlapSphere(transform.position,radius);
        foreach (Collider Object in Colliders)
        {

            EnemyAi ai = Object.gameObject.GetComponent<EnemyAi>();
           
            if(ai != null)
            {
                ai.Health -= 20;
            }

            
            
        }



       
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position,radius);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Explode();
        Destroy(gameObject, 1f);
        Debug.Log("Explode");
        Explosion.Play();


       
    }

    
}
