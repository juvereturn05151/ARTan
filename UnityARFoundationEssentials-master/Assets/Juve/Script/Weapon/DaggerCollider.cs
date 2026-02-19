using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class DaggerCollider : MonoBehaviour
    {
        private void OnEnable()
        {
            this.transform.position = new Vector3(0, -0.0355f, 0.1811f);
            this.transform.rotation = Quaternion.Euler(0, 90, 0);
        }

        public void OnTriggerEnter(Collider other)
        {
            if (GameManager.instance.CurrentGameState == GameState.HuntTreasure)
            {
                if (other.gameObject.GetComponent<EnemyProjectile>())
                {
                    other.gameObject.GetComponent<EnemyProjectile>().BeingCounter();
                }
            }
        }
    }
}