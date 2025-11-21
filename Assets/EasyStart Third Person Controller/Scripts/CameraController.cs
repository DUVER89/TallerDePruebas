using UnityEngine;
using UnityEngine.InputSystem;

public class ControlCamara : MonoBehaviour
{
    [Header("Opciones de cámara")]
    public bool clicParaMoverCamara = false;

    public bool puedeHacerZoom = true;

    [Tooltip("Sensibilidad del joystick (giro en grados por segundo).")]
    public float sensibilidadJoystick = 180f;

    [Tooltip("Sensibilidad del mouse (multiplicador del delta del mouse).")]
    public float sensibilidadMouse = 2f;

    [Tooltip("Límites de rotación vertical de la cámara")]
    public Vector2 limiteRotacion = new Vector2(-45, 40);

    float rotacionX;
    float rotacionY;
    float offsetAltura;

    Transform jugador;

    void Start()
    {
        jugador = GameObject.FindWithTag("Player").transform;
        offsetAltura = transform.position.y;

        if (!clicParaMoverCamara)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        // Mantener posición sobre el jugador
        transform.position = jugador.position + new Vector3(0, offsetAltura, 0);

        // Zoom
        if (puedeHacerZoom && Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (scroll != 0f)
                Camera.main.fieldOfView -= scroll * 2f;
        }

        // Si requiere clic derecho y no está presionado → no mover cámara
        if (clicParaMoverCamara && Mouse.current != null)
        {
            if (!Mouse.current.rightButton.isPressed)
                return;
        }

        // Obtener entrada combinada
        Vector2 entrada = ObtenerMovimientoCamaraCorregido();

        // Aplicar rotación
        rotacionX += entrada.x;
        rotacionY -= entrada.y;

        rotacionY = Mathf.Clamp(rotacionY, limiteRotacion.x, limiteRotacion.y);

        transform.rotation = Quaternion.Euler(rotacionY, rotacionX, 0);
    }

    /// <summary>
    /// Combina joystick + mouse correctamente.
    /// Mouse tiene prioridad si se está moviendo.
    /// </summary>
    Vector2 ObtenerMovimientoCamaraCorregido()
    {
        Vector2 entradaFinal = Vector2.zero;

        // 1️⃣ Mouse → prioridad si se está moviendo
        if (Mouse.current != null)
        {
            Vector2 deltaMouse = Mouse.current.delta.ReadValue();

            if (deltaMouse.sqrMagnitude > 0.1f)  // si realmente se mueve
            {
                entradaFinal = deltaMouse * sensibilidadMouse * Time.deltaTime * 10f;
                return entradaFinal;
            }
        }

        // 2️⃣ Joystick → solo si el mouse NO se está moviendo
        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.rightStick.ReadValue();

            if (stick.sqrMagnitude > 0.01f)
            {
                entradaFinal = stick * sensibilidadJoystick * Time.deltaTime;
            }
        }

        return entradaFinal;
    }
}
