using UnityEngine;

// Error: la consigna pide que el segundo sprite use EL MISMO script de movimiento, y esta clase es una copia de movement.cs con otras teclas.
// Borra este archivo, expone las teclas como [SerializeField] private KeyCode en Movement y pone ese mismo componente en los dos sprites.
public class movementcircle : MonoBehaviour
{
    private SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void awake ()
    {
        sr = GetComponent<SpriteRenderer>();
    }
// Error: esta llave cierra la clase aca, asi que Start, Update y todo lo de abajo quedan fuera de cualquier clase y el proyecto NO COMPILA.
// Mientras esto siga asi, ningun script del proyecto corre. Move esta llave al final del archivo, despues del cierre de Update.
}
    
    void Start()
    {
      
    }
    
    // Update is called once per frame
    void Update()
    {
        //velocidad
        // Suggestion: speed es una variable local que se recrea en cada frame y no se puede ajustar desde el inspector.
        // Subila a [SerializeField] private float speed = 5f; al nivel de la clase.
        float speed = 5f;
        float step = speed * Time.deltaTime;
        

        //asignar movimientos
        if (Input.GetKey(KeyCode.UpArrow))
            transform.Translate(Vector2.up * step);
        if (Input.GetKey(KeyCode.DownArrow))
            transform.Translate(Vector2.down * step);
        if (Input.GetKey(KeyCode.LeftArrow))
            transform.Translate(Vector2.left * step);
        if (Input.GetKey(KeyCode.RightArrow))
            transform.Translate(Vector2.right * step);


        //rotacion
        if (Input.GetKeyDown(KeyCode.Q))
            transform.Rotate(Vector2.left * 10);
        if (Input.GetKeyDown(KeyCode.E))
            transform.Rotate(Vector2.right * 10);


        //color
        if (Input.GetKeyUp(KeyCode.R))
        {
            float r = Random.value;
            float g = Random.value;
            float b = Random.value;
            sr.color = new Color(r, g, b);
        }
    }
}
