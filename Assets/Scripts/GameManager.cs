using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int moedas;
    public float _puloMARHS;
    public int _posIni;
    public Transform[] _poStart;
    public Transform _player;


    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        if (_player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) _player = p.transform;
        }

        if (_player == null)
        {
            Debug.LogError("GameManager: Player não encontrado!");
            return;
        }

        _posIni = PlayerPrefs.GetInt("pos", 0);

        if (_poStart == null || _poStart.Length == 0)
        {
            Debug.LogWarning("GameManager: _poStart está vazio. Configure os pontos no Inspector.");
            return;
        }

       // _posIni = Mathf.Clamp(_posIni, 0, _poStart.Length - 1);
       // _player.position = _poStart[_posIni].position;
    }
    public void ColetarItem(int tipo, int valor)
    {
        if (tipo == 1)
        {
            moedas += valor;
            Debug.Log("Moedas: " + moedas);

            
            if (HudManager.instance != null)
            {
                //HudManager.instance.AnimarTextoPontos(moedas);
            }
        }
    }

    public void Marshmelow()
    {
        


    }
    public void PosStart()
    {

        PlayerPrefs.SetInt("pos", _posIni);
    }


}