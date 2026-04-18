using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
            int numeroEntero = 10;
        float numeroDecimal = 1.80f;
        string letras = "Martin";
        bool VerdaderooFalso = true;

        Debug.Log("Numero: " + numeroEntero);
        Debug.Log("Altura: " + numeroDecimal);
        Debug.Log("Nombre: " + letras);
        Debug.Log("Es estudiante: " + VerdaderooFalso);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
