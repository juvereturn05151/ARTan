using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    [SerializeField]
    private Button StartButton;

    [SerializeField]
    private Button ExitButton;

    void Awake()
    {
        StartButton.onClick.AddListener(OnButtonStart);
        ExitButton.onClick.AddListener(OnButtonExit);
    }

    void OnButtonStart()
    {
        WaitAndLoad.Instance.LoadScene("GameScene");

    }

    void OnButtonExit()
    {
        Application.Quit();
    }
}
