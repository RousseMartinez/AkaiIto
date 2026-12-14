using UnityEngine;
using UnityEngine.InputSystem;

public sealed class AudioAkai : MonoBehaviour
{
    [SerializeField] private MovimientoYuki movimiento;
    [SerializeField] private AudioSource efectos;
    [SerializeField] private AudioSource pisadas;
    [SerializeField] private AudioClip pasos;
    [SerializeField] private AudioClip carrera;
    [SerializeField] private AudioClip interruptor;
    [SerializeField] private AudioClip papel;
    [SerializeField] private AudioClip hilo;
    [SerializeField] private AudioClip golpe;

    public void Interruptor() => efectos.PlayOneShot(interruptor, .6f);
    public void Papel() => efectos.PlayOneShot(papel, .65f);
    public void Hilo() => efectos.PlayOneShot(hilo, .7f);
    public void Golpe() => efectos.PlayOneShot(golpe, .85f);

    private void LateUpdate()
    {
        if (Time.timeScale == 0f) return;
        if (!movimiento.EnMarcha)
        {
            if (pisadas.isPlaying) pisadas.Stop();
            return;
        }

        var teclado = Keyboard.current;
        bool rapido = teclado != null && (teclado.leftShiftKey.isPressed || teclado.rightShiftKey.isPressed);
        AudioClip clip = rapido ? carrera : pasos;
        if (pisadas.clip != clip)
        {
            pisadas.Stop();
            pisadas.clip = clip;
        }
        if (!pisadas.isPlaying) pisadas.Play();
    }
}
