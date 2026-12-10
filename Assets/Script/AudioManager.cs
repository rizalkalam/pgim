using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Klip Audio Combat Mesir Kuno")]
    public AudioClip combatBGM;
    public AudioClip swordSlashSFX;   // Suara tebasan Khopesh
    public AudioClip defendShieldSFX; // Suara bertahan / perisai
    public AudioClip osirisSkillSFX;  // Suara sihir / kekuatan Osiris
    public AudioClip hurtSFX;         // Suara terkena serangan
    public AudioClip deathSFX;        // Suara musuh/player tumbang
    public AudioClip buttonClickSFX;  // Suara klik tombol UI

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (bgmSource != null && combatBGM != null)
        {
            bgmSource.clip = combatBGM;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
