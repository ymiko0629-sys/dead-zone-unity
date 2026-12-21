using UnityEngine;

public class NpcCharacter : MonoBehaviour
{
    public string displayName;
    public Transform head;
    public Transform body;
    public float lookRange = 4.5f;
    public float headTurnSpeed = 3f;

    private float baseYaw;
    private float headYaw;
    private float phase;
    private Transform player;

    private void Start()
    {
        baseYaw = transform.eulerAngles.y;
        phase = Random.value * 10f;
        MobilePlayerController playerController = FindObjectOfType<MobilePlayerController>();
        if (playerController != null) player = playerController.transform;
    }

    private void Update()
    {
        if (body != null)
        {
            Vector3 position = body.localPosition;
            position.y = Mathf.Sin((Time.time + phase) * 1.1f) * 0.008f;
            body.localPosition = position;
        }

        float targetYaw = 0f;
        if (player != null && head != null)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.04f && toPlayer.magnitude < lookRange)
            {
                float angle = Quaternion.LookRotation(toPlayer).eulerAngles.y;
                targetYaw = Mathf.Clamp(Mathf.DeltaAngle(baseYaw, angle), -65f, 65f);
            }
        }

        headYaw = Mathf.LerpAngle(headYaw, targetYaw, Time.deltaTime * headTurnSpeed);
        if (head != null) head.localRotation = Quaternion.Euler(0f, headYaw, 0f);
    }
}
