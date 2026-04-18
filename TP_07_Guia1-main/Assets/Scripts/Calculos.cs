using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Calculos : MonoBehaviour
{
 int num1 = 16;
 int num2 = 16;
 int resultado;
    // Start is called before the first frame update
    void Start()
    {
        resultado = num1 + num2;
        Debug.Log(resultado);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
