using UnityEngine;
using UnityEngine.UI;

public class VolumeSliderFill : MonoBehaviour
{
    [SerializeField] private Slider slider;
     private Image fillImage;

    private void Awake()
    {
        fillImage = GetComponent<Image>();
    }

    private void Start()
    {
        slider.onValueChanged.AddListener(UpdateFill);
        UpdateFill(slider.value);
    }

    private void UpdateFill(float value)
    {
        fillImage.fillAmount = Mathf.InverseLerp(slider.minValue, slider.maxValue, value);
    }
}