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


    void CheckColor(SpriteRenderer otherSR)
    {
        otherColor = otherSR.color;
        if (thisColor.color == otherColor) GameManager.Instance.score++;
        else GameManager.Instance.ManageFails();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Avoid collision between multiple floating circles
        if (other.GetComponent<FloatingCircle>() != null) return;

        if (other.TryGetComponent<SpriteRenderer>(out SpriteRenderer otherSR))
        {
            CheckColor(otherSR);
            Instantiate(particle, transform.position, Quaternion.identity);
            AudioManager.Instance.PlaySound("Break");
            Destroy(gameObject);
        }
    }

    
}