using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class KrasueAIAgent : NormalGhostAIAgent
    {

        [SerializeField]
        Transform Gunner;

        [SerializeField]
        Projectile bloodBullet;

        public Projectile GetBloodBullet()
        {
            return bloodBullet;
        }


        [Tooltip("shooting frequency. the higher the more frequent")]
        [SerializeField]
        float fireRate = 1.0f;
        //Cooldown time for the next fire
        float nextFire = 0.0f;
        //keep track of the curren cooldown time
        float currentFireCount = 0.0f;

        [SerializeField]
        float closeEnoughToShoot = 0.1f;
        public float CloseEnoughToShoot
        {
            get { return closeEnoughToShoot; }
            set { closeEnoughToShoot = value; }
        }

        public void Shoot()
        {
            //Add Time to currentFireCount
            currentFireCount += Time.deltaTime;

            //Check If Players Press Spacebar
            //callAttackCount > nextFire: A Condition That Prevent Player From Shooting Rapidly
            if (currentFireCount > nextFire)
            {
                //SpawnBullet
                Instantiate(bloodBullet, Gunner.position, Gunner.rotation);

                //Reset The CoolDown Time(Make The Character Able To Shoot Again)
                nextFire = fireRate;
                currentFireCount = 0.0f;
            }
        }

        public override void Start()
        {
            base.Start();
            if (Gunner == null)
            {
                Gunner = this.gameObject.transform;
            }
        }


    }
}