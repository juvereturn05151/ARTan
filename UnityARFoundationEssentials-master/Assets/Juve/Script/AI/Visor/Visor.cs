using UnityEngine;

//Contain Agent Awareness Technique
namespace GhostGame
{
    public class Visor : MonoBehaviour
    {
        public string tagWall = "Wall";
        public string tagTarget = "Player";

        public NormalGhostAIAgent normalGhostAiAgent;

        void OnTriggerStay(Collider coll)
        {
            if (CheckIfHitWall(coll) == true)
            {
                return;
            }

            if (CheckValidToChasePlayer(coll) == false)
            {
                return;
            }

        }

        protected bool CheckIfHitWall(Collider coll)
        {
            string tag = coll.gameObject.tag;
            if (!tag.Equals(tagTarget))
                return true;
            GameObject target = coll.gameObject;
            Vector3 agentPos = normalGhostAiAgent.transform.position;
            Vector3 targetPos = target.transform.position;
            Vector3 direction = targetPos - agentPos;
            float length = direction.magnitude;
            direction.Normalize();
            Ray ray = new Ray(agentPos, direction);
            RaycastHit[] hits;
            hits = Physics.RaycastAll(ray, length);
            int i;
            for (i = 0; i < hits.Length; i++)
            {
                GameObject hitObj;
                hitObj = hits[i].collider.gameObject;
                tag = hitObj.tag;
                if (tag.Equals(tagWall))
                    return true;
            }
            return false;
        }

        protected bool CheckValidToChasePlayer(Collider coll)
        {
            string tag = coll.gameObject.tag;
            if (GameManager.instance.CurrentGameState != GameState.HuntTreasure)
            {
               // Debug.Log("CurrentGameState is false");
                return false;
            }
            if (normalGhostAiAgent.GetGhostAgent().GetStunned())
            {
               // Debug.Log("stun is true");
                return false;
            }
            if (normalGhostAiAgent.GetGhostAgent().GetDeath())
            {
               // Debug.Log("death is true");
                return false;
            }
            if (!tag.Equals(tagTarget))
            {
                // Debug.Log("tagTarget is false");
                return false;
            }
            else
            {
                normalGhostAiAgent.TargetPlayer = coll.gameObject.GetComponent<Player>();
            }
            return true;
        }

    }
}
