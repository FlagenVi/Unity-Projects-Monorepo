using UnityEngine;

public class MagicProjectile : MonoBehaviour
{
    public SpellType spellType;
    public float explosionRadius = 3f;

    [Header("Эффекты и Звуки попадания")]
    public GameObject impactVfxPrefab; // Префаб взрыва/вспышки
    public AudioClip impactSound;      // Звук попадания

    void Start()
    {
        // Удаляем снаряд через 7 секунд, если он ни во что не попал и улетел в бесконечность
        Destroy(gameObject, 7f);
    }

    void OnTriggerEnter(Collider other)
    {
        // Игнорируем тело игрока и контроллеры VR
        if (other.GetComponent<CharacterController>() != null || other.name.Contains("XR"))
            return;

        // 3D-звук взрыва в точке столкновения
        if (impactSound != null)
        {
            AudioSource.PlayClipAtPoint(impactSound, transform.position, 1.0f);
        }

        // Спавним визуальный эффект взрыва
        if (impactVfxPrefab != null)
        {
            GameObject vfx = Instantiate(impactVfxPrefab, transform.position, Quaternion.identity);
            Destroy(vfx, 2.5f);
        }

        // Передаем магический урон всем объектам в радиусе взрыва (AoE)
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider hitCollider in hitColliders)
        {
            MagicTarget target = hitCollider.GetComponentInParent<MagicTarget>();
            if (target != null) target.ApplyMagic(spellType);
        }

        Destroy(gameObject);
    }
}
