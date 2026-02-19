using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    [CreateAssetMenu(fileName = "_KillingAction", menuName = "KillingAction")]
    public class KillingAction : ScriptableObject
    {
        [SerializeField]
        ActionToBeKilled action;

        public ActionToBeKilled _action
        {
            get
            {
                return action;
            }
        }


        [SerializeField]
        Sprite picture;

        public Sprite _picture
        {
            get
            {
                return this.picture;
            }
        }
    }
}