using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public sealed class PersecucionRei : MonoBehaviour
{
    [SerializeField] private AudioAkai audioAkai;
    [SerializeField] private ProgresoNudos nudos;
    [SerializeField] private MovimientoYuki movimiento;
    [SerializeField] private CamaraYuki camara;
    [SerializeField] private InteraccionYuki interaccion;
    [SerializeField] private LinternaYuki linterna;
    [SerializeField] private NavMeshAgent rei;
    [SerializeField] private BoxCollider pasillo;
    [SerializeField] private BoxCollider archivo;
    [SerializeField] private AudioSource sonido;

    private enum Estado { Espera, Persigue, Derrota, ASalvo }
    private Estado estado;
    private CharacterController yuki;
    private Animator animador;
    private NavMeshData datos;
    private NavMeshDataInstance malla;
    private Vector3 salidaRei, puntoReintento;
    private Quaternion giroReintento;
    private float espera;
    private float siguienteConsulta;
    private const float IntervaloRuta = .18f;
    private NavMeshQueryFilter filtroRei;

    private void Awake()
    {
        yuki = movimiento.GetComponent<CharacterController>();
        salidaRei = rei.transform.position;
        animador = rei.GetComponentInChildren<Animator>(true);
        if (animador)
        {
            animador.applyRootMotion = false;
            animador.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>("ReiPersecucion");
        }

        if (NavMesh.GetSettingsCount() == 0)
            return;

        var ajustes = NavMesh.GetSettingsByIndex(0);
        rei.agentTypeID = ajustes.agentTypeID;
        filtroRei = new NavMeshQueryFilter { agentTypeID = rei.agentTypeID, areaMask = rei.areaMask };
        var suelo = new NavMeshBuildSource {
            shape = NavMeshBuildSourceShape.Box,
            size = pasillo.size,
            transform = pasillo.transform.localToWorldMatrix * Matrix4x4.Translate(pasillo.center),
            area = 0
        };
        datos = NavMeshBuilder.BuildNavMeshData(ajustes,
            new System.Collections.Generic.List<NavMeshBuildSource> { suelo },
            new Bounds(pasillo.bounds.center, pasillo.bounds.size + Vector3.up * 5f),
            Vector3.zero, Quaternion.identity);
        if (datos)
            malla = NavMesh.AddNavMeshData(datos);
    }

    public bool Persiguiendo => estado == Estado.Persigue;
    public bool ASalvoEnArchivo => estado == Estado.ASalvo;

    public void RestaurarRefugio()
    {
        estado = Estado.ASalvo;
        OcultarRei();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            if (rei.enabled && rei.isOnNavMesh)
                rei.isStopped = true;
            return;
        }

        if (estado == Estado.Derrota)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                Reintentar();
            return;
        }

        if (estado == Estado.Espera && nudos.Unidos >= 2)
        {
            puntoReintento = yuki.transform.position;
            giroReintento = yuki.transform.rotation;
            Iniciar();
        }
        if (estado != Estado.Persigue)
            return;

        Vector3 objetivo = yuki.transform.position;
        if (archivo.bounds.Contains(objetivo + Vector3.up * .5f))
        {
            estado = Estado.ASalvo;
            OcultarRei();
            return;
        }

        bool enMovimiento = interaccion.enabled && Cursor.lockState == CursorLockMode.Locked;
        if (!enMovimiento || espera > 0f)
        {
            if (enMovimiento) espera -= Time.deltaTime;
            if (rei.enabled && rei.isOnNavMesh) rei.isStopped = true;
            Animar(false);
            return;
        }

        Vector3 destino = objetivo;
        destino.x = Mathf.Clamp(destino.x, pasillo.bounds.min.x + .3f, pasillo.bounds.max.x - .3f);
        destino.z = Mathf.Clamp(destino.z, pasillo.bounds.min.z + .3f, pasillo.bounds.max.z - .3f);
        destino.y = salidaRei.y;
        if (rei.enabled && rei.isOnNavMesh)
        {
            // El agente sigue la ruta actual mientras espera el siguiente cálculo.
            if (rei.isStopped) rei.isStopped = false;
            if (Time.time >= siguienteConsulta)
            {
                siguienteConsulta = Time.time + IntervaloRuta;
                if (BuscarPunto(destino, out var punto))
                    rei.SetDestination(punto.position);
            }
        }
        else
        {
            Vector3 giro = destino - rei.transform.position;
            if (giro.sqrMagnitude > .01f)
                rei.transform.rotation = Quaternion.LookRotation(giro);
            rei.transform.position = Vector3.MoveTowards(rei.transform.position, destino, rei.speed * Time.deltaTime);
        }

        Animar(true);
        if ((objetivo - rei.transform.position).sqrMagnitude < .95f * .95f &&
            !Physics.Linecast(rei.transform.position + Vector3.up, objetivo + Vector3.up,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            estado = Estado.Derrota;
            audioAkai.Golpe();
            OcultarRei();
            movimiento.enabled = camara.enabled = linterna.enabled = interaccion.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private bool BuscarPunto(Vector3 posicion, out NavMeshHit punto)
    {
        return NavMesh.SamplePosition(posicion, out punto, .65f, filtroRei);
    }

    private void Iniciar()
    {
        estado = Estado.Persigue;
        espera = .85f;
        siguienteConsulta = Time.time;
        rei.transform.SetPositionAndRotation(salidaRei, Quaternion.LookRotation(Vector3.back));
        rei.gameObject.SetActive(true);
        if (malla.valid && BuscarPunto(salidaRei, out var punto))
        {
            rei.transform.position = punto.position;
            rei.enabled = true;
        }
        sonido.Play();
    }

    private void Reintentar()
    {
        yuki.enabled = false;
        yuki.transform.SetPositionAndRotation(puntoReintento, giroReintento);
        yuki.enabled = true;
        movimiento.enabled = camara.enabled = linterna.enabled = true;
        interaccion.Reanudar();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Iniciar();
    }

    private void OcultarRei()
    {
        rei.enabled = false;
        rei.gameObject.SetActive(false);
    }

    private void Animar(bool corriendo)
    {
        if (animador && animador.isHuman && animador.runtimeAnimatorController)
            animador.SetBool("Corriendo", corriendo);
    }

    private void OnGUI()
    {
        if (estado == Estado.Persigue && interaccion.enabled)
            GUI.Box(new Rect(Screen.width / 2f - 180f, 32f, 360f, 38f), "¡Corre al archivo!  [Shift]");
        if (estado == Estado.Derrota)
            GUI.Box(new Rect(Screen.width / 2f - 180f, Screen.height / 2f - 50f, 360f, 100f),
                "Rei te alcanzó\n\n[R] Reintentar");
    }

    private void OnDestroy()
    {
        if (malla.valid) malla.Remove();
        if (datos) Destroy(datos);
    }
}
