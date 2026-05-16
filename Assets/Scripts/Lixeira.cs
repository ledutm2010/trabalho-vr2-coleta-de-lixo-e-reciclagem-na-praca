using UnityEngine;

public class Lixeira : MonoBehaviour
{
    private SistemaReciclagem sistema;

    private void Start()
    {
        sistema = FindObjectOfType<SistemaReciclagem>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (
            other.CompareTag("Metal") ||
            other.CompareTag("Plastico") ||
            other.CompareTag("Papel") ||
            other.CompareTag("Vidro") ||
            other.CompareTag("Organico")
        )
        {
            LixoReciclavel lixo =
                other.GetComponent<LixoReciclavel>();

            if (lixo != null)
            {
                lixo.lixeiraAtual = this;

                if (!other.CompareTag(gameObject.tag))
                {
                    sistema.LixeiraErrada();
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        LixoReciclavel lixo =
            other.GetComponent<LixoReciclavel>();

        if (lixo != null &&
            lixo.lixeiraAtual == this)
        {
            lixo.lixeiraAtual = null;
        }
    }
}