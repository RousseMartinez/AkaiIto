using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ProgresoNudos : MonoBehaviour
{
    [SerializeField] private Camera primeraPersona;
    [SerializeField] private Light linterna;
    [SerializeField] private InteraccionYuki interaccion;
    [SerializeField] private NudoPerspectiva[] nudos;

    private int unidos;
    private string indicacion;
    private GUIStyle estilo;

    public int Unidos => unidos;

    public bool Completados => unidos == nudos.Length;

    public void RestaurarDosNudos()
    {
        unidos = 2;
        for (int i = 0; i < nudos.Length; i++)
            nudos[i].gameObject.SetActive(i == unidos);
    }

    private void Start()
    {
        for (int i = 1; i < nudos.Length; i++)
            nudos[i].gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        indicacion = null;
        if (Completados || !interaccion.enabled || Cursor.lockState != CursorLockMode.Locked)
            return;

        var nudo = nudos[unidos];
        if (!nudo.EstaCerca(primeraPersona))
            return;

        if (!primeraPersona.enabled)
        {
            indicacion = "[V] Usa la primera persona para alinear";
            return;
        }

        if (!linterna.enabled)
        {
            indicacion = "[F] Enciende la linterna";
            return;
        }

        if (!nudo.EstaAlineado(primeraPersona))
        {
            indicacion = "Pisa la marca dorada y superpón los arcos";
            return;
        }

        indicacion = "[E] Unir nudo";
        var teclado = Keyboard.current;
        if (teclado == null || !teclado.eKey.wasPressedThisFrame)
            return;

        nudo.gameObject.SetActive(false);
        unidos++;
        if (!Completados)
            nudos[unidos].gameObject.SetActive(true);
        indicacion = null;
    }

    private void OnGUI()
    {
        if (!interaccion.enabled)
            return;

        GUI.Box(new Rect(18f, Screen.height - 94f, 190f, 34f), $"{unidos}/{nudos.Length} nudos");
        if (string.IsNullOrEmpty(indicacion))
            return;

        estilo ??= new GUIStyle(GUI.skin.box) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
        float ancho = Mathf.Min(430f, Screen.width);
        GUI.Box(new Rect((Screen.width - ancho) / 2f, Screen.height * .70f, ancho, 38f), indicacion, estilo);
    }
}
