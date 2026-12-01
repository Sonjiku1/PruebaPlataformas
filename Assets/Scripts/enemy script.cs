
using UnityEngine;

public class enemyscript : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 3f;

    private Vector2 posicionInicial;
    private bool derecha = true;

    void Start()
    {
        // Cada enemigo guarda su propia posición inicial
        posicionInicial = transform.position;
    }

    void Update()
    {
        float limiteDerecho = posicionInicial.x + distancia;
        float limiteIzquierdo = posicionInicial.x - distancia;

        if (derecha)
        {
            transform.Translate(Vector2.right * velocidad * Time.deltaTime);

            if (transform.position.x >= limiteDerecho)
            {
                derecha = false;
            }
        }
        else
        {
            transform.Translate(Vector2.left * velocidad * Time.deltaTime);

            if (transform.position.x <= limiteIzquierdo)
            {
                derecha = true;
            }
        }
    }
}

