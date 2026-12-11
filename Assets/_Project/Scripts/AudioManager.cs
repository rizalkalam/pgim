using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public AudioSource defendSfxSource;

    [Header("Volume")]
    [Range(0f, 3f)] public float sfxVolumeScale = 2f;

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
            sfxSource.PlayOneShot(clip, sfxVolumeScale);
    }

    private Coroutine _defendStopCoroutine;
    private const float DefendFadeOut = 0.4f;

    public void PlayDefendSFX(AudioClip clip, float duration)
    {
        if (defendSfxSource == null || clip == null) return;
        StopDefendSFX();
        defendSfxSource.volume = 1f;
        defendSfxSource.PlayOneShot(clip, sfxVolumeScale);
        if (duration > 0f)
            _defendStopCoroutine = StartCoroutine(FadeOutDefendAfter(duration));
    }

    public void StopDefendSFX()
    {
        if (_defendStopCoroutine != null)
        {
            StopCoroutine(_defendStopCoroutine);
            _defendStopCoroutine = null;
        }
        if (defendSfxSource != null)
        {
            defendSfxSource.Stop();
            defendSfxSource.volume = 1f;
        }
    }

    private IEnumerator FadeOutDefendAfter(float playDuration)
    {
        yield return new WaitForSeconds(playDuration);
        float t = 0f;
        float startVol = defendSfxSource != null ? defendSfxSource.volume : 1f;
        while (t < DefendFadeOut && defendSfxSource != null)
        {
            t += Time.deltaTime;
            defendSfxSource.volume = Mathf.Lerp(startVol, 0f, t / DefendFadeOut);
            yield return null;
        }
        _defendStopCoroutine = null;
        if (defendSfxSource != null)
        {
            defendSfxSource.Stop();
            defendSfxSource.volume = 1f;
        }
    }
}
