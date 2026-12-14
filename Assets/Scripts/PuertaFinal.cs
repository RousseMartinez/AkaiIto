using UnityEngine;

public sealed class PuertaFinal : MonoBehaviour
{
    [SerializeField] private Transform hoja;
    [SerializeField] private float altura = 2.35f;
    [SerializeField] private float velocidad = 2.8f;
    private Vector3 destino;
    private bool abriendo;

    public bool Abierta { get; private set; }

    public void Abrir()
    {
        if (Abierta || abriendo)
            return;

        destino = hoja.localPosition + Vector3.up * altura;
        abriendo = true;
    }

    private void Update()
    {
        if (!abriendo)
            return;

        hoja.localPosition = Vector3.MoveTowards(hoja.localPosition, destino, velocidad * Time.deltaTime);
        if ((hoja.localPosition - destino).sqrMagnitude > .0001f)
            return;

        hoja.gameObject.SetActive(false);
        Abierta = true;
        abriendo = false;
    }
}
