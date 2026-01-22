
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    //[SerializeField] private ValorFuerza datosFuerza;
    //public GameObject MenuOpciones;
    public GameObject MenuInicial;

    public void Awake()
    {
        //datosFuerza.Resetear();
    }
    public void IniciarJuego()
    {
        SceneManager.LoadScene(1);
    }

    public void finalizarJuego()
    {
        Application.Quit();
    }

    //public void MostrarOpciones()
    //{
    //    MenuInicial.SetActive(false);
    //    MenuOpciones.SetActive(true);
    //}

    public void MostrarMenuInicial()
    {
       // MenuOpciones.SetActive(false);
        MenuInicial.SetActive(true);
    }


}
