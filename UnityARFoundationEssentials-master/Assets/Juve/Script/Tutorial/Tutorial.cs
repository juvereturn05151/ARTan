using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
    int index = 0;

    [SerializeField]
    private List<GameObject> tutorials = new List<GameObject>();

    [SerializeField]
    private Button nextButton;
    // Start is called before the first frame update
    void Awake()
    {
        nextButton.onClick.AddListener(Next);
    }

    void Start()
    {

    }

    void Next()
    {

        tutorials[index++].SetActive(false);
        tutorials[index].SetActive(true);

        if (index == tutorials.Count-1)
        {
            nextButton.gameObject.SetActive(false);
        }
    }
}
