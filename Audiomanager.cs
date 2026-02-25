using UnityEngine;

public class Audiomanager : MonoBehaviour
{


    public AudioSource[] soundEffects;

    public static Audiomanager instance;

    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlaySfx(int soundtoPlay)
    {
        soundEffects[soundtoPlay].Play();
    }

}
