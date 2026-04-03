using System.Collections;
//using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEngine;


public enum BattleState
{
    STARTTURN,
    PLAYERTURN,
    ENEMYTURN,
    WON,
    LOST
}

public class BattleManager : MonoBehaviour
{

    public BattleState estadoAtual;

    [Header("Referencias do Jogo")]
    public StatusJogador jogador;
    public StatusInimigo inimigo;

    [Header("Referencia de UI")]
    public GameObject painelMenu;
    public GameObject actionDescriptionMenu;
    public TextMeshProUGUI actionDescriptionText;

    [Header("Caracters Game objects")]
    public GameObject playerGameObject;
    public GameObject enemyGameObject;
    public Transform DamagePopupGameObject;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        estadoAtual = BattleState.STARTTURN;
        ConfigurarBatalha();
    }

    private void ConfigurarBatalha()
    {
        painelMenu.SetActive(false);
        actionDescriptionMenu.SetActive(false);
        Debug.Log("A batalha começou com o inimigo " + inimigo.nome);

        estadoAtual = BattleState.PLAYERTURN;
        TurnoDoJogador();
    }

    private void TurnoDoJogador()
    {
        Debug.Log("Escolha a opção no menu...");

        //colocaremos a logica dos Botoes de UI na tela aqui
        estadoAtual = BattleState.PLAYERTURN;
        painelMenu.SetActive(true);
    }

    public void AoPressionarAtacar()
    {
        if (estadoAtual != BattleState.PLAYERTURN) return;

        painelMenu.SetActive(false);

        //mostra o texto da descricao da acao.
        StartCoroutine(DescriptionAction("Player", "Golpe Cortante"));
        
        //logica basica de ataque
        inimigo.ReceberDano(jogador.ataque);
        ShowEnemyDamagePopUp(jogador.ataque);

        if (inimigo.vidaAtual <= 0)
        {
            estadoAtual = BattleState.WON;
            FinalizarBatalha();
        }
        else
        {
            estadoAtual = BattleState.ENEMYTURN;
            StartCoroutine(TurnoDoInimigo());
        }
    }

    IEnumerator TurnoDoInimigo()
    {
        Debug.Log("O inimigo esta pensando...");
        yield return new WaitForSeconds(1.5f);

        //Descricao da acao do inimigo
        yield return new WaitForSeconds(0.3f);
        actionDescriptionMenu.SetActive(true);
        actionDescriptionText.text = "Inimigo usou mordida";
        ShowPlayerDamagePopUp(jogador.ataque);
        yield return new WaitForSeconds(1.5f);
        actionDescriptionMenu.SetActive(false);
        yield return new WaitForSeconds(0.3f);
        

        jogador.ReceberDano(inimigo.ataque);
        

        if (jogador.vidaAtual <= 0)
        {
            estadoAtual = BattleState.LOST;
            Debug.Log("Voce foi derrotado...");
        }
        else
        {
            estadoAtual = BattleState.PLAYERTURN;
            TurnoDoJogador();
        }
    }

    private void FinalizarBatalha()
    {
        if(estadoAtual == BattleState.WON)
        {
            Debug.Log("Vitoria! Calculando XP...");
            //logica que criamos no script anterior!
            jogador.GanharXP(inimigo.xpQueOInimigoDa, inimigo.nivel);
        }
    }

    IEnumerator DescriptionAction(string nome, string nomeGolpe)
    {
        actionDescriptionMenu.SetActive(true);
        actionDescriptionText.text = nome + " usou " + nomeGolpe + ".";
        yield return new WaitForSeconds(1.5f);
        actionDescriptionMenu.SetActive(false);
        

    }

    private void ShowEnemyDamagePopUp(int dano)
    {
        Transform damagePopup = Instantiate(DamagePopupGameObject, new Vector2(enemyGameObject.transform.position.x, enemyGameObject.transform.position.y + 1f), Quaternion.identity);
        damagePopup.GetComponentInChildren<TextMeshPro>().text = dano.ToString();
    }

        private void ShowPlayerDamagePopUp(int dano)
    {
        Transform damagePopup = Instantiate(DamagePopupGameObject, new Vector2(playerGameObject.transform.position.x, playerGameObject.transform.position.y + 1f), Quaternion.identity);
        damagePopup.GetComponentInChildren<TextMeshPro>().text = dano.ToString();
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
