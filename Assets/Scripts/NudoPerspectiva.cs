using UnityEngine;

public sealed class NudoPerspectiva : MonoBehaviour
{
    [SerializeField] private Transform marca;
    [SerializeField] private Transform arcoCercano;
    [SerializeField] private Transform arcoLejano;
    [SerializeField] private float tolerancia = .04f;

    public bool EstaCerca(Camera camara)
    {
        Vector3 diferencia = camara.transform.position - marca.position;
        diferencia.y = 0f;
        return diferencia.sqrMagnitude < 2.4f * 2.4f;
    }

    public bool EstaAlineado(Camera camara)
    {
        Vector3 cerca = camara.WorldToViewportPoint(arcoCercano.position);
        Vector3 lejos = camara.WorldToViewportPoint(arcoLejano.position);
        if (cerca.z < .35f || lejos.z < .65f)
            return false;

        var puntoCerca = new Vector2(cerca.x, cerca.y);
        var puntoLejos = new Vector2(lejos.x, lejos.y);
        if (Vector2.Distance(puntoCerca, puntoLejos) > tolerancia ||
            Vector2.Distance(puntoCerca, new Vector2(.5f, .5f)) > .09f)
            return false;

        Vector3 diferencia = camara.transform.position - marca.position;
        diferencia.y = 0f;
        if (diferencia.sqrMagnitude > .45f * .45f)
            return false;

        return !Physics.Linecast(camara.transform.position, arcoLejano.position,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}
