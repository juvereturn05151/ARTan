using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class BurningGhostShoot : MonoBehaviour
    {
        [SerializeField]
        Ghost ghost;

        [SerializeField]
        Transform Gunner;

        [SerializeField]
        EnemyProjectile fireBullet;

        public Projectile GetBloodBullet()
        {
            return fireBullet;
        }

        [Tooltip("shooting frequency. the higher the more frequent")]
        [SerializeField]
        float fireRate = 1.0f;
        //Cooldown time for the next fire
        float nextFire = 0.0f;
        //keep track of the curren cooldown time
        float currentFireCount = 0.0f;


        public void Shoot()
        {

            EnemyProjectile fireB = Instantiate(fireBullet, Gunner.position, Gunner.rotation);
            fireB.SetGhostOwner(ghost);

        }

        public void Start()
        {
            if (Gunner == null)
            {
                Gunner = this.gameObject.transform;
            }
        }

    }
}