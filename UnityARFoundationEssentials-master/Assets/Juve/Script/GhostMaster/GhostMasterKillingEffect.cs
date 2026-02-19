using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class GhostMasterKillingEffect : MonoBehaviour
    {

        public void DestroyItself()
        {
            Destroy(this.gameObject);
        }

        public void DeactivateItself()
        {
            this.gameObject.SetActive(false);
        }
    }
}