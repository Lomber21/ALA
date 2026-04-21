using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;


public class Movimiento : MonoBehaviour
{
    public float velocidad = 1.0f;
    public float JumpS = 0.5f;
    private Rigidbody2D rb;
    private bool enSuelo = true;
	private SpriteRenderer spriteRenderer;
	public int contadorMonedas;
	public int vidas = 3;
	
	public Image heart1;
	public Image heart2;
	public Image heart3;
	
	public TMP_Text textoPuntos;
	
	public float tiempodmg =0.5f;
	public float intervaloppd =0.1f;
	public float fuerzaempujeX =4f;
	public float fuerzaempujeY =3f;
	
	private bool recibiendodano = false;
	private Color colrOriginal;
	private Animator animator;
	private bool bastonpuesto = false;
	private float anguloActual = 0f;
	
	
	
	public GameObject hitbox;
	public GameObject hitbox_catapulta;

	public float fuerzaSaltoBaston = 10f;
	public float anguloMax = 60f;
	public float velocidadCarga = 100f;


	public float tiempoHitbox = 0.15f;
	public float fuerzaPogo = 8f;
	public float multiplicadorPogo = 1.5f;
	public float reboteMin = 6f;
	public float reboteMax = 15f;


	public Transform baston;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
	    spriteRenderer = GetComponent<SpriteRenderer>();
	    colrOriginal = spriteRenderer.color;
	    
	    animator = GetComponent <Animator> ();
	    
	  
	    
    }
    
    

    // Update is called once per frame
    void Update()
    {

	    if (Input.GetKeyDown(KeyCode.X) && enSuelo)
	    {
		    bastonpuesto = true;
		    anguloActual = 0f;
		    rb.linearVelocity= Vector2.zero;
	    }
	    
	    if (bastonpuesto)
	    {
		    float input = Input.GetAxis ("Horizontal");
		    anguloActual += input * velocidadCarga * Time.deltaTime;
		    
		    anguloActual = Mathf.Clamp (anguloActual, -anguloMax, anguloMax);	
		    float direccion = spriteRenderer.flipX ? -1f : 1f;
		    baston.localRotation = Quaternion.Euler(0f, 0f, anguloActual * direccion);

	    }
	    if (Input.GetKeyUp(KeyCode.X) && bastonpuesto)
	    {
		    LanzarBaston();
		    bastonpuesto = false;
		    baston.localRotation = Quaternion.identity;
	    }








	    if (Input.GetKeyDown(KeyCode.Z))
	    {
		    StartCoroutine(ActivarHitbox());
		    Debug.Log ("Pogo");
	    }
	    


	    
	    
	    

        float movimientoX = Input.GetAxis("Horizontal");
	    if (!bastonpuesto)
	    {       
	    transform.Translate(movimientoX * velocidad * Time.deltaTime, 0f, 0f);
		

        if (movimientoX > 0)
        {
            spriteRenderer.flipX = false;


        }
        if (movimientoX < 0)
        {
            spriteRenderer.flipX = true;

        }

        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, JumpS);
            enSuelo = false;

        }
	    if (!enSuelo)
	    {
		    animator.Play ("jump");
	    }
	    else if ((movimientoX != 0)){
		    animator.Play ("walk");	
	    	
	    }
	    else {
	    	animator.Play ("idle");
	    }
    }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.name == "Moneda")
        {
	        Debug.Log("Agarraste la moneda");
	        contadorMonedas = contadorMonedas +1;
	        
	        Debug.Log("Tienes: " +contadorMonedas);
	        Destroy (other.gameObject);
        }
	    if (other.tag == ("Fire") && vidas > 0)
	    {
		    vidas--;	
		    Debug.Log("Te quemaste");
		    if (vidas == 2){
		    	heart3.enabled = false;
		    }
		    else if (vidas == 1)
		    {
		    	heart2.enabled =false;
		    }
		    else if (vidas == 0)
		    {
		    	heart1.enabled =false;
		    	Debug.Log ("Game over");
		    	Invoke ("reiniciarNivel", 0.5f);
		    }
	    	RecibirDano();
	    }

        if (other.tag == "Fire")
        {
	        Debug.Log("Te quemaste");
	        
	    
        }
    }
    
	void RecibirDano()
	{
		recibiendodano = true;
		spriteRenderer.color = Color.red;
		float direccionEmpuje = spriteRenderer.flipX ? 1f : -1f;
		rb.linearVelocity = new Vector2 (direccionEmpuje * fuerzaempujeX, fuerzaempujeY);
		Invoke ("VolverNormal",tiempodmg);
		
	}
    
	void VolverNormal ()
	{
		recibiendodano = false;	
		spriteRenderer.color = colrOriginal;
	}
    
	void reiniciarNivel ()
	{
		Scene escenaActual = SceneManager.GetActiveScene();
		SceneManager.LoadScene(escenaActual.name);
		
	}
    
    
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Estas en el suelo");
            enSuelo = true;


        }
       
    }
    
	
    
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Debug.Log("Estas en el aire");
            enSuelo = false;
        }
	    
    }
    
	IEnumerator ActivarHitbox()
	{
		hitbox.SetActive(true);
		yield return new WaitForSeconds(tiempoHitbox);
		hitbox.SetActive(false);
	}

	public void Rebote()
	{
		float velocidadCaida = Mathf.Abs(rb.linearVelocity.y);

		float fuerzaFinal = velocidadCaida * multiplicadorPogo;
		fuerzaFinal = Mathf.Clamp(fuerzaFinal, reboteMin, reboteMax);

		rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaFinal);
	}
	
	void LanzarBaston()
	{
		float radianes = anguloActual * Mathf.Deg2Rad;

	
		float potencia = Mathf.Abs(anguloActual) / anguloMax;

		float fuerzaFinal = fuerzaSaltoBaston * potencia;

		float fuerzaX = -Mathf.Sin(radianes) * fuerzaFinal;
		float fuerzaY = Mathf.Cos(radianes) * fuerzaFinal;

		rb.linearVelocity = new Vector2(fuerzaX, fuerzaY);
	}


}
      
        
        