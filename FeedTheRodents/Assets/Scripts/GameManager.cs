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
    bool[] filledPos = new bool[8];
    public RectTransform[] holePosition = new RectTransform[8];
    public Transform Parent;

    public static int numOfRodents;

    public GameObject[] hearts = new GameObject[3];
    int numOfHearts = 3;

    public GameObject LeaderboardBackground;
    public GameObject DimPanel;

    AudioSource audioS;
    public AudioClip eatingSound;
    public AudioClip wrong;
    // Start is called before the first frame update
    void Start()
    {
        RodentPool();
        InvokeRepeating("RodentPlacement",1,5);
        audioS = GetComponent<AudioSource>();
    }
    // Update is called once per frame
    void Update()
    {
        if(numOfHearts <= 0)
        {
            Time.timeScale = 0;
            LeaderboardBackground.SetActive(true);
            DimPanel.SetActive(true);
        }
        else
        {
            Time.timeScale = 1;
        }
    }
    void RodentPool()
    {
        for (int i = 0; i < Mice.Length; i++)
        {
            Mice[i] = Instantiate(Mouse, Parent);
            Mice[i].SetActive(false);

            Hamsters[i] = Instantiate(Hamster, Parent);
            Hamsters[i].SetActive(false);

            Squirrels[i] = Instantiate(Squirrel, Parent);
            Squirrels[i].SetActive(false);
        }
    }
    void RodentPlacement()
    {
        int aciveRodents = Random.Range(1, 6);
        
        for (int i = 0; i < Mice.Length; i++)
        {
            if (Mice[i].activeInHierarchy)
            {
                if (!Mice[i].transform.Find("Ate").gameObject.activeInHierarchy)
                {
                    MinusHeart();
                }
                Mice[i].SetActive(false);
                Mice[i].transform.Find("Ate").gameObject.SetActive(false);
                Mice[i].transform.Find("Cloud").gameObject.SetActive(true);
            }
            if (Hamsters[i].activeInHierarchy)
            {
                if (!Hamsters[i].transform.Find("Ate").gameObject.activeInHierarchy)
                {
                    MinusHeart();
                }
                Hamsters[i].SetActive(false);
                Hamsters[i].transform.Find("Ate").gameObject.SetActive(false);
                Hamsters[i].transform.Find("Cloud").gameObject.SetActive(true);
            }
            if (Squirrels[i].activeInHierarchy)
            {
                if (!Squirrels[i].transform.Find("Ate").gameObject.activeInHierarchy)
                {
                    MinusHeart();
                }
                Squirrels[i].SetActive(false);
                Squirrels[i].transform.Find("Ate").gameObject.SetActive(false);
                Squirrels[i].transform.Find("Cloud").gameObject.SetActive(true);
            }
        }
        if(numOfHearts > 0)
        {
            for (int i = 0; i < filledPos.Length; i++)
            {
                filledPos[i] = false;
                holePosition[i].tag = "Untagged";
            }
            for (int i = 0; i < aciveRodents; i++)
            {
                int rodentType = Random.Range(0, 3);
                if (rodentType == 0)
                {
                    Mice[i].SetActive(true);
                    ChoosePosition(Mice[i]);
                }
                else if (rodentType == 1)
                {
                    Hamsters[i].SetActive(true);
                    ChoosePosition(Hamsters[i]);
                }
                else
                {
                    Squirrels[i].SetActive(true);
                    ChoosePosition(Squirrels[i]);
                }
            }
        }
    }
    void ChoosePosition(GameObject rodent)
    {
        int randomPos = Random.Range(0, 8);
        while (filledPos[randomPos])
        {
            randomPos = Random.Range(0, 8);
        }
        rodent.transform.position = holePosition[randomPos].position;
        holePosition[randomPos].tag = rodent.tag;
        if (holePosition[randomPos].anchoredPosition.x > 0 && rodent.transform.localScale.x > 0)
        {
            rodent.transform.localScale = Vector3.Scale(rodent.transform.localScale, new Vector3(-1, 1, 1));
        }
        if (holePosition[randomPos].anchoredPosition.x < 0 && rodent.transform.localScale.x < 0)
        {
            rodent.transform.localScale = Vector3.Scale(rodent.transform.localScale, new Vector3(-1, 1, 1));
        }
        filledPos[randomPos] = true;
    }
    public void FeedButton(GameObject nut)
    {
        nut.SetActive(true);
        nut.transform.position = Input.mousePosition;
    }
    public void StopFeeding(GameObject nut)
    {
        for (int i = 0; i < holePosition.Length; i++)
        {
            if (nut.GetComponent<BoxCollider2D>().OverlapPoint(holePosition[i].position) && nut.tag == holePosition[i].tag)
            {
                Score.score += 5;
                nut.SetActive(false);
                holePosition[i].tag = "Untagged";
                //GetClosestActiveObject(i).SetActive(false);
                GetClosestActiveObject(i).transform.Find("Ate").gameObject.SetActive(true);
                GetClosestActiveObject(i).transform.Find("Cloud").gameObject.SetActive(false);
                audioS.PlayOneShot(eatingSound);
                break;
            }
            else if (nut.GetComponent<BoxCollider2D>().OverlapPoint(holePosition[i].position) && holePosition[i].tag == "Untagged")
            {
                nut.SetActive(false);
            }
            else if (nut.GetComponent<BoxCollider2D>().OverlapPoint(holePosition[i].position) && nut.tag != holePosition[i].tag)
            {
                nut.SetActive(false);
                audioS.PlayOneShot(wrong);
                MinusHeart();
                break;
            }
        }
        nut.SetActive(false);
    }
    void MinusHeart()
    {
        for (int j = 0; j < 3; j++)
        {
            if (hearts[j].activeInHierarchy)
            {
                hearts[j].SetActive(false);
                numOfHearts--;
                break;
            }
        }
    }
    public GameObject GetClosestActiveObject(int rectTransformIndex)
    {
        float minDistance = float.MaxValue;
        GameObject closestObject = null;
        Vector3 position = holePosition[rectTransformIndex].position;
        foreach (GameObject[] array in new GameObject[][] { Mice, Hamsters, Squirrels })
        {
            foreach (GameObject obj in array)
            {
                if (obj.activeInHierarchy)
                {
                    float distance = Vector3.Distance(position, obj.transform.position);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestObject = obj;
                    }
                }
            }
        }
        return closestObject;
    }
}
