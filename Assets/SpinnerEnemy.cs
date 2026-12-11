using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpinnerEnemy : MonoBehaviour
{

    public float speed = 90.0f;
    
    [SerializeField] GameObject fireballPrefab;
    private GameObject fireball;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        
            transform.Rotate(0, speed * Time.deltaTime, 0);

            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;
            if (Physics.SphereCast(ray, 0.75f, out hit))
            {
                GameObject hitObject = hit.transform.gameObject;
                if (hitObject.GetComponent<PlayerCharacter>())
                {
                    //Debug.Log("Hiiiii");
                    if (fireball == null)
                    {
                        fireball = Instantiate(fireballPrefab) as GameObject;
                        fireball.transform.position = transform.TransformPoint(Vector3.forward * 1.5f);
                        fireball.transform.rotation = transform.rotation;
                    }
                }
            }

        

    }
}
