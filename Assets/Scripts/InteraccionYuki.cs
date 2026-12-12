using UnityEngine;
using UnityEngine.InputSystem;

public sealed class InteraccionYuki : MonoBehaviour
{
    [SerializeField] private Transform origen;
    [SerializeField] private float alcance = 2.5f;
    private ObjetoInteractivo enfocado;
    private GUIStyle estilo;
    private int fotogramaReanudado = -1;

    public void Reanudar()
    {
        fotogramaReanudado = Time.frameCount;
        enabled = true;
    }

    private void LateUpdate()
    {
        enfocado = null;
        if (Time.frameCount == fotogramaReanudado || Cursor.lockState != CursorLockMode.Locked)
            return;

        if (!Physics.Raycast(origen.position, origen.forward, out RaycastHit impacto,
            alcance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return;

        enfocado = impacto.collider.GetComponent<ObjetoInteractivo>();
        if (enfocado && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            enfocado.Usar();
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
