using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class NavigationProjectile : Projectile
    {
        private IEnumerator coroutine;

        [SerializeField]
        float waittime = 1.0f;

        Treasure treasure;
        public override void Start()
        {
            base.Start();
            treasure = FindObjectOfType<Treasure>();

            coroutine = WaitAndNavigate(waittime);
            StartCoroutine(coroutine);

        }

        // Update is called once per frame
        public override void Update()
        {
            base.Update();
        }

        public virtual IEnumerator WaitAndNavigate(float waitTime)
        {
            yield return new WaitForSeconds(waitTime);
            LookForTreasure();
        }

        void LookForTreasure()
        {
            if (treasure)
            {
                Vector3 targetDirection = treasure.transform.position - transform.position;
                transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, targetDirection, 3.0f, 0.0f));
            }
        }
    }
}