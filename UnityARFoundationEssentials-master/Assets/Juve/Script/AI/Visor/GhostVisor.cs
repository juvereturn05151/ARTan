using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class GhostVisor : Visor
    {
        bool following = false;

        float beginOutOfSightTime;

        [SerializeField]
        float cooldownPlayerLostTime = 3.0f;

        bool outOfSight = true;

        public virtual void Update()
        {
            if (outOfSight == true && following == true)
            {
                if (Time.time >= beginOutOfSightTime + cooldownPlayerLostTime)
                {
                    following = false;
                    normalGhostAiAgent.TargetPlayer = null;
                    if (!normalGhostAiAgent.GetGhostAgent().GetDeath())
                    {
                        normalGhostAiAgent.currentState = new StateMoveAround(normalGhostAiAgent);
                    }
                }
            }
        }

        void OnTriggerStay(Collider coll)
        {
            if (GameManager.instance.CurrentGameState != GameState.HuntTreasure)
                return;

            if (CheckIfHitWall(coll) == true)
            {
                return;
            }

            if (CheckValidToChasePlayer(coll) == false)
            {
                return;
            }

            if (!normalGhostAiAgent.GetGhostAgent().GetDeath())
            {
                SoundManager.Instance.Play(normalGhostAiAgent.GetGhostAgent().OnSeePlayerSound);
                normalGhostAiAgent.currentState = new StateAttack(normalGhostAiAgent);
            }

            following = true;
            outOfSight = false;


        }

        public virtual void OnTriggerExit(Collider coll)
        {
            if (CheckValidToChasePlayer(coll) == true)
            {
                outOfSight = true;
                beginOutOfSightTime = Time.time;
            }
        }
    }
}