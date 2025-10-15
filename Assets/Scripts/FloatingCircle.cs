using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class FloatingCircle : MonoBehaviour
{
    public float speed;
    public SpriteRenderer thisColor;
    public Color otherColor;
    public float destroyTime;
    public ParticleSystem particle;


    void Start()
    {
        thisColor = GetComponent<SpriteRenderer>();
        thisColor.color = GameManager.Instance.currentColors[Random.Range(0, GameManager.Instance.currentColors.Count)];
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        transform.position = Vector3.MoveTowards(transform.position, Vector3.zero, speed * Time.deltaTime);
    }


    void CheckColor(GameObject other)
    {
        otherColor = other.GetComponent<SpriteRenderer>().color;
        if (thisColor.color == otherColor) GameManager.Instance.score++;
        else GameManager.Instance.ManageFails();
       
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckColor(other.gameObject);
        Instantiate(particle, transform.position, Quaternion.identity);
        AudioManager.Instance.PlaySound("Break");
        Destroy(gameObject);
    }

    
}