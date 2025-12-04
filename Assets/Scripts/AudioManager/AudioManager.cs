using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer masterMixer;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    private float lastMusicVolume = 1f;
    private float lastSFXVolume = 1f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAudioSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #region Music
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (musicSource.clip == clip) return;
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        lastMusicVolume = volume;
        masterMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f);
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public void MuteMusic(bool mute)
    {
        if (mute)
            masterMixer.SetFloat("MusicVolume", -80f);
        else
            masterMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Clamp(lastMusicVolume, 0.0001f, 1f)) * 20f);
    }
    #endregion

    #region SFX
    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void SetSFXVolume(float volume)
    {
        lastSFXVolume = volume;
        masterMixer.SetFloat("SFXVolume", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f);
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }

    public void MuteSFX(bool mute)
    {
        if (mute)
            masterMixer.SetFloat("SFXVolume", -80f);
        else
            masterMixer.SetFloat("SFXVolume", Mathf.Log10(Mathf.Clamp(lastSFXVolume, 0.0001f, 1f)) * 20f);
    }
    #endregion

    #region Load Settings
    private void LoadAudioSettings()
    {
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);

        SetMusicVolume(musicVol);
        SetSFXVolume(sfxVol);
    }
    #endregion
}
