using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Light))]
public sealed class LinternaYuki : MonoBehaviour
{
    [SerializeField] private AudioAkai audioAkai;
    private Light luz;

    private void Awake()
    {
        luz = GetComponent<Light>();
        luz.enabled = false;
    }

    private void Update()
    {
        var teclado = Keyboard.current;

        if (teclado != null &&
            Cursor.lockState == CursorLockMode.Locked &&
            teclado.fKey.wasPressedThisFrame)
        {
            luz.enabled = !luz.enabled;
            audioAkai.Interruptor();
        }
    }
}