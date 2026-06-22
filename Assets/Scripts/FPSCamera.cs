using UnityEngine;
using UnityEngine.InputSystem;

public class FPSCamera : MonoBehaviour
{
    [Header("Referencias")]
    public Transform playerBody;

    [Header("Sensibilidad")]
    public float sensitivity = 0.2f;

    [Header("Limite vertical")]
    public float minPitch = -80f;
    public float maxPitch = 80f;

    [Header("Suavizado")]
    [Range(0.01f, 0.2f)]
    public float smoothTime = 0.05f;

    private float yaw;
    private float pitch;
    private float smoothYaw;
    private float smoothPitch;
    private float yawVelocity;
    private float pitchVelocity;

    void Start()
    {
        // Buscar el player root (sube hasta encontrar el padre sin padre o con Rigidbody)
        if (playerBody == null)
        {
            Transform current = transform;
            while (current.parent != null)
            {
                current = current.parent;
                if (current.GetComponent<Rigidbody>() != null)
                {
                    playerBody = current;
                    break;
                }
            }
        }

        // Posición correcta: en el Head, sin offset
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        HidePlayerBodyFromCamera();
        LockCursor();

        // Sincronizar rotación inicial
        yaw = playerBody != null ? playerBody.eulerAngles.y : 0f;
        pitch = 0f;
        smoothYaw = yaw;
        smoothPitch = pitch;
    }

    void Update()
    {
        HandleCursorLock();

        if (Cursor.lockState != CursorLockMode.Locked) return;

        // Input del ratón
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float mouseX = mouseDelta.x * sensitivity;
        float mouseY = mouseDelta.y * sensitivity;

        // Yaw: rotación horizontal del cuerpo completo (Player root)
        yaw += mouseX;

        // Pitch: rotación vertical (cabeza arriba/abajo)
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Suavizado
        smoothYaw = Mathf.SmoothDampAngle(smoothYaw, yaw, ref yawVelocity, smoothTime);
        smoothPitch = Mathf.SmoothDampAngle(smoothPitch, pitch, ref pitchVelocity, smoothTime);

        // SOLO rota el cuerpo del player (horizontal)
        if (playerBody != null)
            playerBody.rotation = Quaternion.Euler(0f, smoothYaw, 0f);

        // La cámara SOLO rota en pitch local (arriba/abajo)
        // El padre (Head) maneja el yaw, la cámara solo pitch
        transform.localRotation = Quaternion.Euler(smoothPitch, 0f, 0f);
    }

    void HandleCursorLock()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            UnlockCursor();
        else if (Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            LockCursor();
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void HidePlayerBodyFromCamera()
    {
        if (playerBody == null) return;

        int layer = LayerMask.NameToLayer("PlayerBody");
        if (layer < 0)
        {
            var cam = GetComponent<Camera>();
            if (cam != null) cam.nearClipPlane = 0.1f;
            return;
        }

        foreach (Transform t in playerBody.GetComponentsInChildren<Transform>(true))
        {
            if (t == playerBody) continue;
            if (t.GetComponent<Camera>() != null) continue;
            if (t == transform) continue;
            t.gameObject.layer = layer;
        }

        var camera = GetComponent<Camera>();
        if (camera != null)
            camera.cullingMask &= ~(1 << layer);
    }
}