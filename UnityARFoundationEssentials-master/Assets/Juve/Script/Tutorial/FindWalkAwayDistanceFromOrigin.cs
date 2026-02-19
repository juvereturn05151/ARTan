using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public class FindWalkAwayDistanceFromOrigin : MonoBehaviour
    {

        float walkAwayDistance;

        Vector3 origin;

        [SerializeField]
        Text distanceText;

        [SerializeField]
        float enoughDistanceToChangeState = 5.0f;

        // Start is called before the first frame update
        void Start()
        {
            origin = GameManager.instance.GetPlayer().transform.position;
        }

        // Update is called once per frame
        void Update()
        {
            if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.WalkAway)
            {
                UpdateCurrentDistance();
                if (walkAwayDistance >= enoughDistanceToChangeState)
                {
                    GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.ClickAtTreasure);
                }
            }

        }

        void UpdateCurrentDistance()
        {
            if(distanceText)
            distanceText.text = walkAwayDistance.ToString();

            Vector3 currentPlayerPosition = GameManager.instance.GetPlayer().transform.position;
            walkAwayDistance = (currentPlayerPosition - origin).sqrMagnitude;

        }


    }
}