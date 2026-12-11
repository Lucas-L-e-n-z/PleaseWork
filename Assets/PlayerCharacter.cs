using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int health;
    void Start()
    {
        health = 5;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Damaged(int damage)
    {
        health -= damage;
        Debug.Log($"Health: {health}");
    }
}
