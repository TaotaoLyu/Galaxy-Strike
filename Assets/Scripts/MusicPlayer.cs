using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    static MusicPlayer instance { set; get; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(instance!=null&&instance!=this)
        {
            Destroy(gameObject);
            return;
        }
        instance=this;
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        // int numOfMusicPlayers = FindObjectsByType<MusicPlayer>(FindObjectsSortMode.None).Length;

    }

}
