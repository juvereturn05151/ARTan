using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class ShotgunSpawner : Projectile
    {

        [SerializeField]
        int bulletCount;

        [SerializeField]
        float spreadAngle;

        [SerializeField]
        Projectile projectile;

        List<Quaternion> bullets;
        // Start is called before the first frame update
        public override void Start()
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

            Destroy(this.gameObject);
        }

        // Update is called once per frame
         public override void Update()
        {

        }
    }
}
