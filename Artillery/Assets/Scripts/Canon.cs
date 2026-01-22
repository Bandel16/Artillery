using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class Canon : AdministradorJuego //Este script lo volvi hija de la clase AdministradorJuego no se si, sea la mejor forma de obtener la variable de DisparosporJuego pero ahi aviseme porfavor
{
    public static bool Bloqueado;
    public AudioClip clipDisparo;
    private GameObject SonidoDisparo;
    private AudioSource SourceDisparo;
    public GameObject ParticulasDisparo;
    [SerializeField] private GameObject BalaPrefab;
    private GameObject PuntaCanon;
    private float rotacion;
    public static bool verificacion=true;

    public CanonControls canonControls;
    private InputAction apuntar;
    private InputAction modificarFuerza;
    private InputAction disparar;
   [SerializeField] private Slider ModificacionFuerza;


    private void Awake()
    {
        canonControls = new CanonControls();
    }

    private void OnEnable()
    {

       
            apuntar = canonControls.Canon.Apuntar;
            modificarFuerza = canonControls.Canon.ModificarFuerza;
            disparar = canonControls.Canon.Disparar;
            apuntar.Enable();
            modificarFuerza.Enable();
            disparar.Enable();
            disparar.performed += Disparar;

       
        
    }

    private void OnDisable()
    {
        disparar.performed -= Disparar;
    }
    private void Start()
    {
        PuntaCanon=transform.Find("PuntaCanon").gameObject;
        SonidoDisparo = GameObject.Find("SonidoDisparo");
        SourceDisparo= SonidoDisparo.GetComponent<AudioSource>();

    }

    private void Update()
    {
        rotacion += apuntar.ReadValue<float>() * AdministradorJuego.VelocidadRotacion;
        if (rotacion <= 90 && rotacion >= 0)
        {
            transform.eulerAngles = new Vector3(rotacion, 90, 0.0f);
        }

        if (rotacion > 90) rotacion = 90;
        if (rotacion < 0) rotacion = 0;
        float inputFuerza = modificarFuerza.ReadValue<float>();

        ModificacionFuerza.value += inputFuerza * Time.deltaTime;

        ModificacionFuerza.value = Mathf.Clamp(
            ModificacionFuerza.value,
            ModificacionFuerza.minValue,
            ModificacionFuerza.maxValue
        );



        //if (DisparosPorJuego > 0) //Este if va a ejecutar todas estas instrucciones solo si los disparos por juego son igual a 0
        //{

        // DisparosPorJuego--;
        //}
        //if (DisparosPorJuego == 0) {//Este if hace que ya cuando la variable DisparosPorJuego sea igual a 0 ya no ejecute nada y solo mande el mensaje
        //  Debug.Log("Ya se acabaron los disparos");   
        // }//fue lo unico que se me ocurrio para hacer que se detuvieran los disparos, no se si hay una mejor forma

    }

    private void Disparar(InputAction.CallbackContext context)
    {
        if (AdministradorJuego.juegoAcabado == false)
        {
            GameObject temp = Instantiate(BalaPrefab, PuntaCanon.transform.position, transform.rotation);
            Rigidbody tempBR = temp.GetComponent<Rigidbody>();
            SeguirCamara.objetivo = temp;
            Vector3 direccionDisparo = transform.rotation.eulerAngles;
            direccionDisparo.y = 90 - direccionDisparo.x;
            Vector3 direccionParticulas = new Vector3(-90 + direccionDisparo.x, 90, 0);
            GameObject Particulas = Instantiate(ParticulasDisparo, PuntaCanon.transform.position, Quaternion.Euler(direccionParticulas), transform);
            //tempBR.velocity = direccionDisparo.normalized * AdministradorJuego.VelocidadBala;
            float fuerzaFinal = AdministradorJuego.VelocidadBala * ModificacionFuerza.value;
            tempBR.velocity = direccionDisparo.normalized * fuerzaFinal;
            //SourceDisparo.PlayOneShot(clipDisparo);
            AdministradorJuego.DisparosPorJuego--;
            SourceDisparo.Play();
            Bloqueado = true;

        }
    }
}
