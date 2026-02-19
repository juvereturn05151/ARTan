using UnityEngine;

namespace GhostGame
{
    public class StateMoveAround : State
    {

        public StateMoveAround(AIAgent ai)
        {
            this.AI_Agent = ai;

        }

        public override void OnEntry()
        {
            AI_Agent.CloseEnoughToChangeStateOffSet = AI_Agent.OriginalCloseEnoughToChangeStateOffSet;
            SetRandomDestination();
           // Debug.Log(AI_Agent.GetDestination());
        }

        public override void OnState()
        {
            //
            Vector3 targetDistance = AI_Agent.GetDestination() - AI_Agent.transform.position;
//            Debug.Log(targetDistance);
            if (targetDistance.sqrMagnitude <= AI_Agent.CloseEnoughToChangeStateOffSet)
            {
                AI_Agent.currentState = new StateMoveAround(AI_Agent);
            }
            else
            {
                AI_Agent.LookTowardDestination();
                AI_Agent.SeekTarget(AI_Agent.GetDestination());
            }
        }

        public override void OnExit()
        {

        }

        void SetRandomDestination()
        {
            Vector3 newDes = AI_Agent.OriginalPosition + (Random.insideUnitSphere * AI_Agent.AreaMovingOffSet);
            AI_Agent.SetDestination(newDes);
        }
    }
}
