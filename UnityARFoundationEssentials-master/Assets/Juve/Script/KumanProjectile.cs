using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class KumanProjectile : NavigationProjectile
    {
        [SerializeField]
        Animator anim;

        public override IEnumerator WaitAndNavigate(float waitTime)
        {

            yield return base.WaitAndNavigate(waitTime);

            if (anim)
                anim.enabled = true;

            SoundManager.Instance.Play("FollowMe");
        }

        public override void OnDestroy()
        {
            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickUseKuman)
            {
                GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.Free);
            }
            base.OnDestroy();
        }
    }
}