using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public sealed class MenuPartida : MonoBehaviour
{
    [SerializeField] private Texture2D portada;
    [SerializeField] private MovimientoYuki movimiento;
    [SerializeField] private CamaraYuki camara;
    [SerializeField] private InteraccionYuki interaccion;
    [SerializeField] private LinternaYuki linterna;
    [SerializeField] private LecturaNota pistas;
    [SerializeField] private ProgresoNudos nudos;
    [SerializeField] private PersecucionRei persecucion;
    [SerializeField] private RitualFinal ritual;
    [SerializeField] private Transform puntoArchivo;

    private const string Volumen = "AkaiIto.Volumen";
    private const string Archivo = "AkaiIto.Archivo.V1";
    private enum Pantalla { Inicio, Introduccion, Jugando, Pausa, Opciones }
    private Pantalla pantalla, volverOpciones;
    private CharacterController yuki;
    private GUIStyle boton, titulo, texto;
    private bool guardadoEnEstaPartida;
    private int pistasGuardadas;
    private float mostrarGuardadoHasta;

    private void Awake()
    {
        yuki = movimiento.GetComponent<CharacterController>();
        AudioListener.volume = PlayerPrefs.GetFloat(Volumen, .8f);
        Cambiar(Pantalla.Inicio);
    }

    private void Update()
    {
        var teclado = Keyboard.current;
        if (teclado != null && teclado.escapeKey.wasPressedThisFrame)
        {
            if (pantalla == Pantalla.Jugando && interaccion.enabled)
                Cambiar(Pantalla.Pausa);
            else if (pantalla == Pantalla.Pausa)
                Cambiar(Pantalla.Jugando);
            else if (pantalla == Pantalla.Opciones)
                CerrarOpciones();
        }

        if (ritual.PartidaTerminada)
        {
            if (PlayerPrefs.HasKey(Archivo))
                BorrarPartida();
            return;
        }

        if (pantalla != Pantalla.Jugando || !persecucion.ASalvoEnArchivo)
            return;

        int estado = pistas.EstadoGuardado;
        if (!guardadoEnEstaPartida || estado != pistasGuardadas)
        {
            if (!guardadoEnEstaPartida)
                mostrarGuardadoHasta = Time.unscaledTime + 3f;
            guardadoEnEstaPartida = true;
            pistasGuardadas = estado;
            PlayerPrefs.SetInt(Archivo, estado);
            PlayerPrefs.Save();
        }
    }

    private void Cambiar(Pantalla destino)
    {
        pantalla = destino;
        bool jugando = destino == Pantalla.Jugando;
        Time.timeScale = jugando ? 1f : 0f;
        AudioListener.pause = !jugando;
        movimiento.enabled = camara.enabled = linterna.enabled = jugando;
        if (jugando)
            interaccion.Reanudar();
        else
            interaccion.enabled = false;
        Cursor.lockState = jugando ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !jugando;
    }

    private void Continuar()
    {
        pistasGuardadas = PlayerPrefs.GetInt(Archivo);
        pistas.RestaurarPistas(pistasGuardadas);
        nudos.RestaurarDosNudos();
        persecucion.RestaurarRefugio();

        yuki.enabled = false;
        yuki.transform.SetPositionAndRotation(puntoArchivo.position, puntoArchivo.rotation);
        yuki.enabled = true;
        guardadoEnEstaPartida = true;
        Cambiar(Pantalla.Jugando);
    }

    private static void BorrarPartida()
    {
        PlayerPrefs.DeleteKey(Archivo);
        PlayerPrefs.Save();
    }

    private void MostrarOpciones()
    {
        volverOpciones = pantalla;
        Cambiar(Pantalla.Opciones);
    }

    private void CerrarOpciones()
    {
        PlayerPrefs.Save();
        Cambiar(volverOpciones);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void OnApplicationQuit() => PlayerPrefs.Save();

    private void OnGUI()
    {
        if (pantalla == Pantalla.Jugando)
        {
            if (interaccion.enabled && Time.unscaledTime < mostrarGuardadoHasta)
                GUI.Box(new Rect(Screen.width - 212f, 18f, 194f, 34f), "Progreso guardado");
            return;
        }

        boton ??= new GUIStyle(GUI.skin.button) {
            fontSize = 24, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(24, 12, 0, 0)
        };
        titulo ??= new GUIStyle(GUI.skin.label) { fontSize = 44, fontStyle = FontStyle.Bold };
        texto ??= new GUIStyle(GUI.skin.label) { fontSize = 20 };
        var matrizAnterior = GUI.matrix;
        var colorAnterior = GUI.color;
        bool menuPrincipal = pantalla == Pantalla.Inicio ||
            (pantalla == Pantalla.Opciones && volverOpciones == Pantalla.Inicio);
        GUI.color = menuPrincipal ? Color.black : new Color(0.05f, 0.025f, 0.045f, .90f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        var origen = new Vector3((Screen.width - 1280f * escala) / 2f,
            (Screen.height - 720f * escala) / 2f, 0f);
        GUI.matrix = Matrix4x4.TRS(origen, Quaternion.identity, Vector3.one * escala);
        if (menuPrincipal && portada)
            GUI.DrawTexture(new Rect(0, 0, 1280, 720), portada, ScaleMode.ScaleToFit);

        if (pantalla == Pantalla.Inicio)
        {
            if (Boton(148, 286, "Nueva partida"))
            {
                BorrarPartida();
                Cambiar(Pantalla.Introduccion);
            }
            bool habilitado = GUI.enabled;
            GUI.enabled = PlayerPrefs.HasKey(Archivo);
            if (Boton(148, 352, "Continuar"))
                Continuar();
            GUI.enabled = habilitado;
            if (Boton(148, 418, "Opciones")) MostrarOpciones();
            if (Boton(148, 484, "Salir")) Application.Quit();
        }
        else if (pantalla == Pantalla.Introduccion)
        {
            var narracion = new GUIStyle(texto) { wordWrap = true, fontSize = 24 };
            GUI.Label(new Rect(330, 170, 650, 75), "Después del timbre", titulo);
            GUI.Label(new Rect(330, 262, 620, 122),
                "Cuando Yuki abrió los ojos, el aula estaba vacía. El reloj seguía detenido y en la escuela solo se oía la lluvia.", narracion);
            if (Boton(330, 428, "Levantarse")) Cambiar(Pantalla.Jugando);
        }
        else if (pantalla == Pantalla.Pausa)
        {
            GUI.Label(new Rect(460, 151, 360, 75), "Pausa", titulo);
            if (Boton(460, 248, "Reanudar")) Cambiar(Pantalla.Jugando);
            if (Boton(460, 314, "Opciones")) MostrarOpciones();
            if (Boton(460, 380, "Volver al menú"))
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            float x = menuPrincipal ? 148 : 460;
            GUI.Label(new Rect(x, 274, 360, 62), "Opciones", titulo);
            GUI.Label(new Rect(x, 352, 360, 40),
                "Volumen general   " + Mathf.RoundToInt(AudioListener.volume * 100f) + "%", texto);
            float volumen = GUI.HorizontalSlider(new Rect(x, 403, 340, 26), AudioListener.volume, 0, 1);
            if (!Mathf.Approximately(volumen, AudioListener.volume))
            {
                AudioListener.volume = volumen;
                PlayerPrefs.SetFloat(Volumen, volumen);
            }
            if (Boton(x, 475, "Volver")) CerrarOpciones();
        }
        GUI.matrix = matrizAnterior;
        GUI.color = colorAnterior;
    }

    private bool Boton(float x, float y, string nombre) =>
        GUI.Button(new Rect(x, y, 340, 54), nombre, boton);
}
