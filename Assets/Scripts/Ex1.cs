using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex1 : MonoBehaviour
{
    [SerializeField] private int valoreTab;

    void Start()
    {
        for (int i = 0; i < 10; i++)
        {
            int risultato = (i + 1) * valoreTab;
            Debug.Log(risultato);
        }
    }
}
