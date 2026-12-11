using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingUI : MonoBehaviour
{
    //Sliders
    [SerializeField] Slider masterVolumeSlider;
    [SerializeField] Slider BGMVolumeSlider;
    [SerializeField] Slider SEVolumeSlider;

    //Volume Texts
    [SerializeField] TextMeshProUGUI masterVolumeText;
    [SerializeField] TextMeshProUGUI BGMVolumeText;
    [SerializeField] TextMeshProUGUI SEVolumeText;

    //FPS Dropdown
    [SerializeField] TMP_Dropdown fpsDropdown;

    private void OnEnable()
    {
        RefreshUI();
    }
    void RefreshUI()
    {
        SettingManager manager = SettingManager.Instance;

        if(manager == null)
            return;

        masterVolumeSlider.SetValueWithoutNotify(manager.masterVolume);
        BGMVolumeSlider.SetValueWithoutNotify(manager.BGMVolume);
        SEVolumeSlider.SetValueWithoutNotify(manager.SEVolume);

        masterVolumeText.text = manager.masterVolume.ToString("0") + "%";
        BGMVolumeText.text = manager.BGMVolume.ToString("0") + "%";
        SEVolumeText.text = manager.SEVolume.ToString("0") + "%";

        fpsDropdown.SetValueWithoutNotify(manager.FPSIndex);
    }
    
    public void ChangeMasterVolume(float value)
    {
        SettingManager.Instance.SetMasterVolume(value);
        masterVolumeText.text = value.ToString("0") + "%";
    }
    public void ChangeBGMVolume(float value)
    {
        SettingManager.Instance.SetBGMVolume(value);
        BGMVolumeText.text = value.ToString("0") + "%";
    }
    public void ChangeSEVolume(float value)
    {
        SettingManager.Instance.SetSEVolume(value);
        SEVolumeText.text = value.ToString("0") + "%";
    }
    public void ChangeFPS(int index)
    {
        SettingManager.Instance.SetFPS(index);
    }

    private void OnDisable()
    {
        if (SettingManager.Instance != null)
        {
            SettingManager.Instance.SaveSettings();
        }
    }
}
