using UnityEngine;

public class StunPowerUp : MonoBehaviour
{
    public float freezeDuration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FreezeAllEnemies();
            Destroy(gameObject);
        }
    }

    void FreezeAllEnemies()
    {
        Enemy[] enemies = FindObjectsOfType<Enemy>();

        foreach (Enemy e in enemies)
        {
            e.Freeze(freezeDuration);
        }
    }
}