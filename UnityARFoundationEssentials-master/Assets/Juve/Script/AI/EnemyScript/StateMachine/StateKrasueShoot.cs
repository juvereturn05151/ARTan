using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class StateKrasueShoot : State
    {
        KrasueAIAgent krasueAIAgent;

        public StateKrasueShoot(AIAgent ai)
        {
            this.AI_Agent = ai;
            krasueAIAgent = AI_Agent as KrasueAIAgent;
        }

        public override void OnEntry()
        {

            if (krasueAIAgent != null)
            {
                krasueAIAgent.GetGhostAgent().ChangeToAggresiveMode();
            }

            AI_Agent.SetDestination(AI_Agent.TargetPlayer.transform.position);

        }

        public override void OnState()
        {
            AI_Agent.LookTowardDestination();
            if (krasueAIAgent != null)
            {
                krasueAIAgent.Shoot();
                krasueAIAgent.Warp();
            }

        }

        public override void OnExit()
        {
            AI_Agent.RevertToNormalSpeed();
        }
    }
}