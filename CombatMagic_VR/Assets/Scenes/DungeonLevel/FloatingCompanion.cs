using UnityEngine;

public class FloatingCompanion : MonoBehaviour
{
    [Header("Точки притяжения")]
    public Transform playerCamera;
    public Transform bookStand;

    public float smoothSpeed = 3f;
    public Vector3 shoulderOffset = new Vector3(-0.4f, -0.3f, 0.5f);
    public bool isOnStand = true;

    private Transform currentTarget;
    private Vector3 currentOffset;

    void Start()
    {
        Debug.Log($"📘 [{this.GetHashCode()}] FloatingCompanion: Я родился! Иду на стенд.");
        GoToStand();

        if (bookStand != null)
        {
            transform.position = bookStand.position;
            transform.rotation = bookStand.rotation;
        }
    }

    public void GoToPlayer()
    {
        Debug.Log($"📘 [{this.GetHashCode()}] FloatingCompanion: ПОЛУЧЕН ПРИКАЗ ЛЕТЕТЬ К ИГРОКУ!");
        currentTarget = playerCamera;
        currentOffset = shoulderOffset;
        isOnStand = false;
    }

    public void GoToStand()
    {
        Debug.Log($"📘 [{this.GetHashCode()}] FloatingCompanion: ПОЛУЧЕН ПРИКАЗ ЛЕТЕТЬ НА СТЕНД!");
        currentTarget = bookStand;
        currentOffset = Vector3.zero;
        isOnStand = true;
    }

    void Update()
    {
        if (currentTarget == null) return;

        Vector3 targetPosition = currentTarget.position
                                 + currentTarget.right * currentOffset.x
                                 + currentTarget.up * currentOffset.y
                                 + currentTarget.forward * currentOffset.z;

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, currentTarget.rotation, Time.deltaTime * smoothSpeed);
    }
}