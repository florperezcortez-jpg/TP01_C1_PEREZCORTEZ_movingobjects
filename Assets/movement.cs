using UnityEngine;

// Error: la consigna pide que el script se llame 'Movement'. Aca la clase se llama 'movement', en minuscula, y el archivo tambien.
// Renombra clase y archivo a Movement.cs / public class Movement. En Unity el nombre del archivo y el de la clase tienen que coincidir siempre.
public class movement : MonoBehaviour
{
    private SpriteRenderer sr;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Warning: Debug.Log de depuracion en la entrega.
        // Borralo, o envolvelo en #if UNITY_EDITOR ... #endif si lo queres conservar para probar.
        Debug.Log("Ready To Move!");
      // Error: 'awake' esta declarado como funcion local ADENTRO de Start, con a minuscula, y nunca se llama.
      // Resultado: sr queda en null y al soltar la R salta un NullReferenceException. Sacalo afuera como 'private void Awake()' al nivel de la clase.
      void awake()
        {
            sr = GetComponent<SpriteRenderer>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Suggestion: speed es una variable local que se recrea en cada frame, asi que no la podes ajustar desde el inspector.
        // Subila a [SerializeField] private float speed = 5f; al nivel de la clase.
        float speed = 5f; 
        float step = speed * Time.deltaTime;

        if (Input.GetKey(KeyCode.W))
            transform.Translate(Vector2.up * step);
        if (Input.GetKey (KeyCode.S))
            transform.Translate (Vector2.down * step);
        if (Input.GetKey (KeyCode.A))
            transform.Translate (Vector2.left * step);
        if (Input.GetKey (KeyCode.D))
            transform.Translate (Vector2.right * step);

        if (Input.GetKeyDown(KeyCode.Q))
            // Error: Vector2.left y Vector2.right son los ejes X, asi que el sprite gira hacia afuera del plano en vez de girar en pantalla.
            // En 2D la rotacion va sobre Z: transform.Rotate(0f, 0f, 10f) y transform.Rotate(0f, 0f, -10f).
            transform.Rotate(Vector2.left * 10);
        if (Input.GetKeyDown(KeyCode.E))
            transform.Rotate(Vector2.right * 10);

        if (Input.GetKeyUp(KeyCode.R))
        {
            float r = Random.value;
            float g = Random.value;
            float b = Random.value;
            sr.color = new Color (r, g, b);
        }
    }
}
