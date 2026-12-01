using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HeartController : MonoBehaviour
{
    [Header("Configurações de Vida")]
    public int vida;
    public int vidaMaxima;

    [Header("Arrays de Objetos (UI)")]
    public GameObject[] coracoesCheios;
    public GameObject[] coracoesVazioObj;

    [Header("Componentes para Animação de Entrada")]
    [SerializeField] private RectTransform _fundoDaBarra;
    [SerializeField] private RectTransform _rostoDoce;

    [Header("Ajustes de Tempo")]
    [SerializeField] private float _duracaoFundo = 0.6f;
    [SerializeField] private float _duracaoRostoGiro = 0.5f;
    [SerializeField] private float _duracaoBrotoCoracao = 0.35f;
    [SerializeField] private float _atrasoEntreCoracoes = 0.12f;

    [Header("Morte do Player")]
    [Tooltip("Painel que aparece quando o player morre. Deve começar desativado.")]
    [SerializeField] private GameObject _painelMorte;
    [Tooltip("Time.timeScale durante a morte. 0 = congela o jogo; 0.2 = câmera lenta.")]
    [SerializeField] private float _timeScaleMorte = 0f;
    [Tooltip("Atraso (em tempo real) antes de mostrar o painel.")]
    [SerializeField] private float _atrasoPainelMorte = 0.3f;
    [Tooltip("Quanto tempo (em tempo real) o painel fica na tela antes de reiniciar a cena.")]
    [SerializeField] private float _duracaoPainelMorte = 3f;

    private bool _morrendo;

    void Start()
    {
        // Garante que o jogo não comece congelado caso a cena anterior tenha terminado com timeScale 0
        Time.timeScale = 1f;

        vida = vidaMaxima;


        AtualizarInterfaceSemAnimar();


        IniciarAnimacaoIntroducao();
    }

    public void TomarDano(int quantidade)
    {
        if (vida <= 0) return;

        int vidaAnterior = vida;
        vida = Mathf.Max(0, vida - quantidade);

        if (AudioPlayer.Instance != null)
        {
            AudioPlayer.Instance.SomStart(1);
        }

        // Anima todos os corações cheios que foram perdidos
        for (int i = vida; i < vidaAnterior && i < coracoesCheios.Length; i++)
        {
            AnimarPerdaCoracao(i);
        }

        if (vida <= 0)
        {
            Morrer();
        }
    }

    private void AnimarPerdaCoracao(int indice)
    {
        GameObject cheio = coracoesCheios[indice];
        GameObject vazio = coracoesVazioObj[indice];
        RectTransform rect = cheio.GetComponent<RectTransform>();

        // Mostra o vazio por trás enquanto o cheio encolhe
        vazio.SetActive(true);

        rect.DOKill();
        rect.DOScale(0f, 0.25f)
            .SetEase(Ease.InBack)
            .SetUpdate(true) // ignora o timeScale, pra animar mesmo com o jogo congelado na morte
            .OnComplete(() =>
            {
                cheio.SetActive(false);
                rect.localScale = Vector3.one; // reseta para quando for reativado
            });
    }

    void Morrer()
    {
        if (_morrendo) return;
        _morrendo = true;

        Debug.Log("O Player morreu");
        //AudioPlayer.Instance.SomStart(2);

        Time.timeScale = _timeScaleMorte;
        StartCoroutine(SequenciaMorte());
    }

    private IEnumerator SequenciaMorte()
    {
        // Tudo aqui usa tempo real (unscaled), porque o timeScale pode estar em 0
        if (_atrasoPainelMorte > 0f)
            yield return new WaitForSecondsRealtime(_atrasoPainelMorte);

        if (_painelMorte != null)
            _painelMorte.SetActive(true);

        // Painel fica na tela por um tempo
        yield return new WaitForSecondsRealtime(_duracaoPainelMorte);

        // Volta o tempo ao normal antes de recarregar, senão a cena nova começa congelada
        Time.timeScale = 1f;
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AtualizarInterfaceSemAnimar()
    {
        for (int i = 0; i < coracoesCheios.Length; i++)
        {
            if (i < vidaMaxima)
            {
                bool estaAtivo = (i < vida);
                coracoesCheios[i].SetActive(estaAtivo);
                coracoesVazioObj[i].SetActive(!estaAtivo);
            }
            else
            {
                coracoesCheios[i].SetActive(false);
                coracoesVazioObj[i].SetActive(false);
            }
        }
    }

    private void IniciarAnimacaoIntroducao()
    {
        Sequence seq = DOTween.Sequence();

        //ANIMAÇÃO DO FUNDO
        if (_fundoDaBarra != null)
        {
            Vector2 posicaoFinalFundo = _fundoDaBarra.anchoredPosition;
            _fundoDaBarra.anchoredPosition = new Vector2(-Screen.width, posicaoFinalFundo.y);
            seq.Append(_fundoDaBarra.DOAnchorPos(posicaoFinalFundo, _duracaoFundo).SetEase(Ease.OutCubic));
        }

        //ANIMAÇÃO DO ROSTO
        if (_rostoDoce != null)
        {

            Vector3 escalaOriginalRosto = _rostoDoce.localScale;
            _rostoDoce.localScale = Vector3.zero;
            seq.Append(_rostoDoce.DOScale(escalaOriginalRosto, 0.2f).SetEase(Ease.OutBack));
            seq.Append(_rostoDoce.DORotate(new Vector3(0, 0, -360f), _duracaoRostoGiro, RotateMode.FastBeyond360).SetEase(Ease.OutQuad));
        }


        float[] posicoesYOriginais = new float[coracoesCheios.Length];


        for (int i = 0; i < coracoesCheios.Length; i++)
        {
            GameObject coracaoAtual = coracoesCheios[i].activeSelf ? coracoesCheios[i] : coracoesVazioObj[i];

            if (coracaoAtual != null)
            {
                RectTransform rect = coracaoAtual.GetComponent<RectTransform>();
                posicoesYOriginais[i] = rect.anchoredPosition.y;

                rect.localScale = Vector3.zero;
                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, posicoesYOriginais[i] - 30f);
            }
        }

        seq.AppendInterval(0.05f);

        for (int i = 0; i < coracoesCheios.Length; i++)
        {
            GameObject coracaoAtual = coracoesCheios[i].activeSelf ? coracoesCheios[i] : coracoesVazioObj[i];

            if (coracaoAtual != null)
            {
                RectTransform rectCoracao = coracaoAtual.GetComponent<RectTransform>();

                float tempoDeEspera = i * _atrasoEntreCoracoes;
                float metadeDoTempo = _duracaoBrotoCoracao / 2f;


                seq.Join(rectCoracao.DOScale(1f, _duracaoBrotoCoracao)
                    .SetEase(Ease.OutBack)
                    .SetDelay(tempoDeEspera));


                seq.Join(rectCoracao.DOAnchorPosY(posicoesYOriginais[i] + 50f, metadeDoTempo)
                    .SetEase(Ease.OutQuad)
                    .SetDelay(tempoDeEspera));

                seq.Join(rectCoracao.DOAnchorPosY(posicoesYOriginais[i], metadeDoTempo)
                    .SetEase(Ease.InQuad)
                    .SetDelay(tempoDeEspera + metadeDoTempo));
            }
        }

        seq.OnComplete(() =>
        {
            RostoMovimento();
        });

    }

    private void RostoMovimento()
    {
        if (_rostoDoce != null)
        {
            _rostoDoce.DOComplete();
            _rostoDoce.DORotate(new Vector3(0, 0, 4f), 2f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }
    }
}