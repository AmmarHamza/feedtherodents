using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomNutCreation : MonoBehaviour
{
    public GameObject[] nuts = new GameObject[3];
    int random;

    private void OnEnable()
    {
        random = Random.Range(0, nuts.Length);
        nuts[random].SetActive(true);
    }
    private void OnDisable()
    {
        nuts[random].SetActive(false);
    }
}
