using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class RitualFinal : MonoBehaviour
{
    [SerializeField] private ProgresoNudos nudos;
    [SerializeField] private LecturaNota pistas;
    [SerializeField] private PuertaFinal puerta;
    [SerializeField] private BoxCollider salida;
    [SerializeField] private MovimientoYuki movimiento;
    [SerializeField] private CamaraYuki camara;
    [SerializeField] private InteraccionYuki interaccion;
    [SerializeField] private LinternaYuki linterna;

    private static readonly string[] Nombres = { "Sota", "Mika", "Emi", "Rei", "Haru" };
    private static readonly string[] Orden = { "Emi", "Haru", "Rei", "Mika" };
    private readonly List<string> nombresElegidos = new List<string>(4);
    private enum Estado { Explorar, Ritual, Salida, Final }
    private Estado estado;

    private string mensaje;
    private float hasta;
    private GUIStyle titulo, texto;

    public bool PuertaLiberada => estado == Estado.Salida;
    public bool PartidaTerminada => estado == Estado.Final;

    public void Examinar()
    {
        if (estado == Estado.Salida)
        {
            Avisar("La salida está detrás del altar. Cruza la puerta.");
            return;
        }
        if (estado != Estado.Explorar)
            return;
        if (!nudos.Completados || !pistas.TodasRecogidas)
        {
            Avisar("El altar necesita los tres nudos y las tres pistas.");
            return;
        }

        nombresElegidos.Clear();
        mensaje = null;
        estado = Estado.Ritual;
        Controles(false);
    }

    private void Update()
    {
        var teclado = Keyboard.current;
        if (estado == Estado.Salida && puerta.Abierta &&
            salida.bounds.Contains(movimiento.transform.position + Vector3.up * .5f))
        {
            estado = Estado.Final;
            Controles(false);
            return;
        }

        if (teclado == null)
            return;
        if (estado == Estado.Final && teclado.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }
        if (estado != Estado.Ritual)
            return;

        if (teclado.escapeKey.wasPressedThisFrame)
        {
            estado = Estado.Explorar;
            mensaje = null;
            Controles(true);
            return;
        }
        if (teclado.digit1Key.wasPressedThisFrame) Elegir(0);
        if (teclado.digit2Key.wasPressedThisFrame) Elegir(1);
        if (teclado.digit3Key.wasPressedThisFrame) Elegir(2);
        if (teclado.digit4Key.wasPressedThisFrame) Elegir(3);
        if (teclado.digit5Key.wasPressedThisFrame) Elegir(4);
        if (teclado.backspaceKey.wasPressedThisFrame && nombresElegidos.Count > 0)
            nombresElegidos.RemoveAt(nombresElegidos.Count - 1);
        if (teclado.enterKey.wasPressedThisFrame || teclado.numpadEnterKey.wasPressedThisFrame)
            Confirmar();
    }

    private void Elegir(int indice)
    {
        if (nombresElegidos.Count < Orden.Length && !nombresElegidos.Contains(Nombres[indice]))
        {
            nombresElegidos.Add(Nombres[indice]);
            mensaje = null;
        }
    }

    private void Confirmar()
    {
        if (nombresElegidos.Count != Orden.Length)
        {
            mensaje = "Elige cuatro nombres.";
            return;
        }
        for (int i = 0; i < Orden.Length; i++)
        {
            if (nombresElegidos[i] == Orden[i])
                continue;
            nombresElegidos.Clear();
            mensaje = "El hilo sigue tenso. Revisa el orden de la foto y la nota.";
            return;
        }
        puerta.Abrir();
        estado = Estado.Salida;
        Controles(true);
        Avisar("El hilo se soltó. Cruza la puerta de salida.", 8f);
    }

    private void Controles(bool activos)
    {
        movimiento.enabled = camara.enabled = linterna.enabled = activos;
        if (activos) interaccion.Reanudar();
        else interaccion.enabled = false;
    }

    private void Avisar(string contenido, float segundos = 4f)
    {
        mensaje = contenido;
        hasta = Time.unscaledTime + segundos;
    }

    private void OnGUI()
    {
        if (estado != Estado.Ritual && estado != Estado.Final)
        {
            if (!string.IsNullOrEmpty(mensaje) && Time.unscaledTime < hasta)
                GUI.Box(new Rect(Screen.width / 2f - 220f, Screen.height * .78f, 440f, 40f), mensaje);
            return;
        }

        titulo ??= new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold };
        texto ??= new GUIStyle(GUI.skin.label) { fontSize = 24, wordWrap = true };
        Matrix4x4 anterior = GUI.matrix;
        Color colorAnterior = GUI.color;
        float escala = Mathf.Min(Screen.width / 920f, Screen.height / 510f);
        var centro = new Vector3((Screen.width - 920f * escala) / 2f, (Screen.height - 510f * escala) / 2f, 0f);
        GUI.matrix = Matrix4x4.TRS(centro, Quaternion.identity, Vector3.one * escala);
        GUI.color = new Color(.11f, .07f, .09f, .97f);
        GUI.DrawTexture(new Rect(0, 0, 920, 510), Texture2D.whiteTexture);
        GUI.color = Color.white;

        if (estado == Estado.Final)
        {
            GUI.Label(new Rect(52, 65, 816, 68), "Akai Ito", titulo);
            GUI.Label(new Rect(52, 161, 816, 170),
                "La puerta cedió. Yuki salió al amanecer.\n\nPor primera vez desde 1998, nadie respondió al timbre.", texto);
            GUI.Label(new Rect(52, 398, 816, 65), "[R] Volver al menú", texto);
        }
        else
        {
            GUI.Label(new Rect(52, 34, 816, 68), "El último ritual", titulo);
            GUI.Label(new Rect(52, 112, 816, 76), "Llama a quienes se quedaron, en el orden de la fotografía.", texto);
            GUI.Label(new Rect(52, 192, 816, 54), "[1] Sota   [2] Mika   [3] Emi   [4] Rei   [5] Haru", texto);
            GUI.Label(new Rect(52, 260, 816, 70), nombresElegidos.Count == 0
                ? "Elige cuatro nombres" : string.Join("   →   ", nombresElegidos), texto);
            GUI.Label(new Rect(52, 339, 816, 70), mensaje ?? "", texto);
            GUI.Label(new Rect(52, 426, 816, 54), "[Enter] Confirmar     [Retroceso] Borrar     [Esc] Volver", texto);
        }

        GUI.color = colorAnterior;
        GUI.matrix = anterior;
    }
}
