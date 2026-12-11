
using UnityEngine;
using System;

public class EnergyManager : MonoBehaviour
{
    public static EnergyManager Instance { get; private set; }

    [Header("Energy Settings")]
    [SerializeField] private float maxEnergy = 10f;
    [SerializeField] private float startingEnergy = 5f;
    [SerializeField] private float energyRegenRate = 1f;

    public float CurrentEnergy { get; private set; }
    public float MaxEnergy => maxEnergy;

    public event Action<float, float> OnEnergyChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        CurrentEnergy = Mathf.Clamp(
            startingEnergy, 0f, maxEnergy
        );
    }

    private void Start()
    {
        OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
    }

    private void Update()
    {
        RegenerateEnergy();
    }

    private void RegenerateEnergy()
    {
        if (CurrentEnergy >= maxEnergy)
            return;

        CurrentEnergy += energyRegenRate * Time.deltaTime;

        CurrentEnergy = Mathf.Min(CurrentEnergy, maxEnergy);

        OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
    }

    public bool HasEnoughEnergy(float amount)
    {
        return CurrentEnergy >= amount;
    }

    public bool TryUseEnergy(float amount)
    {
        if (amount < 0f || !HasEnoughEnergy(amount))
            return false;

        CurrentEnergy -= amount;

        OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);

        return true;
    }

    public void RestoreEnergy(float amount)
    {
        if (amount <= 0f)
            return;

        CurrentEnergy = Mathf.Min(
            CurrentEnergy + amount,
            maxEnergy
        );

        OnEnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
    }
}
