using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class HandSpawnerGhostAbility : MonoBehaviour
    {
        [SerializeField]
        GhostProjectile ghostHand;

        [SerializeField]
        Transform []ghostHandSpawnpoints;

        [SerializeField]
        CursedCircle[] cursedCircle;

        [SerializeField]
        Ghost ghostAgent;

        void SpawnGhost()
        {
            foreach (Transform _ghostHandSpawnPoint in ghostHandSpawnpoints)
            {
                Instantiate(ghostHand, _ghostHandSpawnPoint.position, _ghostHandSpawnPoint.rotation);
            }
        }

        void ActiveCursedCurcle()
        {
            foreach (CursedCircle _cursedCircle in cursedCircle)
            {
                _cursedCircle.gameObject.SetActive(true);
            }
        }

        void DeactiveCursedCurcle()
        {
            foreach (CursedCircle _cursedCircle in cursedCircle)
            {
                _cursedCircle.gameObject.SetActive(false);
            }
        }
    }
}