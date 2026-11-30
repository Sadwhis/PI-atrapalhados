using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnPlayer : MonoBehaviour
{
    [Header("Posição inicial da fase (início normal)")]
    [SerializeField] private Transform InitialPosition;
    [SerializeField] private Transform pontoRespawn;

    [Header("Pontos de chegada vindos de portais")]
    [SerializeField] private Transform[] pontosDePortal;

    private void Start()
    {
        Respawn();
    }

    public void Respawn()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("Nenhum objeto com a tag Player na cena!");
            return;
        }

        // O script reconhece em qual cena ele está
        string cena = SceneManager.GetActiveScene().name;
        string chave = "Checkpoint_" + cena;

        Vector3? novaPos = null;
        Quaternion? novaRot = null;

        // O portal mandou o player PARA ESTA cena?
        string cenaDestino = PlayerPrefs.GetString("posCena", "");
        int pos = PlayerPrefs.GetInt("pos", -1);
        bool veioDePortal = cenaDestino == cena;

        Debug.Log($"[Spawn] Cena atual: '{cena}' | posCena salvo: '{cenaDestino}' | pos: {pos} | veioDePortal: {veioDePortal} | pontos: {pontosDePortal.Length}");

        if (veioDePortal && pos >= 0 && pos < pontosDePortal.Length && pontosDePortal[pos] != null)
        {
            novaPos = pontosDePortal[pos].position;
            novaRot = pontosDePortal[pos].rotation;
        }
        else if (PlayerPrefs.GetInt(chave + "_Salvo", 0) == 1)
        {
            novaPos = new Vector3(
                PlayerPrefs.GetFloat(chave + "_X"),
                PlayerPrefs.GetFloat(chave + "_Y"),
                PlayerPrefs.GetFloat(chave + "_Z"));
        }
        else if (InitialPosition != null)
        {
            novaPos = InitialPosition.position;
        }

        // Só limpa se o valor era para esta cena
        if (veioDePortal)
        {
            PlayerPrefs.DeleteKey("pos");
            PlayerPrefs.DeleteKey("posCena");
        }

        if (novaPos == null) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        player.transform.position = novaPos.Value;
        if (novaRot != null) player.transform.rotation = novaRot.Value;

        if (cc != null) cc.enabled = true;

        if (player.TryGetComponent(out Rigidbody rb))
            rb.linearVelocity = Vector3.zero;
    }
}