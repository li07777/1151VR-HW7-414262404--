
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Background Music")]
    public AudioClip bgmClip;

    [Range(0f, 1f)]
    public float bgmVolume = 0.5f;

    [Header("Sound Effects")]
    public AudioClip goldSound;
    public AudioClip silverSound;
    public AudioClip copperSound;
    public AudioClip gameOverSound;
    public AudioClip clickSound;

    [Header("Sound Effect Volume")]

    [Range(0f, 1f)]
    public float goldVolume = 0.7f;

    [Range(0f, 1f)]
    public float silverVolume = 0.6f;

    [Range(0f, 1f)]
    public float copperVolume = 0.5f;

    [Range(0f, 1f)]
    public float gameOverVolume = 0.2f;

    [Range(0f, 1f)]
    public float clickVolume = 0.4f;

    void Awake()
    {
        // 避免重新開始時重複產生音樂
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        if (bgmSource != null)
        {
            bgmSource.playOnAwake = false;
            bgmSource.loop = true;
            bgmSource.mute = false;
            bgmSource.volume = bgmVolume;
            bgmSource.spatialBlend = 0f;

            if (bgmClip != null)
                bgmSource.clip = bgmClip;
        }
    }

    void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        if (bgmSource == null)
        {
            Debug.LogError("BGM Source 未指定！");
            return;
        }

        if (bgmSource.clip == null)
        {
            Debug.LogError("BGM Clip 未指定！");
            return;
        }

        bgmSource.mute = false;
        bgmSource.volume = bgmVolume;
        bgmSource.loop = true;

        if (!bgmSource.isPlaying)
            bgmSource.Play();
    }

    public void PlayCoinSound(int value)
    {
        if (value == 1000)
        {
            PlaySound(goldSound, goldVolume);
        }
        else if (value == 100)
        {
            PlaySound(silverSound, silverVolume);
        }
        else
        {
            PlaySound(copperSound, copperVolume);
        }
    }

    public void PlayGameOver()
    {
        // 降低結束音效音量
        // 不停止背景音樂
        PlaySound(gameOverSound, gameOverVolume);
    }

    public void PlayClick()
    {
        PlaySound(clickSound, clickVolume);
    }

    private void PlaySound(
        AudioClip clip, float volume)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }
}
