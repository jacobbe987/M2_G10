using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex2 : MonoBehaviour
{
    [SerializeField] private int n, x, y;

    void Start()
    {
        if (IsEven(n) == true)
        {
            Debug.Log("il numero " + n + " e' pari");
        }
        else
        {
            Debug.Log("il numero " + n + " e' dispari");
        }

        if (IsMultipleOf(x, y) == true)
        {
            Debug.Log("il numero " + y + " e' multiplo del numero " + x);
        }
        else
        {
            Debug.Log("il numero " + y + " NON e' multiplo del numero " + x);
        }
    }

    bool IsEven(int a)
    {
        return a % 2 == 0;
    }

    bool IsMultipleOf(int baseNumber, int multiple)
    {
        return multiple % baseNumber == 0;
    }
}
