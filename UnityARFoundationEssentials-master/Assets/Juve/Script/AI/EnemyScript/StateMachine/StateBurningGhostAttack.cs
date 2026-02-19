using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class StateBurningGhostAttack : State
    {
        BurningGhostAIAgent BurningGhostAIAgent;

        AdvancedGhost advancedGhostAgent;

        public StateBurningGhostAttack(AIAgent ai)
        {
            this.AI_Agent = ai;
            BurningGhostAIAgent = AI_Agent as BurningGhostAIAgent;
            if (BurningGhostAIAgent != null)
            {
                advancedGhostAgent = BurningGhostAIAgent.GetGhostAgent() as AdvancedGhost;
            }
        }

        public override void OnEntry()
        {

            if (advancedGhostAgent != null)
            {
                advancedGhostAgent.ChangeToAttackAnimation(true);
            }

        }

        public override void OnState()
        {
            BurningGhostAIAgent.SetDestination(GameManager.instance.GetPlayer().transform.position);
            BurningGhostAIAgent.LookTowardDestination();
        }

        public override void OnExit()
        {
            AI_Agent.RevertToNormalSpeed();
            if (advancedGhostAgent != null)
            {
                advancedGhostAgent.ChangeToAttackAnimation(false);
            }
        }
    }
}