using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class HumanAnimationEvent : MonoBehaviour
    {
        [SerializeField]
        Human humanAgent;

        public void SpawnGhost()
        {
            humanAgent.SpawnGhost();
        }
    }
}