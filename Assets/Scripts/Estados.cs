using UnityEngine;
using System.Collections;

public class Estados : MonoBehaviour {

    //Selecao personagens
    public GameObject alface;
    public GameObject cabra;
    public GameObject onça;


    public void atravessar() {
        Debug.Log("Atravessar");
    }

    public void voltar()
    {
        Debug.Log("Voltar");
    }

    public Vector3 newPosition;

    /*
    private Estados estadoAtual;

    public float minimaDistancia = 3.0f;
    public GameObject player;

    private Vector3 direcao;
    public float velocidade = 1.0f;
    public CharacterController controller;

    public enum Estados
    {
        Atravessar,
        Voltar
    }

    // Use this for initialization
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        estadoAtual = Estados.Patrulhar;

        StartCoroutine(UpdateFSM());
        direcao = transform.TransformDirection(Vector3.forward);
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        controller.SimpleMove(direcao * velocidade);
    }

    bool playerEstaPerto()
    {
        Vector3 distancia = transform.position - player.transform.position;

        if (distancia.magnitude <= minimaDistancia)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    bool playerEstaLonge()
    {
        Vector3 distancia = transform.position - player.transform.position;

        if (distancia.magnitude >= minimaDistancia * 2)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    void patrulhar()
    {
        Debug.Log("Patrulhando");
        if (Physics.Raycast(transform.position, direcao, 1.0f))
        {
            direcao = -1 * direcao;
        }
    }

    void perseguir()
    {
        Debug.Log("Perseguindo");
        direcao = (player.transform.position - transform.position).normalized;
    }

    IEnumerator UpdateFSM()
    {
        while (true)
        {
            //  
            if (estadoAtual == Estados.Patrulhar)
            {
                if (playerEstaPerto())
                {
                    estadoAtual = Estados.Perseguir;
                }
                else
                {
                    patrulhar();
                }
            }

            else if (estadoAtual == Estados.Perseguir)
            {
                if (playerEstaLonge())
                {
                    estadoAtual = Estados.Patrulhar;
                }
                else
                {
                    perseguir();
                }
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    */
}

