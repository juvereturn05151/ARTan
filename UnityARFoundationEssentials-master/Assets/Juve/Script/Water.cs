using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class Water : UsableObject
    {

        public override void Use()
        {
            base.Use();
            GameManager.instance.GetPlayer().ReplenishHealth();
        }
        public void FinishCleaning()
        {
            gameObject.SetActive(false);
        }
    }
}