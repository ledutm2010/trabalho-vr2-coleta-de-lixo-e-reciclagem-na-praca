using UnityEngine;
using Oculus.Interaction;

public class LixoReciclavel : MonoBehaviour
{
    public Lixeira lixeiraAtual;

    private SistemaReciclagem sistema;

    void Start()
    {
        sistema =
            FindObjectOfType<SistemaReciclagem>();
    }

    public void SoltouObjeto()
    {
        if (lixeiraAtual == null)
            return;

        if (lixeiraAtual.tag == gameObject.tag)
        {
            //sistema.PegouLixo(gameObject.tag);

            sistema.Reciclar(gameObject);

            BoxCollider collider =
                GetComponent<BoxCollider>();

            if (collider != null)
            {
                collider.enabled = false;
            }

            Rigidbody rb =
                GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
                rb.detectCollisions = false;
            }

            Destroy(gameObject, 0.2f);
        }

        lixeiraAtual = null;
    }
}