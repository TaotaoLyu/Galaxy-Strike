using Unity.Mathematics;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject shipDestoryVFX;
    GameSceneManager gameSceneManager;
    void Start()
    {
        gameSceneManager=GameSceneManager.Instance;
        // Debug.Log("start");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        // Debug.Log("OnTriggerEnter");
        // Debug.Log($"Hit {other.name}");
        Instantiate(shipDestoryVFX, transform.position, Quaternion.identity);
        Destroy(this.gameObject);
        gameSceneManager.ReloadLevel();
    }
}
