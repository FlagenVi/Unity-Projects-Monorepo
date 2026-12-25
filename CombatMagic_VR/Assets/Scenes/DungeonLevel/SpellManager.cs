using UnityEngine;
using UnityEngine.InputSystem;

public enum SpellType
{
    None = 0,
    Fire = 1,
    Frost = 2,
    Push = 3
}

public class SpellManager : MonoBehaviour
{
    public SpellType currentSpell = SpellType.None;
    public InputActionReference castButton;
    public Transform castPoint;
    public float projectileSpeed = 15f;

    [Header("Снаряды (Префабы)")]
    public GameObject firePrefab;
    public GameObject frostPrefab;
    public GameObject pushPrefab;

    [Header("Звуки заклинаний и UI")]
    public AudioClip castSound;        // Звук выстрела/каста
    public AudioClip menuSelectSound;  // Звук клика/выбора магии в меню

    [Header("UI Элементы")]
    public MeshRenderer pentagramRenderer;

    [Header("Гримуары (Объекты)")]
    public MeshRenderer closedBookRenderer;
    public MeshRenderer openBookRenderer;

    [Header("Материалы Гримуаров")]
    public Material neutralMaterial; // Обычная серая книжка
    public Material fireMaterial;    // Красная
    public Material frostMaterial;   // Синяя
    public Material pushMaterial;    // Фиолетовая

    [Header("Скрипт Полета")]
    public FloatingCompanion floatingBook;

    private int lastFireFrame = -1;

    void OnEnable() { castButton.action.started += CastSpell; }
    void OnDisable() { castButton.action.started -= CastSpell; }

    void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectSpell(1); // Огонь
            if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectSpell(2); // Лед
            if (Keyboard.current.digit4Key.wasPressedThisFrame) SelectSpell(3); // Толчок
            if (Keyboard.current.digit5Key.wasPressedThisFrame) SelectSpell(0); // НЕТ МАГИИ
            if (Keyboard.current.spaceKey.wasPressedThisFrame) ExecuteMagic();
        }
    }

    public void SelectSpell(int spellIndex)
    {
        currentSpell = (SpellType)spellIndex;
        Debug.Log("Выбрано: " + currentSpell);

        // Звук клика при выборе заклинания
        if (menuSelectSound != null)
        {
            Vector3 soundPos = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(menuSelectSound, soundPos, 0.7f);
        }

        // Перекрашиваем материал 3D-круга!
        if (pentagramRenderer != null)
        {
            if (currentSpell == SpellType.None)
                pentagramRenderer.material.color = Color.white;
            else if (currentSpell == SpellType.Fire)
                pentagramRenderer.material.color = Color.red;
            else if (currentSpell == SpellType.Frost)
                pentagramRenderer.material.color = Color.cyan;
            else if (currentSpell == SpellType.Push)
                pentagramRenderer.material.color = new Color(0.7f, 0.2f, 1f);
        }

        // --- ПЕРЕКРАСКА КНИГ ---
        Material selectedMat = neutralMaterial; // По умолчанию серая
        if (currentSpell == SpellType.Fire) selectedMat = fireMaterial;
        else if (currentSpell == SpellType.Frost) selectedMat = frostMaterial;
        else if (currentSpell == SpellType.Push) selectedMat = pushMaterial;

        // Применяем краску сразу к обеим книгам!
        if (closedBookRenderer != null) closedBookRenderer.material = selectedMat;
        if (openBookRenderer != null) openBookRenderer.material = selectedMat;

        if (floatingBook != null)
        {
            if (currentSpell == SpellType.None)
                floatingBook.GoToStand(); // Лети на стол
            else
                floatingBook.GoToPlayer(); // Лети к хозяину!
        }
    }

    void CastSpell(InputAction.CallbackContext context) { ExecuteMagic(); }

    void ExecuteMagic()
    {
        if (Time.frameCount == lastFireFrame) return;
        lastFireFrame = Time.frameCount;

        if (currentSpell == SpellType.None) return;

        GameObject prefabToSpawn = null;
        if (currentSpell == SpellType.Fire) prefabToSpawn = firePrefab;
        else if (currentSpell == SpellType.Frost) prefabToSpawn = frostPrefab;
        else if (currentSpell == SpellType.Push) prefabToSpawn = pushPrefab;

        if (prefabToSpawn != null)
        {
            Transform origin = (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) ? Camera.main.transform : castPoint;
            Vector3 spawnPosition = origin.position + origin.forward * 1.0f;

            // Звук выстрела магии
            if (castSound != null)
            {
                AudioSource.PlayClipAtPoint(castSound, origin.position, 0.8f);
            }

            GameObject spell = Instantiate(prefabToSpawn, spawnPosition, origin.rotation);
            spell.GetComponent<Rigidbody>().linearVelocity = origin.forward * projectileSpeed;
        }
    }
}
