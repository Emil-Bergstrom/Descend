using UnityEngine.Rendering.PostProcessing;
using UnityEngine;

public class ColorblindMode : MonoBehaviour
{
    public PostProcessVolume postProcessVolume;
    public PostProcessProfile normalProfile;
    public PostProcessProfile deuteranopiaProfile;
    public PostProcessProfile protanopiaProfile;
    public PostProcessProfile tritanopiaProfile;

    void Start()
    {
        // Load saved setting (if available)
        int mode = PlayerPrefs.GetInt("ColorblindMode", 0);
        ApplyColorblindMode(mode);
    }

    public void ApplyColorblindMode(int mode)
    {
        Debug.Log("Color Mode Changed to " + mode);
        switch (mode)
        {
            case 1:
                postProcessVolume.profile = deuteranopiaProfile;
                break;
            case 2:
                postProcessVolume.profile = protanopiaProfile;
                break;
            case 3:
                postProcessVolume.profile = tritanopiaProfile;
                break;
            default:
                postProcessVolume.profile = normalProfile;
                break;
        }

        
    }
}