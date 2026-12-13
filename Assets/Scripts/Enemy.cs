using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject destoryedShipVFX;
    [SerializeField] int hitPoint = 10;
    void OnParticleCollision(GameObject other)
    {
        if (--hitPoint <= 0)
        {
            Instantiate(destoryedShipVFX, GetComponent<Renderer>().bounds.center, Quaternion.identity);
            // Instantiate(destoryedShipVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
