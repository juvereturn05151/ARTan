using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class GhostMasterKillerTool : MonoBehaviour
    {

        bool usingKillingTool = false;

        public bool GetUsingKillingTool()
        {
            return usingKillingTool;
        }

        public void SetUsingKillingTool(bool killtool)
        {
            usingKillingTool = killtool;
        }

        [SerializeField]
        private List<GameplayButton> objectButton = new List<GameplayButton>();

        public List<GameplayButton> GetObjectButton() 
        {
            return objectButton;
        }
    }
}