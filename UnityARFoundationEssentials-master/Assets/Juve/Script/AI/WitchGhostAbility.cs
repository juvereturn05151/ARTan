using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class WitchGhostAbility : MonoBehaviour
    {

        [SerializeField]
        protected NormalGhostAIAgent AIAgent;

        int randomSpawnPointNumber;

        [SerializeField]
        Vector3[] spawnIllusionPositions = new Vector3[4];

        [SerializeField]
        Animator motionAnimator;

        [SerializeField]
        GameObject hitBox;

        [SerializeField]
        string OnWarpSound;

        [SerializeField]
        string OnThreatenSound;

        public void UseAbility()
        {
            if (AIAgent.TargetPlayer)
            {
                ChangeToThreatAnimation(true);

                RandomSpawnPosition();

                 for (int index = 0; index < 4; index++)
                 {
                     if (index == randomSpawnPointNumber)
                     {
                        Vector3 newPos = AIAgent.TargetPlayer.transform.position + spawnIllusionPositions[index];
                        newPos = new Vector3(newPos.x, AIAgent.OriginalPosition.y, newPos.z);
                        AIAgent.transform.position = newPos;
                     }

              }
            }

        }


        public void PlayOnWarpSound()
        {
            SoundManager.Instance.Play(OnWarpSound);
        }

        public void PlayOnThreatenSound()
        {
            SoundManager.Instance.Play(OnThreatenSound);
        }

        public void Attack()
        {
            hitBox.SetActive(true);
        }

        void RandomSpawnPosition()
        {
            randomSpawnPointNumber = Random.Range(0,3);
        }

        public void ChangeToThreatAnimation(bool thr)
        {
            if (motionAnimator)
            {
                motionAnimator.SetBool("Threat", thr);
            }
        }

        public void EndAttack()
        {
            hitBox.SetActive(false);
            if (motionAnimator)
            {
                if (AIAgent.TargetPlayer != null)
                {
                    if ((AIAgent.TargetPlayer.transform.position - AIAgent.transform.position).sqrMagnitude >= 0.1f)
                    {
                        motionAnimator.SetBool("Threat", false);
                        motionAnimator.SetBool("Attack", false);
                        AIAgent.currentState = new StateAttack(AIAgent);
                    }
                }
                else
                {
                    motionAnimator.SetBool("Threat", false);
                    motionAnimator.SetBool("Attack", false);
                    AIAgent.currentState = new StateMoveAround(AIAgent);
                }

            }
        }


    }
}