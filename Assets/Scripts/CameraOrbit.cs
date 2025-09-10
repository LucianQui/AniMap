using UnityEngine;

public class OrbitalCamera : MonoBehaviour
{
    public Transform target;         // El jugador
    public float distance = 5.0f;    // Distancia de la cámara al jugador
    public float xSpeed = 120.0f;    // Velocidad de rotación horizontal
    public float ySpeed = 80.0f;     // Velocidad de rotación vertical

    public float yMinLimit = -20f;   // Límite inferior de rotación vertical
    public float yMaxLimit = 80f;    // Límite superior de rotación vertical

    public float smoothTime = 0.2f;  // Suavidad del movimiento

    private float x = 0.0f;
    private float y = 0.0f;
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;

        // Opcional: bloquear el cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (target)
        {
            x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
            y -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;

            y = Mathf.Clamp(y, yMinLimit, yMaxLimit);

            Quaternion rotation = Quaternion.Euler(y, x, 0);
            Vector3 desiredPosition = rotation * new Vector3(0.0f, 0.0f, -distance) + target.position;

            transform.rotation = rotation;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
        }
    }
}

