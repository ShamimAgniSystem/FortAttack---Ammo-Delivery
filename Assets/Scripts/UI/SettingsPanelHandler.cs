using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsPanelHandler : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle sfxToggle;
    [SerializeField] private Slider volumeSlider;
    
    [SerializeField] private Button backButton;
    [SerializeField] private Button applyButton;

    private void Start()
    {
        backButton.onClick.AddListener(OnClickBackButton);
        applyButton.onClick.AddListener(OnClickApplyButton);

        // Add listeners for live update
        musicToggle.onValueChanged.AddListener(SetMusic);
        sfxToggle.onValueChanged.AddListener(SetSFX);
        volumeSlider.onValueChanged.AddListener(SetMasterVolume);

        // Load saved settings into UI
        LoadSettings();
    }

    #region UI Methods
    public void SetMusic(bool isOn)
    {
        AudioManager.Instance.MuteMusic(!isOn);
    }

    public void SetSFX(bool isOn)
    {
        AudioManager.Instance.MuteSFX(!isOn);
    }

    public void SetMasterVolume(float value)
    {
        AudioManager.Instance.SetMusicVolume(value);
        AudioManager.Instance.SetSFXVolume(value);
        
        AudioManager.Instance.MuteMusic(!musicToggle.isOn);
        AudioManager.Instance.MuteSFX(!sfxToggle.isOn);
    }
    #endregion

    private void LoadSettings()
    {
        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicToggle.isOn = musicVol > 0f;
        sfxToggle.isOn = sfxVol > 0f;

        // Use average for master slider
        volumeSlider.value = (musicVol + sfxVol) / 2f;
    }

    private void OnClickApplyButton()
    {
        SetMusic(musicToggle.isOn);
        SetSFX(sfxToggle.isOn);
        SetMasterVolume(volumeSlider.value);
    }

    private void OnClickBackButton()
    {
        gameObject.SetActive(false);

        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            Transform[] allTransforms = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            GameObject mainMenuGroup = null;

            foreach (Transform t in allTransforms)
            {
                if (t.name == "MainMenuGroup")
                {
                    mainMenuGroup = t.gameObject;
                    break;
                }
            }

            if (mainMenuGroup != null)
                mainMenuGroup.SetActive(true);
            else
                Debug.LogWarning("MainMenuGroup not found!");
        }
    }
}
