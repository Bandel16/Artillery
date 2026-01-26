using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ModificacionFuerza : MonoBehaviour
{
    [SerializeField] private ValorFuerza datosFuerza;
    [SerializeField] private Slider sliderModificacionFuerza;

    private void Start()
    {
        // Al entrar a la escena, el slider toma el valor guardado
        sliderModificacionFuerza.value = datosFuerza.FuerzaBola;

        // Cada vez que el slider cambie, se guarda el valor
        sliderModificacionFuerza.onValueChanged.AddListener(CambiarValor);
    }
   

    public void CambiarValor(float valor)
    {
        datosFuerza.CambiarFuerza(valor);
    }
}
