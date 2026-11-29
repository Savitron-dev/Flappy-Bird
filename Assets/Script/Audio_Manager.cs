using UnityEngine;
using UnityEngine.SceneManagement;

public class Audio_Manager : MonoBehaviour
{
    public static Audio_Manager instance;
    public AudioSource bgm;
    private const string MuteKey = "MusicMuted";
    public bool isMuted = false;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        bgm = GetComponent<AudioSource>();
        bgm.loop = true;
    }
}
