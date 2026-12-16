using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject destoryedShipVFX;
    [SerializeField] int hitPoint = 10;
    [SerializeField] int score=10;

    ScoreBoard scoreBoard;
    public void Configure(int hits, int points)
    {
        hitPoint = Mathf.Max(1, hits);
        score = points;
    }

    void Start() 
    {
        // scoreBoard=FindAnyObjectByType<ScoreBoard>();   
        scoreBoard=ScoreBoard.Instance; 
    }
    void OnParticleCollision(GameObject other)
    {
        if(hitPoint<=0) return;
        if (--hitPoint <= 0)
        {
            scoreBoard.IncreaseScore(score);
            Instantiate(destoryedShipVFX, GetComponent<Renderer>().bounds.center, Quaternion.identity);
            // Instantiate(destoryedShipVFX, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}
