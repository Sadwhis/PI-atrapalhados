using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour
{
    private static HashSet<GameObject> portalObjects = new HashSet<GameObject>();

    [Header("Modo do Portal")]
    [SerializeField] private bool trocarDeCena = false;

    [Header("Teletransporte na mesma cena")]
    [SerializeField] private Transform destination;

    [Header("Troca de cena")]
    [SerializeField] private string nomeCena;
    [SerializeField] private int _numbCena = -1;
    private bool carregando;

    private void OnTriggerEnter(Collider other)
    {
        GameObject jogador = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        if (!jogador.CompareTag("Player")) return;
        if (portalObjects.Contains(jogador)) return;

        if (trocarDeCena)
        {
            IrParaCena(nomeCena);
            return;
        }

        if (destination == null) return;

        portalObjects.Add(jogador);
        jogador.transform.position = destination.position;

        if (jogador.TryGetComponent(out Rigidbody rb))
            rb.linearVelocity = Vector3.zero;
    }

    private void OnTriggerExit(Collider other)
    {
        GameObject jogador = other.attachedRigidbody != null
            ? other.attachedRigidbody.gameObject
            : other.gameObject;

        portalObjects.Remove(jogador);
    }

    // Se algum botão/UnityEvent chamar este método, também grava o spawn
    public void trocarCena(string nomeCenaa)
    {
        IrParaCena(nomeCenaa);
    }

    private void IrParaCena(string cenaDestino)
    {
        if (carregando || string.IsNullOrEmpty(cenaDestino)) return;

        carregando = true;

        PlayerPrefs.SetString("posCena", cenaDestino);
        PlayerPrefs.SetInt("pos", _numbCena);
        PlayerPrefs.Save();

        Debug.Log($"[Portal] Indo para '{cenaDestino}' no ponto {_numbCena}");

        FadeManager.Instance.TrocarCena(cenaDestino);
    }
}