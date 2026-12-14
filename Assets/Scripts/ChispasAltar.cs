using UnityEngine;

public sealed class ChispasAltar : MonoBehaviour
{
    [SerializeField] private Transform[] chispas;
    private Vector3[] origenes;

    private void Awake()
    {
        origenes = new Vector3[chispas.Length];
        for (int i = 0; i < chispas.Length; i++)
            origenes[i] = chispas[i].localPosition;
    }

    private void Update()
    {
        for (int i = 0; i < chispas.Length; i++)
        {
            float fase = Mathf.Repeat(Time.time * (.26f + (i % 3) * .055f) + i * .137f, 1f);
            float deriva = Mathf.Sin(fase * Mathf.PI * 2f + i) * .085f;
            chispas[i].localPosition = origenes[i] + new Vector3(deriva, fase * 1.25f, deriva * .55f);
            chispas[i].localScale = Vector3.one * (.021f * Mathf.Sin(fase * Mathf.PI));
        }
    }
}
