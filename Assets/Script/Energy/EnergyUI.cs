
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnergyUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider energySlider;
    [SerializeField] private TMP_Text energyText;

    private EnergyManager energyManager;

    private void Start()
    {
        energyManager = EnergyManager.Instance;

        if (energyManager == null)
        {
            Debug.LogError("EnergyManager not found!");
            return;
        }

        energyManager.OnEnergyChanged += UpdateEnergyUI;

        // อัปเดต UI ครั้งแรก
        UpdateEnergyUI(
            energyManager.CurrentEnergy,
            energyManager.MaxEnergy
        );
    }

    private void OnDestroy()
    {
        if (energyManager != null)
        {
            energyManager.OnEnergyChanged -= UpdateEnergyUI;
        }
    }

    private void UpdateEnergyUI(float current, float max)
    {
        // อัปเดต Slider
        if (energySlider != null)
        {
            energySlider.maxValue = max;
            energySlider.value = current;
        }

        // อัปเดต Text
        if (energyText != null)
        {
            energyText.text =
                $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
        }
    }
}
