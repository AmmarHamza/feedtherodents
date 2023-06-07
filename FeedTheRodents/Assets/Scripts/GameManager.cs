using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject Mouse;
    public GameObject Hamster;
    public GameObject Squirrel;
    GameObject[] Mice = new GameObject[5];
    GameObject[] Hamsters = new GameObject[5];
    GameObject[] Squirrels = new GameObject[5];
    public RectTransform[] holePosition = new RectTransform[8];
    public Transform Canvas;

    public static int numOfRodents;
    // Start is called before the first frame update
    void Start()
    {
        RodentPool();
        InvokeRepeating("RodentPlacement",1,5);
    }

    // Update is called once per frame
    void Update()
    {
        //StartCoroutine(RodentPlacement());
    }

    void RodentPool()
    {
        for (int i = 0; i < Mice.Length; i++)
        {
            Mice[i] = Instantiate(Mouse, Canvas);
            Mice[i].SetActive(false);

            Hamsters[i] = Instantiate(Hamster, Canvas);
            Hamsters[i].SetActive(false);

            Squirrels[i] = Instantiate(Squirrel, Canvas);
            Squirrels[i].SetActive(false);
        }
    }
    //IEnumerator RodentPlacement()
    //{
    //    int aciveRodents = Random.Range(0, 5);
    //    while (numOfRodents < 5)
    //    {
    //        for (int i = 0; i < aciveRodents; i++)
    //        {
    //            int rodentType = Random.Range(0, 3);
    //            if(rodentType == 0)
    //            {
    //                Mice[i].SetActive(true);
    //                Mice[i].transform.position = holePosition[Random.Range(0, 8)].position;
    //                numOfRodents++;
    //            }
    //            else if(rodentType == 1)
    //            {
    //                Hamsters[i].SetActive(true);
    //                Hamsters[i].transform.position = holePosition[Random.Range(0, 8)].position;
    //                numOfRodents++;
    //            }
    //            else
    //            {
    //                Squirrels[i].SetActive(true);
    //                Squirrels[i].transform.position = holePosition[Random.Range(0, 8)].position;
    //                numOfRodents++;
    //            }
    //        }
    //        yield return new WaitForSeconds(5);
    //        for (int i = 0; i < Mice.Length; i++)
    //        {
    //            if (Mice[i].activeInHierarchy)
    //            {
    //                Mice[i].SetActive(false);
    //                numOfRodents--;
    //            }
    //            if (Hamsters[i].activeInHierarchy)
    //            {
    //                Hamsters[i].SetActive(false);
    //                numOfRodents--;
    //            }
    //            if (Squirrels[i].activeInHierarchy)
    //            {
    //                Squirrels[i].SetActive(false);
    //                numOfRodents--;
    //            }
    //        }
    //    }
    //}
    void RodentPlacement()
    {
        int aciveRodents = Random.Range(1, 6);
        
        for (int i = 0; i < Mice.Length; i++)
        {
            if (Mice[i].activeInHierarchy)
            {
                Mice[i].SetActive(false);
            }
            if (Hamsters[i].activeInHierarchy)
            {
                Hamsters[i].SetActive(false);
            }
            if (Squirrels[i].activeInHierarchy)
            {
                Squirrels[i].SetActive(false);
            }
        }
        for (int i = 0; i < aciveRodents; i++)
        {
            int rodentType = Random.Range(0, 3);
            if (rodentType == 0)
            {
                Mice[i].SetActive(true);
                Mice[i].transform.position = holePosition[Random.Range(0, 8)].position;
            }
            else if (rodentType == 1)
            {
                Hamsters[i].SetActive(true);
                Hamsters[i].transform.position = holePosition[Random.Range(0, 8)].position;
            }
            else
            {
                Squirrels[i].SetActive(true);
                Squirrels[i].transform.position = holePosition[Random.Range(0, 8)].position;
            }
        }
    }
}
