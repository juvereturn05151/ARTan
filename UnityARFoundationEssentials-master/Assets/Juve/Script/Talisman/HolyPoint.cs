using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class HolyPoint : MonoBehaviour
    {
        [SerializeField]
        TalismanPaintable talisman;
        // Start is called before the first frame update
        void Start()
        {
            if (!talisman)
                talisman = this.GetComponentInParent<TalismanPaintable>();
        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.tag == "Brush")
            {
                if (talisman.GetListHolyPoints().Contains(this))
                {
                    talisman.GetListHolyPoints().Remove(this);
                }
                Destroy(gameObject);
            }
        }

    }
}