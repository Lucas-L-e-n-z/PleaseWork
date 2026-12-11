using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;


public class CollectCoin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static event System.Action collected;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 90 * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerCharacter player = other.GetComponent<PlayerCharacter>();
        if (player != null)
        {
            
            collected?.Invoke();
        }
        Destroy(this.gameObject);
    }
}
