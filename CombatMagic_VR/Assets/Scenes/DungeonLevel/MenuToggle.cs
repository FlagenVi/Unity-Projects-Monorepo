using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections; // Нужно для таймеров (Корутин)

public class MenuToggle : MonoBehaviour
{
    public InputActionReference menuButton;

    [Header("Интерфейс")]
    public GameObject menuCanvas;
    public GameObject openBook;

    [Header("Компаньон")]
    public GameObject closedBook;
    public FloatingCompanion floatingBook; // Ссылка на скрипт полета
    public SpellManager spellManager;

    private bool isMenuOpen = false;
    private Coroutine openCoroutine;

    void OnEnable() { menuButton.action.started += ToggleMenu; }
    void OnDisable() { menuButton.action.started -= ToggleMenu; }

    void ToggleMenu(InputAction.CallbackContext context)
    {
        isMenuOpen = !isMenuOpen;

        if (openCoroutine != null) StopCoroutine(openCoroutine);

        if (isMenuOpen)
        {
            openCoroutine = StartCoroutine(OpenMenuRoutine());
        }
        else
        {
            // Закрываем меню моментально
            menuCanvas.SetActive(false);
            if (openBook != null) openBook.SetActive(false);
            if (closedBook != null) closedBook.SetActive(true);
            // 2. ВОТ ЭТА СТРОЧКА: Напоминаем книге, куда ей лететь после закрытия!
            if (spellManager != null) spellManager.SelectSpell((int)spellManager.currentSpell);
        }
    }

    IEnumerator OpenMenuRoutine()
    {
        if (floatingBook != null)
        {
            // 1. Приказываем лететь к хозяину со стенда
            floatingBook.GoToPlayer();

            // 2. Измеряем дистанцию от книги до камеры
            float dist = Vector3.Distance(closedBook.transform.position, Camera.main.transform.position);

            // 3. Если она дальше 1.5 метров (на стенде) - ждем 1 секунду пока долетит!
            if (dist > 1.5f)
                yield return new WaitForSeconds(1.0f);
            else
                yield return new WaitForSeconds(0.1f); // Если на плече - открываем сразу
        }

        // 4. Скрываем закрытую, с хлопком показываем открытую и меню
        if (closedBook != null) closedBook.SetActive(false);
        if (openBook != null) openBook.SetActive(true);
        menuCanvas.SetActive(true);
    }
}