using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public class GhostMasterDagger : GhostMasterKillingTool
    {
        [SerializeField]
        Image UIkillingEffect;

        public override void SpawnKillingEffect()
        {
            if (UIkillingEffect)
                UIkillingEffect.gameObject.SetActive(true);
        }
    }
}