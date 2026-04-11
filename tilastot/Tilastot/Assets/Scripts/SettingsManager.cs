using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    // Referenssi TMP_Dropdown-komponenttiin hyppyn‰pp‰imen valitsemiseksi
    [SerializeField] TMP_Dropdown jumpKeyInput;

    // Referenssi Slider-komponenttiin ‰‰nenvoimakkuuden s‰‰t‰miseksi
    [SerializeField] Slider volumeSlider;

    // Referenssi Slider-komponenttiin hiiren herkkyyden s‰‰t‰miseksi
    [SerializeField] Slider sensitivitySlider;

    // Referenssi TMP_Dropdown-komponenttiin grafiikka-asetusten s‰‰t‰miseksi
    public TMP_Dropdown graphicsDropdown;

    private void Start()
    {
        // Lataa hyppyn‰pp‰imen asetus PlayerPrefseist‰. Oletusarvo on 0, jos asetusta ei ole tallennettu aiemmin.
        jumpKeyInput.value = PlayerPrefs.GetInt("JumpKey", 0);

        // Lataa ‰‰nenvoimakkuuden asetus PlayerPrefseist‰. Oletusarvo on 0.5f, jos asetusta ei ole tallennettu aiemmin.
        volumeSlider.value = PlayerPrefs.GetFloat("Volume", 0.5f);

        // Lataa hiiren herkkyyden asetus PlayerPrefseist‰. Oletusarvo on 1.0f, jos asetusta ei ole tallennettu aiemmin.
        sensitivitySlider.value = PlayerPrefs.GetFloat("Sensitivity", 1.0f);

        // Lataa grafiikka-asetuksen PlayerPrefseist‰. Oletusarvo on 1, jos asetusta ei ole tallennettu aiemmin.
        graphicsDropdown.value = PlayerPrefs.GetInt("Graphics", 1);
    }

    public void SaveSettings()
    {
        // Tallentaa hyppyn‰pp‰imen asetuksen PlayerPrefseihin
        PlayerPrefs.SetInt("JumpKey", jumpKeyInput.value);

        // Tallentaa ‰‰nenvoimakkuuden asetuksen PlayerPrefseihin
        PlayerPrefs.SetFloat("Volume", volumeSlider.value);

        // Tallentaa hiiren herkkyyden asetuksen PlayerPrefseihin
        PlayerPrefs.SetFloat("Sensitivity", sensitivitySlider.value);

        // Tallentaa grafiikka-asetuksen PlayerPrefseihin
        PlayerPrefs.SetInt("Graphics", graphicsDropdown.value);

        // Varmistaa, ett‰ asetukset tallennetaan v‰littˆm‰sti
        PlayerPrefs.Save();
    }
    public void ResetSetting()
    {
        PlayerPrefs.DeleteAll();
        jumpKeyInput.value = 0;
        volumeSlider.value = 0.5f;
        sensitivitySlider.value = 1.0f;
        graphicsDropdown.value = 1;
    }
}