using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CamaraYuki : MonoBehaviour
{
    [SerializeField] Transform pivote;
    [SerializeField] Camera primera;
    [SerializeField] Camera tercera;
    [SerializeField] GameObject modelo;
    [SerializeField] float sensibilidad = .11f;
    [SerializeField] Vector3 posicionTrasera = new(.4f, .22f, -2.4f);
    bool vistaTrasera;
    float inclinacion;

    void Start() => CapturarCursor();

    void Update()
    {
        var teclado = Keyboard.current;
        var raton = Mouse.current;
        if (teclado != null && teclado.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (raton != null && raton.leftButton.wasPressedThisFrame) CapturarCursor();
            return;
        }

        if (raton != null)
        {
            Vector2 giro = raton.delta.ReadValue() * sensibilidad;
            transform.Rotate(0f, giro.x, 0f);
            inclinacion = Mathf.Clamp(inclinacion - giro.y, -65f, 65f);
            pivote.localRotation = Quaternion.Euler(inclinacion, 0f, 0f);
        }
        if (teclado != null && teclado.vKey.wasPressedThisFrame) vistaTrasera = !vistaTrasera;
    }

    void LateUpdate()
    {
        Vector3 desplazamiento = pivote.TransformDirection(posicionTrasera);
        float distancia = desplazamiento.magnitude;
        Vector3 direccion = desplazamiento.normalized;
        if (vistaTrasera && Physics.SphereCast(pivote.position, .16f, direccion, out var pared,
            distancia, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            distancia = Mathf.Max(0f, pared.distance - .08f);

        bool usarTercera = vistaTrasera && distancia > .85f;
        primera.enabled = !usarTercera;
        tercera.enabled = usarTercera;
        if (modelo.activeSelf != usarTercera) modelo.SetActive(usarTercera);
        if (usarTercera) tercera.transform.position = pivote.position + direccion * distancia;
    }

    void CapturarCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
