using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class StateDeath : State
    {
        NormalGhostAIAgent normalGhostAIAgent;

        float beginTime;

        public StateDeath(AIAgent ai)
        {
            beginTime = Time.time;
            this.AI_Agent = ai;
            normalGhostAIAgent = AI_Agent as NormalGhostAIAgent;
        }

        public override void OnEntry()
        {
            SoundManager.Instance.Play(normalGhostAIAgent.GetGhostAgent().DeathSound);
            if (normalGhostAIAgent != null)
            {
                normalGhostAIAgent.GetGhostAgent().SetActiveTalisman(true);
            }

        }

        public override void OnState()
        {
            if (Time.time >= beginTime + AI_Agent.DeathTime)
            {
                if (normalGhostAIAgent)
                {
                    normalGhostAIAgent.GetGhostAgent().CreateDeathExplosion();
                    normalGhostAIAgent.GetGhostAgent().DestroyItself();
                }
                
            }
        }

        public override void OnExit()
        {

        }
    }
}
