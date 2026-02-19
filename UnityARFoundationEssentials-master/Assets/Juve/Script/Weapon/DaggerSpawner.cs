using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class DaggerSpawner : UsableObject
    {
        [SerializeField]
        Dagger dagger;

        [SerializeField]
        Transform daggerPlace;

        public override void Use()
        {
            Instantiate(dagger, this.transform.position, this.transform.rotation, daggerPlace);
        }
    }
}