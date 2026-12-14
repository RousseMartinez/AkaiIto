using UnityEngine;

public sealed class HudAkai : MonoBehaviour
{
    [SerializeField] private LecturaNota pistas;
    [SerializeField] private ProgresoNudos nudos;
    [SerializeField] private PersecucionRei rei;
    [SerializeField] private RitualFinal ritual;
    [SerializeField] private InteraccionYuki interaccion;
    private GUIStyle etiqueta, texto;

    private string Objetivo()
    {
        if (ritual.PuertaLiberada) return "Cruza la puerta de salida";
        if (rei.Persiguiendo) return "Corre al archivo  [Shift]";
        if ((pistas.EstadoGuardado & 2) == 0) return "Examina la fotografía del aula 3-B";
        if (nudos.Unidos == 0) return "Sal al pasillo y une el primer nudo";
        if (!pistas.TodasRecogidas) return "Busca las pistas en la enfermería";
        if (nudos.Unidos == 1) return "Une el segundo nudo en el pasillo";
        if (!nudos.Completados) return "Une el tercer nudo en el archivo";
        return "Examina el altar";
    }

    private void OnGUI()
    {
        if (!interaccion.enabled) return;

        etiqueta ??= new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold };
        texto ??= new GUIStyle(GUI.skin.label) { fontSize = 18 };
        Matrix4x4 anterior = GUI.matrix;
        Color color = GUI.color;
        float escala = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        var centro = new Vector3((Screen.width - 1280f * escala) / 2f,
            (Screen.height - 720f * escala) / 2f, 0f);
        GUI.matrix = Matrix4x4.TRS(centro, Quaternion.identity, Vector3.one * escala);
        Fondo(new Rect(26, 26, 412, 65), new Color(.048f, .061f, .069f, .89f));
        Fondo(new Rect(0, 644, 1280, 76), new Color(.025f, .034f, .042f, .82f));
        GUI.color = new Color(.96f, .51f, .55f);
        GUI.Label(new Rect(40, 29, 350, 25), "OBJETIVO", etiqueta);
        GUI.Label(new Rect(258, 658, 235, 30), $"NUDOS {nudos.Unidos}/3", etiqueta);
        GUI.color = Color.white;
        GUI.Label(new Rect(40, 51, 386, 32), Objetivo(), texto);
        int datos = pistas.EstadoGuardado;
        int cantidad = ((datos & 1) != 0 ? 1 : 0) + ((datos & 2) != 0 ? 1 : 0) + ((datos & 4) != 0 ? 1 : 0);
        GUI.Label(new Rect(27, 656, 215, 27), $"PISTAS {cantidad}/3", etiqueta);
        GUI.Label(new Rect(27, 681, 222, 27), "[Tab] Consultar pistas", texto);
        GUI.Label(new Rect(990, 670, 275, 29), "[F] Linterna   [V] Cambiar cámara", etiqueta);
        GUI.color = color;
        GUI.matrix = anterior;
    }

    private static void Fondo(Rect zona, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(zona, Texture2D.whiteTexture);
    }
}
