using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class EnvironmentSliderBehaviour : MonoBehaviour
{
    [field: SerializeField]
    public Slider Slider { get; set; }

    [field: SerializeField]
    private RectTransform Dot { get; set; }    

    private List<GameObject> Dots = new List<GameObject>();

    public Slider.SliderEvent OnValueChangedEvent { get => Slider.onValueChanged; }

    public void Initialize(int sliderLength)
    {
        Slider.value = 0;
        Slider.maxValue = sliderLength - 1;

        Dots.ForEach(x => DestroyImmediate(x));
        for (int i = 0; i < sliderLength -1; ++i) 
        {
            Dots.Add(Instantiate(Dot, this.transform).gameObject);
        }
        Slider.transform.SetAsLastSibling();
    }

    public void ChangeSliderValueBy(int value) 
    { 
        float newValue = Slider.value + value;
        if (newValue <= Slider.maxValue && newValue >= 0) 
        {
            Slider.value = newValue;
        }
    }
}
