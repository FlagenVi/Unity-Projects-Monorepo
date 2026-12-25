using System.Collections;
using UnityEngine;

public class IdleAnimation : MonoBehaviour
{
    public FloatingCompanion leash;

    private Vector3 startLocalPos;
    private Quaternion startLocalRot;
    private bool isDoingTrick = false;
    private Coroutine trickCoroutine;

    void Awake()
    {
        startLocalPos = transform.localPosition;
        startLocalRot = transform.localRotation;
        Debug.Log("📕 Awake: Запомнил изначальную позу!");
    }

    void OnEnable()
    {
        Debug.Log("📕 OnEnable: Книга появилась! Запускаю таймер трюков.");
        isDoingTrick = false;
        trickCoroutine = StartCoroutine(RandomTrickRoutine());
    }

    void OnDisable()
    {
        Debug.Log("📕 OnDisable: Книга исчезла! Убиваю таймер трюков.");
        if (trickCoroutine != null) StopCoroutine(trickCoroutine);
    }

    void Update()
    {
        if (leash == null) return;

        // ВРЕМЕННЫЙ ЛОГ: спрашиваем, какой ID у поводка, на который мы смотрим
        // Debug.Log($"📕 IdleAnimation: Мой leash имеет ID [{leash.GetHashCode()}]. И он говорит, что isOnStand = {leash.isOnStand}");

        if (leash.isOnStand)
        {
            // Если мы раскомментируем лог ниже, он заспамит консоль, так что пока просто знаем, что мы тут
            transform.localPosition = Vector3.Lerp(transform.localPosition, startLocalPos, Time.deltaTime * 5f);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, startLocalRot, Time.deltaTime * 5f);
            return;
        }

        if (!isDoingTrick)
        {
            // Мы в полете и дышим
            float newY = startLocalPos.y + Mathf.Sin(Time.time * 2f) * 0.05f;
            transform.localPosition = new Vector3(startLocalPos.x, newY, startLocalPos.z);

            // Вращаемся
            //transform.Rotate(new Vector3(0f, 45f, 0f) * Time.deltaTime, Space.Self);
        }
    }

    IEnumerator RandomTrickRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(8f, 15f));

            if (leash != null && leash.isOnStand)
            {
                Debug.Log("📕 Таймер сработал, но трюк отменен: я сплю на стенде.");
                continue;
            }

            Debug.Log("📕 ДЕЛАЮ ТРЮК!");
            isDoingTrick = true;
            int trickIndex = UnityEngine.Random.Range(0, 3);

            if (trickIndex == 0) yield return StartCoroutine(DoFlip(Vector3.right));
            else if (trickIndex == 1) yield return StartCoroutine(DoFlip(Vector3.forward));
            else if (trickIndex == 2) yield return StartCoroutine(DoShake());

            Debug.Log("📕 Трюк закончен, возвращаюсь к вращению.");
            isDoingTrick = false;
        }
    }

    IEnumerator DoFlip(Vector3 axis)
    {
        float duration = 0.8f;
        float elapsed = 0f;
        Quaternion initialRot = transform.localRotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float angle = Mathf.Lerp(0, 360, elapsed / duration);
            transform.localRotation = initialRot * Quaternion.AngleAxis(angle, axis);
            yield return null;
        }
    }

    IEnumerator DoShake()
    {
        float duration = 0.6f;
        float elapsed = 0f;
        Quaternion initialRot = transform.localRotation;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float angle = Mathf.Sin(elapsed * 50f) * 15f;
            transform.localRotation = initialRot * Quaternion.Euler(0, angle, 0);
            yield return null;
        }
    }
}