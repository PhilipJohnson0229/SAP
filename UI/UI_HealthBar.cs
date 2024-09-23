using UnityEngine;
using UnityEngine.UI;

public class UI_HealthBar : MonoBehaviour
{
    private CharacterStats myStats => GetComponentInParent<CharacterStats>();
    private Slider slider;


    private void Start()
    {
        slider = GetComponentInChildren<Slider>();

        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        slider.maxValue = myStats.GetMaxHealthValue();
        slider.value = myStats.currentHealth;
    }

    private void OnEnable()
    {

        myStats.onHealthChanged += UpdateHealthUI;
    }

    private void OnDisable()
    {
        if (myStats != null)
            myStats.onHealthChanged -= UpdateHealthUI;
    }
}
