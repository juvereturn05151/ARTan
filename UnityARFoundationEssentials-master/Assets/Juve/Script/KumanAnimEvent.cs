using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KumanAnimEvent : MonoBehaviour
{
    void StopAnim()
    {
        if (GetComponent<Animator>())
        {
            GetComponent<Animator>().enabled = false;
        }
    }
}
