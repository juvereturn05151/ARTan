using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class GhostMasterFire : GhostMasterKillingTool
    {
        public override void OnHitHuman()
        {
            AssignKillerInput();
            StopAnimation();
        }
    }
}