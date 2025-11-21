using UnityEngine;
using UnityEngine.InputSystem;

public class ControlTerceraPersona : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float adicionCarrera = 3.5f;
    public float fuerzaSalto = 18f;
    public float tiempoSalto = 0.85f;
    public float gravedad = 9.8f;

    float tiempoSaltoTranscurrido = 0f;

    bool estaSaltando = false;
    bool estaCorriendo = false;
    bool estaAgachado = false;

    Vector2 movimiento;   // ← teclado o gamepad
    Vector2 mirar;        // ← mouse o stick derecho
    bool botonSalto;
    bool botonCorrer;
    bool botonAgachar;

    Animator animador;
    CharacterController cc;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        animador = GetComponent<Animator>();
    }

    void Update()
    {
        LeerEntradas();  // ← GAMEPAD + TECLADO en un solo método

        // Cambiar estado agachado
        if (botonAgachar)
            estaAgachado = !estaAgachado;

        // Animaciones
        if (cc.isGrounded && animador != null)
        {
            animador.SetBool("crouch", estaAgachado);

            float velocidadMinima = 0.9f;
            animador.SetBool("run", cc.velocity.magnitude > velocidadMinima);

            estaCorriendo = cc.velocity.magnitude > velocidadMinima && botonCorrer;
            animador.SetBool("sprint", estaCorriendo);
        }

        if (animador != null)
            animador.SetBool("air", !cc.isGrounded);

        // Saltar
        if (botonSalto && cc.isGrounded)
        {
            estaSaltando = true;
        }

        DetectarGolpeEnLaCabeza();
    }

    void FixedUpdate()
    {
        float adicionVelocidad = 0f;

        if (estaCorriendo)
            adicionVelocidad = adicionCarrera;

        if (estaAgachado)
            adicionVelocidad = -(velocidad * 0.5f);

        float dirX = movimiento.x * (velocidad + adicionVelocidad) * Time.deltaTime;
        float dirZ = movimiento.y * (velocidad + adicionVelocidad) * Time.deltaTime;
        float dirY = 0f;

        if (estaSaltando)
        {
            dirY = Mathf.SmoothStep(fuerzaSalto, fuerzaSalto * 0.3f, tiempoSaltoTranscurrido / tiempoSalto) * Time.deltaTime;

            tiempoSaltoTranscurrido += Time.deltaTime;

            if (tiempoSaltoTranscurrido >= tiempoSalto)
            {
                estaSaltando = false;
                tiempoSaltoTranscurrido = 0;
            }
        }

        dirY -= gravedad * Time.deltaTime;

        Vector3 adelante = Camera.main.transform.forward;
        Vector3 derecha = Camera.main.transform.right;

        adelante.y = 0;
        derecha.y = 0;

        adelante.Normalize();
        derecha.Normalize();

        adelante *= dirZ;
        derecha *= dirX;

        if (dirX != 0 || dirZ != 0)
        {
            float angulo = Mathf.Atan2(adelante.x + derecha.x, adelante.z + derecha.z) * Mathf.Rad2Deg;
            Quaternion rot = Quaternion.Euler(0, angulo, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, 0.15f);
        }

        Vector3 movimientoVertical = Vector3.up * dirY;
        Vector3 movimientoHorizontal = adelante + derecha;

        cc.Move(movimientoVertical + movimientoHorizontal);
    }

    // ------------------------------------------------------
    //  ENTRADAS GAMEPAD + TECLADO/MOUSE (INPUT SYSTEM)
    // ------------------------------------------------------
    void LeerEntradas()
    {
        // ----- Movimiento -----
        // Teclado: WASD / Flechas
        Vector2 tecladoMovimiento = Vector2.zero;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) tecladoMovimiento.y += 1;
            if (Keyboard.current.sKey.isPressed) tecladoMovimiento.y -= 1;
            if (Keyboard.current.aKey.isPressed) tecladoMovimiento.x -= 1;
            if (Keyboard.current.dKey.isPressed) tecladoMovimiento.x += 1;
        }

        // Gamepad: stick izquierdo
        Vector2 gamepadMovimiento = Vector2.zero;
        if (Gamepad.current != null)
            gamepadMovimiento = Gamepad.current.leftStick.ReadValue();

        // Se combinan ambos (prioridad al gamepad)
        movimiento = gamepadMovimiento.magnitude > 0.1f ? gamepadMovimiento : tecladoMovimiento;


        // ----- Mirar cámara -----
        Vector2 mouseDelta = Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
        Vector2 stickDerecho = Gamepad.current != null ? Gamepad.current.rightStick.ReadValue() : Vector2.zero;

        mirar = stickDerecho.magnitude > 0.1f ? stickDerecho : mouseDelta;


        // ----- Saltar -----
        bool saltoTeclado = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool saltoGamepad = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;

        botonSalto = saltoTeclado || saltoGamepad;


        // ----- Correr -----
        bool correrTeclado = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        bool correrGamepad = Gamepad.current != null && (
            Gamepad.current.leftStickButton.isPressed ||
            Gamepad.current.rightTrigger.ReadValue() > 0.5f
        );

        botonCorrer = correrTeclado || correrGamepad;


        // ----- Agacharse -----
        bool agacharTeclado = Keyboard.current != null && Keyboard.current.leftCtrlKey.wasPressedThisFrame;
        bool agacharGamepad = Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;

        botonAgachar = agacharTeclado || agacharGamepad;
    }

    void DetectarGolpeEnLaCabeza()
    {
        float distanciaGolpe = 1.1f;
        Vector3 centro = transform.TransformPoint(cc.center);
        float alturaChequeo = cc.height / 2f * distanciaGolpe;

        if (Physics.Raycast(centro, Vector3.up, alturaChequeo))
        {
            tiempoSaltoTranscurrido = 0;
            estaSaltando = false;
        }
    }
}
