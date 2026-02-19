using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class BurningGhostAIAgent : NormalGhostAIAgent
    {

        public override void Start()
        {
            if (!ghostAgent)
                ghostAgent = GetComponent<Ghost>();

            RevertToNormalSpeed();
            OriginalPosition = new Vector3(this.transform.position.x, transform.position.y, transform.position.z);
            currentState = new StateIdle(this);
        }

        [SerializeField]
        float closeEnoughToShoot = 0.1f;
        public float CloseEnoughToShoot
        {
            get { return closeEnoughToShoot; }
            set { closeEnoughToShoot = value; }
        }

        
    }
}