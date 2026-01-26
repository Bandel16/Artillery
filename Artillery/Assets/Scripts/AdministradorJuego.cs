using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdministradorJuego : MonoBehaviour
{
    public static AdministradorJuego SingletonAdministradorJuego;
    public static int VelocidadBala = 30;
    public static int DisparosPorJuego = 5;
    public static float VelocidadRotacion = 1;
    public static bool juegoAcabado=false;
    public GameObject CanvasGanar;
    public GameObject CanvasPerder;
    public  GameObject BotonPausa;
    public GameObject MenuPerdiste;
    public TextMeshProUGUI NumeroDeDisparos;
    public GameObject MenuGanaste;

    //[SerializeField] private ValorFuerza datosFuerza;

   

    private void Awake()
    {
        juegoAcabado = false;
        Time.timeScale= 1.0f;
        if (SingletonAdministradorJuego == null)
        {
            SingletonAdministradorJuego=this;
        }
        else
        {
            Debug.LogError("Ya existe una instancia de esta clase");
        }
        //datosFuerza.Resetear();
    }

    private void Start()
    {
        ActualizarTexto();
    }

    private void Update()
    {
        if (DisparosPorJuego < 1)
        {
            PerderJuego();
           
        }
        ActualizarTexto();
    }

    public void GanarJuego()
    {
        MenuGanaste.SetActive(true);
        Time.timeScale = 0.0f;
        juegoAcabado = true;
        CanvasGanar.SetActive(true);
        BotonPausa.SetActive(false);
    }

    public void PerderJuego()
    {
        MenuPerdiste.SetActive(true);
        Time.timeScale = 0.0f;
        juegoAcabado=true;
        CanvasPerder.SetActive(true);
        BotonPausa.SetActive(false);
    }

    public void Reintentar()
    {
        Canon.Bloqueado = false;
        CanvasPerder.SetActive(false);
        BotonPausa.SetActive(true);
        juegoAcabado = false;
        DisparosPorJuego = 5;
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
    }

    public void RegresarAPantallaPrincipal()
    {
        Canon.Bloqueado = false;
        BotonPausa.SetActive(true);
        juegoAcabado = false;
        DisparosPorJuego = 5;
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(0);
        

    }

    public void ActualizarTexto()
    {
        NumeroDeDisparos.text = "Disparos restantes: " + DisparosPorJuego;
    }

    public void SiguienteNivel()
    {
        Canon.Bloqueado = false;
        BotonPausa.SetActive(true);
        juegoAcabado = false;
        DisparosPorJuego = 10;
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(2);
        
    }

    public void ReintentarNivel2()
    {
        Canon.Bloqueado = false;
        CanvasPerder.SetActive(false);
        BotonPausa.SetActive(true);
        juegoAcabado = false;
        DisparosPorJuego = 10;
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        

    }

   
}
