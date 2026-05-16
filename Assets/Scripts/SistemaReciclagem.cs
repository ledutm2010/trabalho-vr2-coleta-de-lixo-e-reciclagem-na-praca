using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Oculus.Interaction.HandGrab;

public class SistemaReciclagem : MonoBehaviour
{
    [Header("Robo")]
    public GameObject robo;

    public TMP_Text textoRobo;

    public AudioSource audioSource;

    [Header("Audios")]
    public AudioClip audioInicio;
    public AudioClip audioMetal;
    public AudioClip audioPlastico;
    public AudioClip audioPapel;
    public AudioClip audioVidro;
    public AudioClip audioOrganico;
    public AudioClip audioAcerto;
    public AudioClip audioErro;
    public AudioClip audioFim;

    [Header("Configuracoes")]
    public float tempoMensagem = 5f;

    private int totalReciclado = 0;

    private Dictionary<string, int> contador =
        new Dictionary<string, int>();

    private Coroutine rotina;

    void Start()
    {
        contador["Metal"] = 0;
        contador["Plastico"] = 0;
        contador["Papel"] = 0;
        contador["Vidro"] = 0;
        contador["Organico"] = 0;

        robo.SetActive(false);

        MostrarMensagem(
            "Olá! Vamos limpar a praça? Pegue os lixos e coloque nas lixeiras corretas!",
            audioInicio
        );
    }

    public void MostrarMensagem(string msg, AudioClip audio = null)
    {
        Debug.Log("Mensagem: " + msg);

        if (rotina != null)
            StopCoroutine(rotina);

        robo.SetActive(true);

        textoRobo.text = msg;

        if (audioSource != null && audio != null)
        {
            audioSource.Stop();
            audioSource.clip = audio;
            audioSource.Play();
        }

        rotina = StartCoroutine(EsconderMensagem());
    }

    IEnumerator EsconderMensagem()
    {
        yield return new WaitForSeconds(tempoMensagem);

        robo.SetActive(false);
    }

    public void PegouLixo(string tagLixo)
    {
        switch (tagLixo)
        {
            case "Metal":
                MostrarMensagem(
                    "Metal pode ser reciclado e reutilizado!",
                    audioMetal
                );
                break;

            case "Plastico":
                MostrarMensagem(
                    "Plástico pode poluir rios e mares!",
                    audioPlastico
                );
                break;

            case "Papel":
                MostrarMensagem(
                    "Papel reciclado ajuda a salvar árvores!",
                    audioPapel
                );
                break;

            case "Vidro":
                MostrarMensagem(
                    "Vidro demora muitos anos para se decompor!",
                    audioVidro
                );
                break;

            case "Organico":
                MostrarMensagem(
                    "Lixo orgânico pode virar adubo!",
                    audioOrganico
                );
                break;
        }
    }

    public void Reciclar(GameObject lixo)
    {
        string tag = lixo.tag;

        contador[tag]++;

        totalReciclado++;

        if (totalReciclado < 25)
        {
            MostrarMensagem(
                "Muito bem! Você reciclou corretamente!",
                audioAcerto
            );                
        } else
        {
            MostrarMensagem(
                "Parabéns! Você limpou toda a praça!",
                audioFim
            );
        }
    }

    public void LixeiraErrada()
    {
        MostrarMensagem(
            "Ops! Essa não é a lixeira correta!",
            audioErro
        );
    }
}