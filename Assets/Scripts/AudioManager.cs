using UnityEngine;

public class AudioManager : MonoBehaviour
{

    private static AudioManager instance;

    public static AudioManager Instance { get { return instance; } set { instance = value; } }


    // SINGLETON
    private void Awake()
    {
        if(instance != this && instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            SoundVolume.Follow(GetComponent<AudioSource>(), GameSettings.Music);
        }
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
