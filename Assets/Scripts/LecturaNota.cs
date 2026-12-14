using UnityEngine;
using UnityEngine.InputSystem;

public sealed class LecturaNota : MonoBehaviour
{
    [SerializeField] private MovimientoYuki movimiento;
    [SerializeField] private CamaraYuki camara;
    [SerializeField] private InteraccionYuki interaccion;
    [SerializeField] private LinternaYuki linterna;

    [SerializeField] private Texture2D foto;
    [SerializeField] private GameObject campanilla;
    [SerializeField] private AudioSource sonidoCampanilla;

    private enum Vista { Cerrada, Nota, Foto, Registro }
    private Vista vista;
    private bool tieneNota, tieneFoto, tieneCampanilla;
    public int EstadoGuardado => (tieneNota ? 1 : 0) | (tieneFoto ? 2 : 0) | (tieneCampanilla ? 4 : 0);

    public void RestaurarPistas(int estado)
    {
        tieneNota = (estado & 1) != 0;
        tieneFoto = (estado & 2) != 0;
        tieneCampanilla = (estado & 4) != 0;
        campanilla.SetActive(!tieneCampanilla);
    }

    public bool TodasRecogidas => tieneNota && tieneFoto && tieneCampanilla;
    private int fotogramaApertura;
    private GUIStyle titulo;
    private GUIStyle cuerpo;
    private GUIStyle pie;

    public void Abrir()
    {
        tieneNota = true;
        AbrirPanel(Vista.Nota);
    }

    public void AbrirFoto()
    {
        tieneFoto = true;
        AbrirPanel(Vista.Foto);
    }

    public void RecogerCampanilla()
    {
        if (tieneCampanilla)
            return;

        tieneCampanilla = true;
        sonidoCampanilla.Play();
        campanilla.SetActive(false);
    }

    private void AbrirPanel(Vista destino)
    {
        vista = destino;
        fotogramaApertura = Time.frameCount;
        interaccion.enabled = false;
        movimiento.enabled = false;
        camara.enabled = false;
        linterna.enabled = false;
    }

    private void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null || Time.frameCount == fotogramaApertura)
            return;

        if (vista == Vista.Cerrada)
        {
            if (interaccion.enabled && Cursor.lockState == CursorLockMode.Locked && teclado.tabKey.wasPressedThisFrame)
                AbrirPanel(Vista.Registro);
            return;
        }

        if (teclado.tabKey.wasPressedThisFrame || teclado.eKey.wasPressedThisFrame)
        {
            vista = Vista.Cerrada;
            interaccion.Reanudar();
            movimiento.enabled = true;
            camara.enabled = true;
            linterna.enabled = true;
            return;
        }

        if (teclado.digit1Key.wasPressedThisFrame && tieneFoto)
            vista = Vista.Foto;
        if (teclado.digit2Key.wasPressedThisFrame && tieneNota)
            vista = Vista.Nota;
    }

    private void OnGUI()
    {
        if (vista == Vista.Cerrada)
        {
            int pistas = (tieneFoto ? 1 : 0) + (tieneNota ? 1 : 0) + (tieneCampanilla ? 1 : 0);
            GUI.Box(new Rect(18f, Screen.height - 52f, 190f, 34f), $"{pistas}/3 pistas    [Tab] Registro");
            return;
        }

        titulo ??= new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold };
        cuerpo ??= new GUIStyle(GUI.skin.label) { fontSize = 29, wordWrap = true };
        pie ??= new GUIStyle(GUI.skin.label) { fontSize = 21 };

        Matrix4x4 anterior = GUI.matrix;
        Color colorAnterior = GUI.color;
        float escala = Mathf.Min(Screen.width / 1000f, Screen.height / 600f);
        var centro = new Vector3((Screen.width - 1000f * escala) / 2f,
            (Screen.height - 600f * escala) / 2f, 0f);
        GUI.matrix = Matrix4x4.TRS(centro, Quaternion.identity, Vector3.one * escala);
        GUI.color = new Color(.105f, .075f, .09f, .97f);
        GUI.DrawTexture(new Rect(40f, 35f, 920f, 530f), Texture2D.whiteTexture);
        GUI.color = Color.white;
        string encabezado = vista == Vista.Foto ? "Fotografía de 1998" :
            vista == Vista.Nota ? "Nota de Rei" : "Registro de pistas";
        GUI.Label(new Rect(96f, 60f, 800f, 64f), encabezado, titulo);

        if (vista == Vista.Foto)
            GUI.DrawTexture(new Rect(96f, 130f, 808f, 355f), foto, ScaleMode.ScaleToFit);
        else if (vista == Vista.Registro)
            GUI.Label(new Rect(96f, 164f, 800f, 326f),
                "Fotografía: " + (tieneFoto ? "encontrada" : "pendiente") + "\n\n" +
                "Nota de Rei: " + (tieneNota ? "encontrada" : "pendiente") + "\n\n" +
                "Campanilla: " + (tieneCampanilla ? "recogida" : "pendiente"), cuerpo);
        else
        GUI.Label(new Rect(96f, 164f, 800f, 326f),
            "Después del primer ensayo, Sota salió antes de que sonara la primera campanada. " +
            "Los otros cuatro se quedaron. Una campanada por cada nombre.\n\n" +
            "Si tienes que abrir la salida, di sus nombres en el orden de la foto, de izquierda a derecha. " +
            "Di solo los de quienes se quedaron.", cuerpo);
        string controles = (tieneFoto ? "[1] Foto     " : "") +
            (tieneNota ? "[2] Nota     " : "") + "[E / Tab] Volver";
        GUI.Label(new Rect(96f, 496f, 800f, 46f), controles, pie);
        GUI.color = colorAnterior;
        GUI.matrix = anterior;
    }
}
