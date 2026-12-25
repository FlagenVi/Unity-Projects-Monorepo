using UnityEngine;
using System.Collections;

public class MagicTarget : MonoBehaviour
{
    [Header("Уязвимости объекта")]
    public bool canBurn = true;
    public bool canFreeze = true;
    public bool canBePushed = true;

    [Header("VFX Эффекты")]
    public GameObject fireVfxPrefab; // Префаб пламени факела
    public GameObject iceVfxPrefab;  // Префаб морозного эффекта (опционально)

    [Header("Звуки состояний")]
    public AudioClip burnSound;      // Звук воспламенения
    public AudioClip freezeSound;    // Звук замерзания

    private Rigidbody rb;
    private bool isFrozen = false;
    private bool isBurning = false;
    private Renderer[] meshRenderers;
    private GameObject activeFireEffect;
    private GameObject activeIceEffect;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        meshRenderers = GetComponentsInChildren<Renderer>();
    }

    void ChangeColor(Color newColor)
    {
        foreach (Renderer rend in meshRenderers)
        {
            if (rend != null) rend.material.color = newColor;
        }
    }

    public void ApplyMagic(SpellType spell)
    {
        if (spell == SpellType.Fire)
        {
            if (!canBurn) return;

            if (isFrozen)
            {
                // Огонь растапливает лед!
                isFrozen = false;
                if (rb != null) rb.isKinematic = false;
                if (activeIceEffect != null) Destroy(activeIceEffect);
                ChangeColor(Color.white);
            }
            else if (!isBurning)
            {
                isBurning = true;
                ChangeColor(new Color(1f, 0.45f, 0.2f)); // Огненно-оранжевый

                // Создаем языки пламени прямо на ящике
                if (fireVfxPrefab != null)
                {
                    activeFireEffect = Instantiate(fireVfxPrefab, transform.position, Quaternion.identity, transform);
                }

                if (burnSound != null)
                {
                    AudioSource.PlayClipAtPoint(burnSound, transform.position, 1.0f);
                }

                StartCoroutine(BurnAndDestroy());
            }
        }
        else if (spell == SpellType.Frost)
        {
            if (!canFreeze) return;

            if (isBurning)
            {
                // Лед тушит огонь!
                isBurning = false;
                StopAllCoroutines();
                if (activeFireEffect != null) Destroy(activeFireEffect);
                ChangeColor(Color.white);
            }
            else if (!isFrozen)
            {
                isFrozen = true;
                if (rb != null) rb.isKinematic = true;
                ChangeColor(Color.cyan);

                if (iceVfxPrefab != null)
                {
                    activeIceEffect = Instantiate(iceVfxPrefab, transform.position, Quaternion.identity, transform);
                }

                if (freezeSound != null)
                {
                    AudioSource.PlayClipAtPoint(freezeSound, transform.position, 1.0f);
                }
            }
        }
        else if (spell == SpellType.Push)
        {
            if (!canBePushed || isFrozen) return;

            if (rb != null)
            {
                Vector3 pushDirection = Camera.main.transform.forward;
                rb.AddForce(pushDirection * 600f);
            }
        }
    }

    IEnumerator BurnAndDestroy()
    {
        yield return new WaitForSeconds(3.5f);
        ChangeColor(Color.black); // Обугливание

        // Плавная анимация сжатия в пепел перед исчезновением (Juiciness)
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;
        float duration = 1.2f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, elapsed / duration);
            yield return null;
        }

        if (activeFireEffect != null) Destroy(activeFireEffect);
        Destroy(gameObject);
    }
}
