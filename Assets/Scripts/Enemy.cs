using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 3f;
    public float hp = 3f;

    private Rigidbody rb;
    private GameObject player;

    public Action onDeath;

    private bool isFrozen = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    void FixedUpdate()
    {
        if (player == null || isFrozen) return;

        Vector3 dir = player.transform.position - transform.position;
        dir.Normalize();

        rb.AddForce(dir * speed);
    }

    public void Freeze(float duration)
    {
        StartCoroutine(FreezeRoutine(duration));
    }

    System.Collections.IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;

        
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        yield return new WaitForSeconds(duration);

        isFrozen = false;
    }

    public void TakeDamage(float damage)
    {
        hp -= damage;

        if (hp <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        onDeath?.Invoke();
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Die();
        }
    }
}