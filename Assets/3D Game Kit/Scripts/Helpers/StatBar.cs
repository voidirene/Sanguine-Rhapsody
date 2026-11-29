using Gamekit3D;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This script should be placed on a Slider representing a stat bar.
/// Call SetValue(current, max) when the stat value changes to fill the slider to match.
/// </summary>

enum StatBarType
{
    Undefined,
    Health,
    Ecstasy
}

[RequireComponent(typeof(Slider))]
public class StatBar : MonoBehaviour
{
    [SerializeField] private StatBarType statBarType;
    
    [SerializeField] private Damageable damageable;
    [SerializeField] private EcstasyMeter ecstasyMeter;
    
    private Slider slider;
    
    void Awake()
    {
        slider = GetComponent<Slider>();

        //Normalize the slider to 0-1 range
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    void OnEnable()
    {
        if (statBarType == StatBarType.Health)
        {
            damageable.OnReceiveDamage += SetValue;
        }
        else if (statBarType == StatBarType.Ecstasy)
        {
            ecstasyMeter.OnValueChanged += SetNormalized;
        }
    }
    void OnDisable()
    {
        if (statBarType == StatBarType.Health)
        {
            damageable.OnReceiveDamage -= SetValue;
        }
        else if (statBarType == StatBarType.Ecstasy)
        {
            ecstasyMeter.OnValueChanged -= SetNormalized;
        }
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
