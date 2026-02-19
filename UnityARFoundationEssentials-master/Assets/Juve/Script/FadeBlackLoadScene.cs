using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FadeBlackLoadScene : Singleton<FadeBlackLoadScene>
{
    private string sceneNameToBeLoaded;

    [SerializeField]
    Image blackImage;

    bool fadeIn = false;

    bool fadeOut = false;

    private void Start()
    {
        fadeIn = true;
    }

    public void LoadScene(string _sceneName)
    {
        sceneNameToBeLoaded = _sceneName;

        fadeOut = true;

    }

    private void Update()
    {
        if (blackImage)
        {
            if (fadeIn)
            {
                blackImage.color -= new Color(0f, 0f, 0f, Time.deltaTime);
                if (blackImage.color.a <= 0.0f)
                {
                    fadeIn = false;
                }
            }
            if(fadeOut)
            {
                blackImage.color += new Color(0f, 0f, 0f, Time.deltaTime);
                if (blackImage.color.a >= 1.0f)
                {
                    fadeOut = false;

                    SceneManager.LoadScene(sceneNameToBeLoaded);
                }
            }
        }
    }


}
