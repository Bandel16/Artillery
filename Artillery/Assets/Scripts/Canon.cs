using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Canon : AdministradorJuego //Este script lo volvi hija de la clase AdministradorJuego no se si, sea la mejor forma de obtener la variable de DisparosporJuego pero ahi aviseme porfavor
{
    [SerializeField] private GameObject BalaPrefab;
    private GameObject PuntaCanon;
    private float rotacion;

    private void Start()
    {
        PuntaCanon=transform.Find("PuntaCanon").gameObject;
    }

    private void Update()
    {
        rotacion += Input.GetAxis("Horizontal") * AdministradorJuego.VelocidadRotacion;
        if( rotacion <=90 && rotacion>=0)
        {
            transform.eulerAngles = new Vector3(rotacion, 90, 0.0f);
        }

        if (rotacion > 90) rotacion = 90;
        if(rotacion<0)  rotacion =0;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (DisparosPorJuego > 0) //Este if va a ejecutar todas estas instrucciones solo si los disparos por juego son igual a 0
            {
                GameObject temp = Instantiate(BalaPrefab, PuntaCanon.transform.position, transform.rotation);
                Rigidbody tempBR = temp.GetComponent<Rigidbody>();
                Vector3 direccionDisparo = transform.rotation.eulerAngles;
                direccionDisparo.y = 90 - direccionDisparo.x;
                tempBR.velocity = direccionDisparo.normalized * AdministradorJuego.VelocidadBala;
                DisparosPorJuego--;
            }
            if (DisparosPorJuego == 0) {//Este if hace que ya cuando la variable DisparosPorJuego sea igual a 0 ya no ejecute nada y solo mande el mensaje
                Debug.Log("Ya se acabaron los disparos");   
            }//fue lo unico que se me ocurrio para hacer que se detuvieran los disparos, no se si hay una mejor forma
        }
    }


}
