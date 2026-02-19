using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script checks the type of enemy, then call its own attack state
/// </summary>
namespace GhostGame
{
    public class StateAttack : State
    {
        NormalGhostAIAgent normalGhostAIAgent;
        KrasueAIAgent krasueAIAgent;
        BurningGhostAIAgent BurningGhostAIAgent;

        public StateAttack(AIAgent ai)
        {
            this.AI_Agent = ai;
            normalGhostAIAgent = AI_Agent as NormalGhostAIAgent;
            krasueAIAgent = AI_Agent as KrasueAIAgent;
            BurningGhostAIAgent = AI_Agent as BurningGhostAIAgent;
            if (krasueAIAgent)
            {
                AI_Agent.CloseEnoughToChangeStateOffSet = krasueAIAgent.CloseEnoughToShoot;
            }
            if (BurningGhostAIAgent)
            {
                AI_Agent.CloseEnoughToChangeStateOffSet = BurningGhostAIAgent.CloseEnoughToShoot;
            }
        }

        public override void OnEntry()
        {
            if (normalGhostAIAgent != null)
            {
                normalGhostAIAgent.GetGhostAgent().ChangeToAggresiveMode();
            }
            AI_Agent.SetDestination(AI_Agent.TargetPlayer.transform.position);
            AI_Agent.LookTowardDestination();
            AI_Agent.DoubleSpeed();
        }

        public override void OnState()
        {


            Vector3 targetDistance = AI_Agent.GetDestination() - AI_Agent.transform.position;
            if (targetDistance.sqrMagnitude <= AI_Agent.CloseEnoughToChangeStateOffSet)
            {
                if (krasueAIAgent)
                {
                    krasueAIAgent.currentState = new StateKrasueShoot(AI_Agent);
                }

                if (BurningGhostAIAgent)
                {
                    BurningGhostAIAgent.currentState = new StateBurningGhostAttack(AI_Agent);
                }
            }
            else
            {
                AI_Agent.SeekTarget(AI_Agent.GetDestination());
                AI_Agent.LookTowardDestination();
                /*if (normalGhostAIAgent)
                    normalGhostAIAgent.Warp();*/
            }
        }

        public override void OnExit()
        {
            AI_Agent.RevertToNormalSpeed();
            if (normalGhostAIAgent != null)
            {
                normalGhostAIAgent.GetGhostAgent().ChangeToNormalMode();
            }
        }
    }
}
