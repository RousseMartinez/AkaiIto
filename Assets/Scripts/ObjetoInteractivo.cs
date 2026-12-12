using UnityEngine;
using UnityEngine.Events;

public sealed class ObjetoInteractivo : MonoBehaviour
{
    [SerializeField] private string indicacion = "Interactuar";
    [SerializeField] private UnityEvent alUsar = new();

    public string Indicacion => indicacion;

    public void Usar() => alUsar.Invoke();
}
