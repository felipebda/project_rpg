using Unity.VisualScripting;
using UnityEngine;

public class StatusBase : MonoBehaviour
{

    [Header("Identidade")]
    public string nome;
    public int nivel;

    [Header("Atributos")]
    public int vidaAtual;
    public int vidaMaxima;
    public int ataque;
    public int defesa;


    public virtual void ReceberDano(int danoRecebido)
    {
        int danoFinal = danoRecebido - defesa;

        if(danoFinal < 1)
        {
            danoFinal = 1;
        }

        vidaAtual -= danoFinal;
        Debug.Log (nome + "recebeu " + danoFinal + " de dano!");
    }

}
