using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class StateStun : State
    {
        NormalGhostAIAgent normalGhostAIAgent;

        float beginTime;

        public StateStun(AIAgent ai)
        {
            this.AI_Agent = ai;
            normalGhostAIAgent = AI_Agent as NormalGhostAIAgent;
        }

        public override void OnEntry()
        {
            beginTime = Time.time;
            if (normalGhostAIAgent != null)
            {
                normalGhostAIAgent.GetGhostAgent().ChangeToStunMode(true);
            }
            else
            {
                AI_Agent.currentState = new StateMoveAround(AI_Agent);
            }

        }

        public override void OnState()
        {
            if (normalGhostAIAgent)
            {
                if (Time.time >= beginTime + normalGhostAIAgent.StunTime)
                {
                    AI_Agent.currentState = new StateMoveAround(AI_Agent);
                }
            }
        }

        public override void OnExit()
        {
            if (normalGhostAIAgent != null)
            {
                normalGhostAIAgent.GetGhostAgent().ChangeToStunMode(false);
                normalGhostAIAgent.GetGhostAgent().ChangeToNormalMode();
            }
            AdvancedGhost advancedGhost = normalGhostAIAgent.GetGhostAgent() as AdvancedGhost;
            if (advancedGhost) 
            {
                advancedGhost.GenerateActionsNeedToBeKilled();
            }
        }
    }
}