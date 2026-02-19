using UnityEngine;
using System.Collections;
using GhostGame;

public class csDestroyEffect : MonoBehaviour {

    private float beginningTime;

    [SerializeField]
    private float timeToDestroy = 3.0f;

    [SerializeField]
    string soundName;

    

    void Start()
    {
        beginningTime = Time.time;
        SoundManager.Instance.Play(soundName);
    }

    void Update () {
        if (Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.C))
        {
            Destroy(gameObject);
        }

        if (Time.time >= beginningTime + timeToDestroy)
        {
            Destroy(gameObject);
        }
    }
}
