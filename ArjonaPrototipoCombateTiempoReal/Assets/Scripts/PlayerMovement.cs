using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 3f;
    public float fuerzaSalto = 6f;
    public float gravedad = -20f;
    public bool mirandoDerecha = true;   // hacia dónde mira el luchador

    CharacterController cc;
    Animator anim;
    float velY;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");          // A/D o flechas
        bool enSuelo = cc.isGrounded;

        if (enSuelo && velY < 0) velY = -2f;               // mantenerlo pegado al suelo
        if (enSuelo && Input.GetButtonDown("Jump"))        // Espacio
        {
            velY = fuerzaSalto;
            anim.SetTrigger("Jump");
        }
        velY += gravedad * Time.deltaTime;

        Vector3 mov = new Vector3(x * velocidad, velY, 0f); // solo eje X (2.5D)
        cc.Move(mov * Time.deltaTime);

        // Adelante/atrás es relativo a hacia dónde mira (como en un juego de lucha)
        float dir = mirandoDerecha ? x : -x;
        anim.SetFloat("Speed", dir, 0.1f, Time.deltaTime);
        anim.SetBool("Grounded", cc.isGrounded);

        transform.rotation = Quaternion.Euler(0, mirandoDerecha ? 90 : -90, 0);
    }
}
