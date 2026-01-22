using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Fuerza_Bola")]
public class ValorFuerza : ScriptableObject
{
    [Range(0.5f, 3f)]
    public float FuerzaBola = 1f;
    public float Fuerzainicial;

    //private void OnEnable()
    //{

    //    Fuerzainicial = 1f;
    //}

    //public void Resetear()
    //{
    //    FuerzaBola = Fuerzainicial;
    //}
    //public void Start()
    //{
    //    FuerzaBola = 1f;
    //}

    public void CambiarFuerza(float nuevaFuerza)
    {
        FuerzaBola = nuevaFuerza;
    }

  
}
