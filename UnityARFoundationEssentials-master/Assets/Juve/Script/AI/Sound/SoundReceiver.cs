using UnityEngine;

//Contain Agent Awareness Technique
namespace GhostGame
{
    public class SoundReceiver : MonoBehaviour
    {
        public float soundThreshold;

        [SerializeField]
        NormalGhostAIAgent agent;

        void Start()
        {

        }

        public virtual void Receive()
        {
            agent.currentState = new StateAttack(agent);
        }
    }
}