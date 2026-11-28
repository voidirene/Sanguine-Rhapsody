using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This script should be placed on a Slider representing a stat bar.
/// Call SetValue(current, max) when the stat value changes to fill the slider to match.
/// </summary>

[RequireComponent(typeof(Slider))]
public class StatBar : MonoBehaviour
{
    private Slider slider;
    void Awake()
    {
        slider = GetComponent<Slider>();

        //Normalize the slider to 0-1 range
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    public void SetValue(float current, float max)
    {
        SetNormalized(max > 0f ? current / max : 0f);
    }

    //If values passed in are already normalized (0-1)
    public void SetNormalized(float normalized)
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }

        slider.value = Mathf.Clamp01(normalized);
    }
}
