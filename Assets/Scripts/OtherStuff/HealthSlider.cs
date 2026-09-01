using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class HealthSlider : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private HitPoints _hitPoints;
    [SerializeField] private Image _fill;
    private Color _baseColor;


    private void Start()
    {
        _baseColor = _fill.color;
        _slider.maxValue = _hitPoints.MaxHealth;
        _slider.value = _hitPoints.MaxHealth;

    } 

    public void UpdateSlider(float currentHealth)
    {
        _slider.value = currentHealth;
    }

    public void ChangeColor()
    {
        _fill.color = Color.green;
    }

    public void ChangeColorBack()
    {
        _fill.color = _baseColor;
    }
}
