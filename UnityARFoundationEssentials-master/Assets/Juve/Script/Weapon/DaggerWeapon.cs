using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class DaggerWeapon : UsableObject
    {
        [SerializeField]
        BoxCollider boxCollider;

        [SerializeField]
        Animator animator;

        [SerializeField]
        GameObject dagger;

        ActionToBeKilled CurrentKillingAction;

        [SerializeField]
        Projectile[] projs;

        [SerializeField]
        Transform gunner;

        public void StraightAttack()
        {
            CurrentKillingAction = ActionToBeKilled.DaggerStraight;
            SetActiveBoxCollider(true);
            animator.SetBool("Straight", true);
        }

        public void RightAttack()
        {
            CurrentKillingAction = ActionToBeKilled.DaggerRight;
            SetActiveBoxCollider(true);
            animator.SetBool("Right", true);
        }

        public void LeftAttack()
        {
            CurrentKillingAction = ActionToBeKilled.DaggerLeft;
            SetActiveBoxCollider(true);
            animator.SetBool("Left", true);
        }

        public void Counter()
        {
            SetActiveBoxCollider(true);
            animator.SetBool("Counter", true);
        }

        void SetActiveBoxCollider(bool active)
        {
            boxCollider.enabled = active;
        }

        public override void Use()
        {
            if (SwipeManager.instance.SwipeUp)
            {
                StraightAttack();
            }
            else if (SwipeManager.instance.SwipeDown)
            {
                Counter();
            }
            else if (SwipeManager.instance.SwipeLeft)
            {
                LeftAttack();
            }
            else if (SwipeManager.instance.SwipeRight)
            {
                RightAttack();
            }
        }



        public void SpawnStraightProjectile()
        {
            Instantiate(projs[0], gunner.transform.position, gunner.transform.rotation);
        }

        public void SpawnLeftProjectile()
        {
            Instantiate(projs[1], gunner.transform.position, gunner.transform.rotation);
        }

        public void SpawnRigftProjectile()
        {
            Instantiate(projs[2], gunner.transform.position, gunner.transform.rotation);
        }

        public void CheckHitGhost()
        {
            /*Debug.Log("Before I found");
            Ray ray = GameManager.instance.getCamera().ScreenPointToRay(GameManager.instance.getCamera().ViewportToScreenPoint(new Vector3(0.5f, 0.5f)));
            RaycastHit hitObject;
            if (Physics.Raycast(ray, out hitObject))
            {
                AdvancedGhost advGhost = hitObject.transform.GetComponent<AdvancedGhost>();
                if (advGhost != null)
                {
                    Debug.Log("I Found");
                    advGhost.CheckKillingAction(CurrentKillingAction);
                }
            }*/
            Instantiate(projs[1], gunner.transform.position, gunner.transform.rotation);
        }

        public void EndUse()
        {
            SetActiveBoxCollider(false);
            animator.SetBool("Straight", false);
            animator.SetBool("Right", false);
            animator.SetBool("Left", false);
            animator.SetBool("Counter", false);
        }

        private void OnEnable()
        {
            this.transform.position = new Vector3(0, 0, 0);
            this.transform.rotation = Quaternion.Euler(0, 0, 0);

            dagger.SetActive(true);
        }

        private void OnDisable()
        {
            dagger.SetActive(false);
        }
    }
}