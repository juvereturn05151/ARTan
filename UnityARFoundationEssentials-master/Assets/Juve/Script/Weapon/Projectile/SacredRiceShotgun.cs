using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class SacredRiceShotgun : UsableObject
    {
        [SerializeField]
        int bulletCount;

        [SerializeField]
        float spreadAngle;

        [SerializeField]
        Projectile projectile;

        List<Quaternion> bullets;

        public override void Use()
        {
            Fire();
        }

        void Fire()
        {
            bullets = new List<Quaternion>(bulletCount);
            for (int i = 0; i < bulletCount; i++)
            {
                bullets.Add(Quaternion.Euler(Vector3.zero));
            }

            Instantiate(projectile, transform.position, transform.rotation);

            for (int i = 0; i < bullets.Count; i++)
            {
                bullets[i] = Random.rotation;
                Projectile p = Instantiate(projectile, transform.position, transform.rotation);
                p.transform.rotation = Quaternion.RotateTowards(p.transform.rotation, bullets[i], spreadAngle);
            }
        }
    }
}