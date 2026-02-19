using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class ObjectShow : MonoBehaviour
    {
        [SerializeField]
        private Material canPlacedMaterial;

        [SerializeField]
        private Material cannotPlacedMaterial;

        [SerializeField]
        private Renderer rend;

        bool inUsing = false;

        public bool GetInUsing()
        {
            return inUsing;
        }

        public void SetInUsing(bool Inusing)
        {
            inUsing = Inusing;
        }

        void Awake()
        {
            rend = GetComponent<Renderer>();
            GhostMasterTurn.instance.OnPlacementIsOnPolygonCallBack += OnCanBePlaced;
            GhostMasterTurn.instance.OnPlacementIsNotPolygonCallBack += OnCannotBePlaced;
        }

        public void OnCanBePlaced()
        {
            if (rend && cannotPlacedMaterial)
                rend.material = canPlacedMaterial;
        }

        public void OnCannotBePlaced()
        {
            if (rend && cannotPlacedMaterial)
                rend.material = cannotPlacedMaterial;
        }


    }
}