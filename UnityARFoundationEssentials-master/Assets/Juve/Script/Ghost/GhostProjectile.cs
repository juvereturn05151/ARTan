using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class GhostProjectile : EnemyProjectile
    {
        public override void Start()
        {
            base.Start();
            Vector3 targetDirection = GameManager.instance.GetPlayer().transform.position - transform.position;
            transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, targetDirection, 3.0f, 0.0f));
        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "Weapon")
            {
                Destroy(this.gameObject);
            }
        }
    }
}