using UnityEngine;
using UnityEngine.InputSystem;

public sealed class InteraccionYuki : MonoBehaviour
{
    [SerializeField] private Transform origen;
    [SerializeField] private float alcance = 2.5f;
    private ObjetoInteractivo enfocado;
    private Collider ultimoCollider;
    private GUIStyle estilo;
    private int fotogramaReanudado = -1;

    public void Reanudar()
    {
        fotogramaReanudado = Time.frameCount;
        enabled = true;
    }

    private void LateUpdate()
    {
        if (Time.frameCount == fotogramaReanudado || Cursor.lockState != CursorLockMode.Locked)
        {
            LimpiarEnfoque();
            return;
        }

        if (!Physics.Raycast(origen.position, origen.forward, out RaycastHit impacto,
            alcance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            LimpiarEnfoque();
            return;
        }

        // El raycast sigue la mirada. Solo buscamos el componente al cambiar de collider.
        if (impacto.collider != ultimoCollider)
        {
            ultimoCollider = impacto.collider;
            enfocado = ultimoCollider.GetComponent<ObjetoInteractivo>();
        }

        var teclado = Keyboard.current;
        if (enfocado && teclado != null && teclado.eKey.wasPressedThisFrame)
            enfocado.Usar();
    }

    private void OnDisable() => LimpiarEnfoque();

    private void LimpiarEnfoque()
    {
        ultimoCollider = null;
        enfocado = null;
    }

    private void OnGUI()
    {
        if (!enfocado)
            return;

        estilo ??= new GUIStyle(GUI.skin.box) { fontSize = 19, alignment = TextAnchor.MiddleCenter };
        GUI.Box(new Rect(Screen.width / 2f - 140f, Screen.height * .62f, 280f, 38f),
            "[E] " + enfocado.Indicacion, estilo);
    }
}
