using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace GhostGame
{
    public class NormalGhostAIAgent : AIAgent
    {
        public virtual void Start()
        {
            if (!ghostAgent)
                ghostAgent = GetComponent<Ghost>();

            RevertToNormalSpeed();
            OriginalPosition = new Vector3(this.transform.position.x, transform.position.y, transform.position.z);
            currentState = new StateMoveAround(this);
        }

        [SerializeField]
        private float rageSpeed;

        [SerializeField]
        protected Ghost ghostAgent;

        public Ghost GetGhostAgent()
        {
            return ghostAgent;
        }


        [SerializeField]
        float stunTime = 5.0f;
        public float StunTime
        {
            get { return stunTime; }
            set { stunTime = value; }
        }

        public override void DoubleSpeed()
        {
            speed = rageSpeed;
        }

        [SerializeField]
        protected GameObject ghostPivot;

        [Tooltip("shooting frequency. the higher the more frequent")]
        [SerializeField]
        float warpRate = 1.0f;
        //Cooldown time for the next fire
        float nextWarp = 0.0f;
        //keep track of the curren cooldown time
        float currentWarpCount = 0.0f;

        [SerializeField]
        float warpRange = 3.0f;

        public void Warp()
        {
            //Add Time to currentFireCount
            currentWarpCount += Time.deltaTime;

            //Check If Players Press Spacebar
            //callAttackCount > nextFire: A Condition That Prevent Player From Shooting Rapidly
            if (currentWarpCount > nextWarp)
            {

                this.transform.position = this.transform.position + (new Vector3(warpRange, 0.0f, 0.0f) * Random.Range(-1f, 1f));

                //Reset The CoolDown Time(Make The Character Able To Shoot Again)
                nextWarp = warpRate;
                currentWarpCount = 0.0f;
            }
        }

        public override void LookTowardDestination()
        {
             Vector3 relativePos = GetDestination() - transform.localPosition;
             Quaternion rotation = Quaternion.LookRotation(relativePos, Vector3.up);
            ghostPivot.transform.rotation = Quaternion.Lerp(ghostPivot.transform.rotation, rotation, Time.deltaTime * 3f);
        }

        public override void RotateTo()
        {

            Vector3 relativePos = GetDestination() - transform.position;
            Quaternion rotation = Quaternion.LookRotation(relativePos, Vector3.up);
            transform.rotation = Quaternion.Lerp(ghostPivot.transform.rotation, rotation, Time.deltaTime * 0.5f);
            Vector3 targetDistance = GetDestination() - transform.position;
        }
    }
}