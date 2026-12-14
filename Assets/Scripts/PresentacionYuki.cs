using UnityEngine;

public sealed class PresentacionYuki : MonoBehaviour
{
    [SerializeField] private MovimientoYuki movimiento;
    [SerializeField] private GameObject modeloExterior;
    [SerializeField] private Transform mano;
    private Animator animador;
    private Vector3 centroMano;
    private float fase;
    private static readonly int Caminando = Animator.StringToHash("Caminando");

    private void Awake()
    {
        centroMano = mano.localPosition;
        animador = modeloExterior.GetComponentInChildren<Animator>(true);
        var controlador = Resources.Load<RuntimeAnimatorController>("YukiLocomocion");
        if (animador && animador.isHuman && controlador)
        {
            animador.applyRootMotion = false;
            animador.runtimeAnimatorController = controlador;
        }
    }

    private void LateUpdate()
    {
        bool camina = movimiento.EnMarcha;
        if (animador && animador.isActiveAndEnabled && animador.isHuman && animador.runtimeAnimatorController)
            animador.SetBool(Caminando, camina);

        if (camina) fase += Time.deltaTime * 9f;
        Vector3 offset = camina
            ? new Vector3(Mathf.Sin(fase * .5f) * .007f, Mathf.Cos(fase) * .009f, 0f)
            : Vector3.zero;
        mano.localPosition = Vector3.Lerp(mano.localPosition, centroMano + offset, Time.deltaTime * 12f);
    }
}
