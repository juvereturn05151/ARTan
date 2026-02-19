using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class Krasue : Ghost
    {
        [SerializeField]
        GameObject[] KrasueBodyparts;

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.tag == "Weapon")
            {
                DecreaseHealth();
            }
            if (collision.gameObject.tag == "Dagger")
            {
                DecreaseHealth();
            }

            /*if (GetHealth() == 1)
            {
                KrasueBodyparts[0].SetActive(false);
            }*/
        }
        private void OnTriggerEnter(Collider collision)
        {
            if (collision.gameObject.tag == "Weapon")
            {
                DecreaseHealth();
            }
            if (collision.gameObject.tag == "Dagger")
            {
                DecreaseHealth();
            }

            /*if (GetHealth() == 1)
            {
                KrasueBodyparts[0].SetActive(false);
            }*/

        }
    }
}