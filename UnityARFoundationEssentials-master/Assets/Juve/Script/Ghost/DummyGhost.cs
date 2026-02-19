using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class DummyGhost : Ghost
    {
        public override void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.tag == "Weapon")
            {
                //DecreaseHealth();
                AIAgent.currentState = new StateDeath(AIAgent);
            }
            if (collision.gameObject.tag == "TalismanProjectile")
            {
                //DecreaseHealth();
                SetActiveTalisman(true);
            }
            if (collision.gameObject.tag == "Dagger")
            {
                CreateDeathExplosion();
                DecreaseHealth();
            }
        }

        public override void OnTriggerEnter(Collider collision)
        {
            if (collision.gameObject.tag == "Weapon")
            {
                Destroy(collision.gameObject);
                //AIAgent.currentState = new StateDeath(AIAgent);
            }
            if (collision.gameObject.tag == "TalismanProjectile")
            {
                //DecreaseHealth();
                SetActiveTalisman(true);
            }
            if (collision.gameObject.tag == "Dagger")
            {
                DecreaseHealth();
            }
        }
    }
}