using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        int numeroEntero = 16;
        float numeroDecimal = 1.80f;
        string letras = "Martin";
        bool VerdaderooFalso = false;

        Debug.Log("Mi nombre es "+ letras + ", tengo "  + numeroEntero + ", mido " + numeroDecimal + " metros y es "  + VerdaderooFalso + " que soy donante de organos.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
