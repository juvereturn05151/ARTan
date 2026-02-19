using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script initialize abstract class for state machine
/// </summary>
namespace GhostGame
{
    public abstract class State
    {
        public AIAgent AI_Agent { get; set; }
        public State() { }
        public State(AIAgent ai)
        {
            AI_Agent = ai;
        }

        public abstract void OnState();
        public abstract void OnEntry();
        public abstract void OnExit();
    }
}