using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class ProjectileSpawner : UsableObject
    {
        [SerializeField]
        Projectile projectile;


        public override void Use()
        {
            Fire();
        }

        void Fire()
        {


            Instantiate(projectile, transform.position, transform.rotation);
        }
    }
}