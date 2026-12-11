using System.Collections;
using UnityEngine;

public enum Team
{
    Player,
    Enemy
}

public abstract class CombatTarget : MonoBehaviour
{
    [Header("Team")]
    public Team team;

    [Header("Health")]
    [SerializeField] protected float maxHP = 100f;

    protected float currentHP;

    protected virtual void Awake()
    {
        currentHP = maxHP;

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        originalColors = new Color[spriteRenderers.Length];

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }
    }

    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        currentHP -= damage;
        currentHP = Mathf.Max(0f, currentHP);

        PlayDamageFlash();

        if (currentHP <= 0f)
        {
            Die();
        }
    }


    public float GetHP()
    {
        return currentHP;
    }
    public virtual float GetDefense()
    {
        return 0f;
    }
    public bool IsDead { get; private set; }
    protected virtual void Die()
    {
        if (IsDead) return;

        IsDead = true;
        OnDied?.Invoke(this);
        Destroy(gameObject);
    }
    public event System.Action<CombatTarget> OnDied;
    [Header("Damage Flash")]
    [SerializeField] private Color flashColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    private SpriteRenderer[] spriteRenderers;
    private Color[] originalColors;
    private Coroutine flashCoroutine;
    private void PlayDamageFlash()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(DamageFlashRoutine());
    }

    private IEnumerator DamageFlashRoutine()
    {
        // เปลี่ยนสี Sprite เป็นสีแดง
        foreach (SpriteRenderer sr in spriteRenderers)
        {
            if (sr != null)
                sr.color = flashColor;
        }

        yield return new WaitForSeconds(flashDuration);

        // คืนสีเดิม
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
                spriteRenderers[i].color = originalColors[i];
        }

        flashCoroutine = null;
    }

}

