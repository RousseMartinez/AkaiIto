using UnityEngine;
using UnityEngine.InputSystem;

public sealed class LecturaNota : MonoBehaviour
{
    [SerializeField] private MovimientoYuki movimiento;
    [SerializeField] private CamaraYuki camara;
    [SerializeField] private InteraccionYuki interaccion;
    [SerializeField] private LinternaYuki linterna;

    private bool abierta;
    private int fotogramaApertura;
    private GUIStyle titulo;
    private GUIStyle cuerpo;
    private GUIStyle pie;

    public void Abrir()
    {
        if (abierta)
            return;

        abierta = true;
        fotogramaApertura = Time.frameCount;
        interaccion.enabled = false;
        movimiento.enabled = false;
        camara.enabled = false;
        linterna.enabled = false;
    }

    private void Update()
    {
        var teclado = Keyboard.current;
        if (!abierta || Time.frameCount == fotogramaApertura || teclado == null ||
            !teclado.eKey.wasPressedThisFrame)
            return;

        abierta = false;
        interaccion.Reanudar();
        movimiento.enabled = true;
        camara.enabled = true;
        linterna.enabled = true;
    }

    private void OnGUI()
    {
        if (!abierta)
            return;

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
        GUI.Label(new Rect(96f, 78f, 800f, 64f), "Nota de Rei", titulo);
        GUI.Label(new Rect(96f, 164f, 800f, 326f),
            "Después del primer ensayo, Sota salió antes de que sonara la primera campanada. " +
            "Los otros cuatro se quedaron. Una campanada por cada nombre.\n\n" +
            "Si tienes que abrir la salida, di sus nombres en el orden de la foto, de izquierda a derecha. " +
            "Di solo los de quienes se quedaron.", cuerpo);
        GUI.Label(new Rect(96f, 496f, 800f, 46f), "[E] Volver", pie);
        GUI.color = colorAnterior;
        GUI.matrix = anterior;
    }
}
