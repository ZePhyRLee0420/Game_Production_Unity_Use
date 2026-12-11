using UnityEngine;
using UnityEngine.Audio;

public class SettingManager : MonoBehaviour
{
    public static SettingManager Instance { get; private set; }
    [SerializeField] AudioMixer audioMixer;
    public float masterVolume { get; private set; } = 100f;
    public float BGMVolume { get; private set; } = 100f;
    public float SEVolume { get; private set; } = 100f;

    public int FPSIndex { get; private set; } = 3;
    int[] FPSOptions = { 60, 120, 144, -1 };
    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp(volume, 0f, 100f);
        audioMixer.SetFloat("MasterVolume", ConvertToDecibel(masterVolume));
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
    }
    public void SetBGMVolume(float volume)
    {
        BGMVolume = Mathf.Clamp(volume, 0f, 100f);
        audioMixer.SetFloat("BGMVolume", ConvertToDecibel(BGMVolume));
        PlayerPrefs.SetFloat("BGMVolume", BGMVolume);
    }
    public void SetSEVolume(float volume)
    {
        SEVolume = Mathf.Clamp(volume, 0f, 100f);
        audioMixer.SetFloat("SEVolume", ConvertToDecibel(SEVolume));
        PlayerPrefs.SetFloat("SEVolume", SEVolume);
    }

    public void SetFPS(int index)
    {
        FPSIndex = Mathf.Clamp(index, 0, FPSOptions.Length - 1);
        QualitySettings.vSyncCount = 0; // Disable VSync
        Application.targetFrameRate = FPSOptions[FPSIndex];
        PlayerPrefs.SetInt("FPSIndex", FPSIndex);
    }

    private float ConvertToDecibel(float value)
    {
        if (value <= 0f)
            return -80f; // Minimum decibel value to avoid log(0)
        return Mathf.Log10(value / 100f) * 20;
    }
    void LoadSettings()
    {
        SetMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 100f));
        SetBGMVolume(PlayerPrefs.GetFloat("BGMVolume", 100f));
        SetSEVolume(PlayerPrefs.GetFloat("SEVolume", 100f));
        SetFPS(PlayerPrefs.GetInt("FPSIndex", 1));
    }
    public void SaveSettings()
    {
        PlayerPrefs.Save();
    }
    void OnApplicationQuit()
    {
        SaveSettings();
    }
}
