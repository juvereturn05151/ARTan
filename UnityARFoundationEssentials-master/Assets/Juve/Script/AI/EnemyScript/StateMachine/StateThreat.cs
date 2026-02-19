using UnityEngine;

namespace GhostGame
{
    public class StateThreat : State
    {
        BurningGhostAIAgent BurningGhostAIAgent;

        public StateThreat(AIAgent ai)
        {
            this.AI_Agent = ai;
            BurningGhostAIAgent = AI_Agent as BurningGhostAIAgent;
        }

        public override void OnEntry()
        {

        }

        public override void OnState()
        {
            //
            Vector3 targetDistance = AI_Agent.GetDestination() - AI_Agent.transform.position;
            AI_Agent.LookTowardDestination();

            if (BurningGhostAIAgent)
            {
                if (targetDistance.sqrMagnitude <= BurningGhostAIAgent.CloseEnoughToShoot)
                {
                    AI_Agent.currentState = new StateAttack(AI_Agent);
                }

            }

        }

        public override void OnExit()
        {

        }
    }
}