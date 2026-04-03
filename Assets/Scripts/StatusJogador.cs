using Unity.VisualScripting;
using UnityEngine;

public class StatusJogador : StatusBase
{
    [Header("Progressão do Jogador")]
    public int xpAtual;
    public int xpParaProximoNivel = 100;

    public void GanharXP(int xpBase, int nivelDoInimigo)
    {
        int xpFinal = xpBase;
        
        if (this.nivel > nivelDoInimigo + 1)
        {
            xpFinal = xpBase / 2;
            Debug.Log("Inimigo muito fraco. XP reduzido.");
        } 

        xpAtual += xpFinal;
        CheckLevelUp();
        


    }

    private void CheckLevelUp()
    {
        if(xpAtual >= xpParaProximoNivel)
        {
            nivel++;
            //Eventualmente lógica de aumentar status aqui...
            this.vidaMaxima += 20;
            this.ataque +=2;
            this.defesa +=1;
            vidaAtual  = vidaMaxima; // Cura o jogador ao subir de nível

            Debug.Log("Subiu de nível!");
        }
    }
}

