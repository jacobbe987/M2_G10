using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex3 : MonoBehaviour
{
    [SerializeField] private int dimensione, minimo, massimo;
    
    void Start()
    {
        int[] MyArr = GeneraArray(dimensione, minimo, massimo);
        StampaArray(MyArr);
        TrovaMinimo(MyArr);
        TrovaMassimo(MyArr);


        // Test Esercizio 4
        TrovaMinimi2(MyArr);
        TrovaMassimi2(MyArr);
    }

    int[] GeneraArray(int dimensione, int minimo, int massimo)
    {
        int[] array = new int[dimensione];

        for(int i = 0; i < array.Length; i++)
        {
            array[i] = Random.Range(minimo, massimo);
        }

        return array;
    }

    void StampaArray(int[] inputArray)
    {
        for (int i = 0; i < inputArray.Length; i++)
        {
            Debug.Log(inputArray[i]);
        }
    }

    int TrovaMinimo(int[] inputArray)
    {
        int minimo = inputArray[0];

        for (int i = 0; i < inputArray.Length; i++)
        {
            if (inputArray[i]<minimo)
            {
                minimo = inputArray[i];
            }
        }
        Debug.Log("il numero minore e' " + minimo);
        return minimo;
    }

    int TrovaMassimo(int[] inputArray)
    {
        int massimo = inputArray[0];

        for (int i = 0; i < inputArray.Length; i++)
        {
            if (inputArray[i] > massimo)
            {
                massimo = inputArray[i];
            }
        }
        Debug.Log("il numero maggiore e' " + massimo);
        return massimo;
    }


    // Inizio Esercizio 4

    void TrovaMinimi2(int[] inputArray)
    {
        int minimo = inputArray[0];
        int minimo2 = inputArray[1];

        for (int i = 0; i < inputArray.Length; i++)
        {
            if (inputArray[i] < minimo)
            {
                minimo = inputArray[i];
            }
            else if (inputArray[i]<  minimo2)
            {
                minimo2 = inputArray[i];
            }
        }
        Debug.Log("i due numeri piu piccoli sono " + minimo + " e " + minimo2);
        
    }

    void TrovaMassimi2(int[] inputArray)
    {
        int massimo = inputArray[0];
        int massimo2 = inputArray[1];

        for (int i = 0; i < inputArray.Length; i++)
        {
            if (inputArray[i] > massimo)
            {
                massimo = inputArray[i];
            }
            else if (inputArray[i] > massimo2)
            {
                massimo2 = inputArray[i];
            }
        }
        Debug.Log("i due numeri piu grandi sono " + massimo + " e " + massimo2);
    }
}
