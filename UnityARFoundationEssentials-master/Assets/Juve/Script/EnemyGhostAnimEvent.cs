using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class EnemyGhostAnimEvent : MonoBehaviour
    {
        [SerializeField]
        Ghost ghostAgent;

        [SerializeField]
        string OnAwakeSoundName;

        [SerializeField]
        string OnAttackSoundName;

        public void DestroyItself()
        {
            if (ghostAgent)
                ghostAgent.DestroyItself();
        }

        public void Move()
        {
            if (ghostAgent)
                ghostAgent.GetAIAgent().currentState = new StateMoveAround(ghostAgent.GetAIAgent());
        }

        public void PlayOnAttackSound()
        {
            SoundManager.Instance.Play(OnAttackSoundName);
        }

        public void PlayOnAwakeSound()
        {
            SoundManager.Instance.Play(OnAwakeSoundName);
        }
    }
}