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
    [SerializeField] private GameObject hiloRitual;

    private static readonly string[] Nombres = { "Sota", "Mika", "Emi", "Rei", "Haru" };
    private static readonly string[] Orden = { "Emi", "Haru", "Rei", "Mika" };
    private readonly List<string> nombresElegidos = new List<string>(4);
    private enum Estado { Explorar, Ritual, Salida, Final }
    private Estado estado;

    private string mensaje;
    private float hasta;
    private GUIStyle titulo, texto, ranura, boton;
    private enum VistaPista { Ninguna, Foto, Nota }
    private VistaPista pistaActiva;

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
        pistaActiva = VistaPista.Ninguna;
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

        if (teclado.tabKey.wasPressedThisFrame)
        {
            pistaActiva = pistaActiva == VistaPista.Ninguna ? VistaPista.Foto : VistaPista.Ninguna;
            return;
        }
        if (teclado.escapeKey.wasPressedThisFrame)
        {
            Volver();
            return;
        }
        if (pistaActiva != VistaPista.Ninguna)
            return;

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

    private void Volver()
    {
        if (pistaActiva != VistaPista.Ninguna)
        {
            pistaActiva = VistaPista.Ninguna;
            return;
        }
        estado = Estado.Explorar;
        mensaje = null;
        Controles(true);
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
        hiloRitual.SetActive(false);
        estado = Estado.Salida;
        Controles(true);
        Avisar("El hilo se soltó. Cruza la puerta de salida.", 8f);
    }

    private void Controles(bool activos)
    {
        movimiento.enabled = camara.enabled = linterna.enabled = activos;
        if (activos) interaccion.Reanudar();
        else interaccion.enabled = false;
        Cursor.lockState = activos ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !activos;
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
        texto ??= new GUIStyle(GUI.skin.label) { fontSize = 21, wordWrap = true };
        ranura ??= new GUIStyle(GUI.skin.label) { fontSize = 24, alignment = TextAnchor.MiddleCenter };
        boton ??= new GUIStyle(GUI.skin.button) { fontSize = 19 };
        Matrix4x4 anterior = GUI.matrix;
        Color colorAnterior = GUI.color;
        float escala = Mathf.Min(Screen.width / 920f, Screen.height / 510f);
        var centro = new Vector3((Screen.width - 920f * escala) / 2f, (Screen.height - 510f * escala) / 2f, 0f);
        GUI.matrix = Matrix4x4.TRS(centro, Quaternion.identity, Vector3.one * escala);
        GUI.color = new Color(.045f, .067f, .074f, .98f);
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
            Pintar(new Rect(0, 0, 920, 3), new Color(.56f, .20f, .24f));
            if (pistaActiva == VistaPista.Ninguna) DibujarRitual();
            else DibujarPistas();
        }

        GUI.color = colorAnterior;
        GUI.matrix = anterior;
    }

    private void DibujarRitual()
    {
        GUI.Label(new Rect(45, 30, 830, 66), "La última campanada", titulo);
        GUI.Label(new Rect(45, 101, 830, 42), "Pronuncia en orden los nombres de quienes se quedaron.", texto);

        for (int i = 0; i < Orden.Length; i++)
        {
            var zona = new Rect(45 + i * 210, 157, 200, 63);
            bool elegida = i < nombresElegidos.Count;
            Pintar(zona, elegida ? new Color(.37f, .16f, .21f) : new Color(.16f, .15f, .17f));
            GUI.Label(zona, elegida ? nombresElegidos[i] : "—", ranura);
        }

        bool previo = GUI.enabled;
        for (int i = 0; i < Nombres.Length; i++)
        {
            GUI.enabled = previo && nombresElegidos.Count < Orden.Length && !nombresElegidos.Contains(Nombres[i]);
            if (GUI.Button(new Rect(45 + i * 168, 240, 157, 45), $"[{i+1}] {Nombres[i]}", boton))
                Elegir(i);
        }
        GUI.enabled = previo;

        if (GUI.Button(new Rect(45, 368, 190, 45), "Borrar selección", boton))
        {
            nombresElegidos.Clear();
            mensaje = null;
        }
        if (GUI.Button(new Rect(251, 368, 190, 45), "Confirmar", boton)) Confirmar();
        if (GUI.Button(new Rect(458, 368, 226, 45), "Consultar pistas [Tab]", boton))
            pistaActiva = VistaPista.Foto;
        if (GUI.Button(new Rect(701, 368, 174, 45), "Volver [Esc]", boton)) Volver();
        GUI.color = new Color(1f, .65f, .66f);
        GUI.Label(new Rect(45, 304, 830, 52), mensaje ?? "", texto);
        GUI.color = Color.white;
        GUI.Label(new Rect(45, 440, 830, 32), "Enter confirma. Retroceso quita el último nombre.", texto);
    }

    private void DibujarPistas()
    {
        string encabezado = pistaActiva == VistaPista.Foto ? "Fotografía de 1998" : "Nota de Rei";
        GUI.Label(new Rect(45, 25, 830, 65), encabezado, titulo);
        if (pistaActiva == VistaPista.Foto)
            GUI.DrawTexture(new Rect(45, 91, 830, 338), pistas.Foto, ScaleMode.ScaleToFit);
        else
            GUI.Label(new Rect(45, 114, 810, 302), LecturaNota.TextoDeLaNota, texto);

        if (GUI.Button(new Rect(45, 443, 150, 43), "Fotografía", boton)) pistaActiva = VistaPista.Foto;
        if (GUI.Button(new Rect(213, 443, 150, 43), "Nota de Rei", boton)) pistaActiva = VistaPista.Nota;
        if (GUI.Button(new Rect(609, 443, 266, 43), "Volver al ritual [Tab]", boton)) Volver();
    }

    private static void Pintar(Rect rectangulo, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rectangulo, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}
