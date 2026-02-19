using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class GhostMasterKillingTool : UsableObject
    {
        [SerializeField]
        string killType;

        [SerializeField]
        Animator animator;

        [SerializeField]
        ObjectShow objectShow;

        [SerializeField]
        GhostMasterKillingEffect killingEffect;

        Human human;

        RaycastHit hitObject;

        [SerializeField]
        string soundName;

        public override void Use()
        {
            CheckForPlayer();
        }


        public void CheckForPlayer()
        {
            Ray ray = GameManager.instance.getCamera().ScreenPointToRay(GameManager.instance.getCamera().ViewportToScreenPoint(new Vector3(0.5f, 0.5f)));

            if (Physics.Raycast(ray, out hitObject))
            {
                human = hitObject.transform.GetComponent<Human>();
                if (human != null)
                {

                    SpawnKillingEffect();

                    OnHitHuman();

                    GameManager.instance.OnUseItemGhostMasterCallBack.Invoke();

                    SoundManager.Instance.Play2(soundName);
                }
            }
        }

        public virtual void SpawnKillingEffect()
        {
            if (killingEffect)
                Instantiate(killingEffect, hitObject.point, hitObject.transform.rotation);
        }

        public virtual void OnHitHuman()
        {
            PlayAnimation(true);
        }

        public void AssignKillerInput()
        {
            if (human)
            {
                human.DecreaseHealthAndAssignKillerInput(killType);

                if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.ExecuteHuman1)
                {
                    GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.ChooseWeapon2);
                }
                if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.ExecuteHuman2)
                {
                    GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.Free);
                }
            }

        }

        public void PlayAnimation(bool atk)
        {
            if(animator)
            animator.SetBool("Attack", atk);
        }

        public void StopAnimation()
        {
            objectShow.SetInUsing(false);
            PlayAnimation(false);
        }
    }
}