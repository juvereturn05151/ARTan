using UnityEngine;

namespace GhostGame
{
    public class AIAgent : MonoBehaviour
    {
        //use to store the current state or behavior of the enemy
        private State _currentState;
        public State currentState
        {
            get { return _currentState; }
            set
            {
                if (_currentState != null)
                {
                    _currentState.OnExit();
                }
                _currentState = value;
                _currentState.OnEntry();
            }
        }

        private Vector3 originalPosition;
        public Vector3 OriginalPosition
        {
            get { return originalPosition; }
            set { originalPosition = value; }
        }

        [SerializeField]
        float originalCloseEnoughToChangeStateOffSet = 0.1f;
        public float OriginalCloseEnoughToChangeStateOffSet
        {
            get { return originalCloseEnoughToChangeStateOffSet; }
            set { originalCloseEnoughToChangeStateOffSet = value; }
        }

        [SerializeField]
        float closeEnoughToChangeStateOffSet = 0.1f;
        public float CloseEnoughToChangeStateOffSet
        {
            get { return closeEnoughToChangeStateOffSet; }
            set { closeEnoughToChangeStateOffSet = value; }
        }

        [SerializeField]
        private float defaultSpeed;

        protected float speed;

        Vector3 destination;
        public void SetDestination(Vector3 newDestination)
        {
            destination = newDestination;
            destination.y = originalPosition.y;
        }
        public Vector3 GetDestination()
        {
            return destination;
        }

        [SerializeField]
        float areaMovingOffSet = 3.0f;
        public float AreaMovingOffSet
        {
            get { return areaMovingOffSet; }
            set { areaMovingOffSet = value; }
        }

        [SerializeField]
        float deathTime = 3.0f;
        public float DeathTime
        {
            get { return deathTime; }
            set { deathTime = value; }
        }

        Player targetPlayer;
        public Player TargetPlayer
        {
            get { return targetPlayer; }
            set { targetPlayer = value; }
        }




        void Start()
        {
            closeEnoughToChangeStateOffSet = originalCloseEnoughToChangeStateOffSet;
            RevertToNormalSpeed();
            OriginalPosition = transform.position;
            currentState = new StateIdle(this);
        }

        void Update()
        {
            currentState.OnState();
        }

        //Move toward target
        public void SeekTarget(Vector3 targetPosition)
        {
            Vector3 position = transform.position;
            Vector3 targetDirection = targetPosition - transform.position;
            Vector3 desireVelocity = Vector3.Normalize(targetDirection) * speed;

            position += desireVelocity * Time.deltaTime;
            transform.position = position;
        }

        public virtual void LookTowardDestination()
        {
            Vector3 relativePos = destination - transform.position;
            Quaternion rotation = Quaternion.LookRotation(relativePos, Vector3.up);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * 0.5f);
        }

        public virtual void RotateTo()
        {
            Debug.Log("RotateTo");
            Vector3 relativePos = GetDestination() - transform.position;
            Quaternion rotation = Quaternion.LookRotation(relativePos, Vector3.up);
            transform.rotation = Quaternion.Lerp(transform.rotation, rotation, Time.deltaTime * 0.5f);
            Vector3 targetDistance = GetDestination() - transform.position;
        }

        public virtual void DoubleSpeed()
        {
            speed *= 2;
        }

        public void RevertToNormalSpeed()
        {
            speed = defaultSpeed;
        }
    }
}