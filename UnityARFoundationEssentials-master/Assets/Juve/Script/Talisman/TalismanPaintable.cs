using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class TalismanPaintable : MonoBehaviour
    {
        [SerializeField]
        GameObject Brush;

        [SerializeField]
        List<HolyPoint> holyPoints;

        public List<HolyPoint> GetListHolyPoints()
        {
            return holyPoints;
        }

        [SerializeField]
        private Ghost ghost;

        [SerializeField]
        GameObject Flame;

        [SerializeField]
        GameObject HolyLight;

        [SerializeField]
        LayerMask layerMask = (1 << 11);

        private void Start()
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                if (transform.GetChild(i).GetComponent<HolyPoint>())
                {
                    holyPoints.Add(transform.GetChild(i).GetComponent<HolyPoint>());
                }
            }
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetMouseButton(0))
            {
                Ray ray = GameManager.instance.getCamera().ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
                {
                    if (hit.transform.tag == "HolyPoint" || hit.transform.gameObject.GetComponent<TalismanPaintable>() != null)
                    {
                        Instantiate(Brush, new Vector3(hit.point.x, hit.point.y, hit.point.z), transform.rotation, transform);
                    }
                }

            }
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Moved)
                {
                    Ray ray = GameManager.instance.getCamera().ScreenPointToRay(touch.position);
                    RaycastHit hit;
                    if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
                    {
                        if (hit.transform.tag == "HolyPoint" || hit.transform.gameObject.GetComponent<TalismanPaintable>() != null)
                        {
                            Instantiate(Brush, new Vector3(hit.point.x, hit.point.y, hit.point.z), transform.rotation, transform);
                        }
                    }
                }
            }

            if (holyPoints.Count <= 0)
            {
                BeginKillingItself();
            }
        }

        void BeginKillingItself()
        {
            if (!ghost.GetDeath())
            {
                ghost.ChangeToDeathMode(true);
                Flame.SetActive(true);
                HolyLight.SetActive(true);
                if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.DrawOnTalisman)
                {
                    GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.ClickWater);
                }
            }
        }
    }
}