using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class UsableObject : MonoBehaviour
    {
        public virtual void Use()
        {
            this.gameObject.SetActive(true);
        }
    }
}