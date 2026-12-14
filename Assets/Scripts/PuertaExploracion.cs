using UnityEngine;

public sealed class PuertaExploracion : MonoBehaviour
{
    [SerializeField] private Transform hoja;
    [SerializeField] private AudioSource audioPuerta;
    [SerializeField] private Vector3 desplazamiento = new Vector3(0f, 0f, -1.75f);
    [SerializeField] private float velocidad = 3.7f;
    private Vector3 destino;
    private bool abriendo;
    private bool abierta;

    public void Abrir()
    {
        if (abriendo || abierta)
            return;

        destino = hoja.localPosition + desplazamiento;
        abriendo = true;
        audioPuerta.Play();
    }

    private void Update()
    {
        if (!abriendo)
            return;

        hoja.localPosition = Vector3.MoveTowards(hoja.localPosition, destino, velocidad * Time.deltaTime);
        if ((hoja.localPosition - destino).sqrMagnitude > .0001f)
            return;

        hoja.gameObject.SetActive(false);
        abierta = true;
        abriendo = false;
    }
}
