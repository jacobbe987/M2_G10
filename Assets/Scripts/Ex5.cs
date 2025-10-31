using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex5 : MonoBehaviour
{

    [SerializeField] private int dimensione, minimo, massimo, nuovaDim;


    void Start()
    {
        int[] myArr = GeneraArray(dimensione, minimo, massimo);
        int[] newArr = CambiaDimensioneArray(myArr, nuovaDim);

        for (int i = 0; i < newArr.Length; i++)
        {
            Debug.Log(newArr[i]);
        }
    }

    int[] GeneraArray(int dimensione, int minimo, int massimo)
    {
        int[] array = new int[dimensione];

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = Random.Range(minimo, massimo);
        }

        return array;
    }

    int[] CambiaDimensioneArray(int[] inputArray, int dim)
    {
        int[] array = new int[dim];

        if (dim < inputArray.Length)
        {
            for (int i= 0; i < dim; i++)
            {
                array[i] = inputArray[i];
            }
        }

        if (dim > inputArray.Length)
        {
            for (int i = 0; i < dim; i++)
            {
                if (i < inputArray.Length)
                {
                    array[i] = inputArray[i];
                }
                else
                {
                    array[i] = 0;
                }
                
            }
        }

        if (dim == inputArray.Length)
        {
            return inputArray;
        }


        return array;
    }
}
