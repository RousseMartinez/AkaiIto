using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class MovimientoYuki : MonoBehaviour
{
    [SerializeField] float caminar = 2.5f;
    [SerializeField] float correr = 4.3f;
    CharacterController controlador;
    float velocidadVertical;
    public bool EnMarcha { get; private set; }

    void OnDisable() => EnMarcha = false;

    void Awake() => controlador = GetComponent<CharacterController>();

    void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null || Cursor.lockState != CursorLockMode.Locked) return;

        float horizontal = (teclado.dKey.isPressed ? 1 : 0) - (teclado.aKey.isPressed ? 1 : 0);
        float vertical = (teclado.wKey.isPressed ? 1 : 0) - (teclado.sKey.isPressed ? 1 : 0);
        Vector3 direccion = Vector3.ClampMagnitude(transform.right * horizontal + transform.forward * vertical, 1f);
        float velocidad = teclado.leftShiftKey.isPressed || teclado.rightShiftKey.isPressed ? correr : caminar;
        if (controlador.isGrounded && velocidadVertical < 0f) velocidadVertical = -2f;
        velocidadVertical += Physics.gravity.y * Time.deltaTime;
        Vector3 antes = transform.position;
        controlador.Move((direccion * velocidad + Vector3.up * velocidadVertical) * Time.deltaTime);
        Vector3 avance = transform.position - antes;
        avance.y = 0f;
        EnMarcha = controlador.isGrounded && avance.sqrMagnitude > .000004f;
    }
}
