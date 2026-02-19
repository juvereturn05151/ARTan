using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace GhostGame
{
    public class StunEffect : MonoBehaviour
    {
        private Camera arCamera;

        [SerializeField]
        private GameObject talismanPivot;

        [SerializeField]
        private GameObject shining;

        private Vector2 touchPosition = default;

        private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

        [SerializeField]
        LayerMask layerMask;

        void Start()
        {
            arCamera = GameManager.instance.getCamera();
        }

        // Update is called once per frame
        void Update()
        {
            if (GameManager.instance.CurrentGameState != GameState.HunterTutorial && GameManager.instance.CurrentGameState != GameState.HuntTreasure)
                return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    Ray ray = arCamera.ScreenPointToRay(touch.position);
                    RaycastHit hitObject;
                    if (Physics.Raycast(ray, out hitObject, Mathf.Infinity, layerMask))
                    {
                        if (hitObject.transform.gameObject.tag == "Shining")
                        {
                            SetActiveTalisman(hitObject.point);
                            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickOnShining)
                            {
                                GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.DrawOnTalisman);
                            }
                        }
                    }
                }
            }

            if (Input.GetMouseButton(0))
            {
                Ray ray = GameManager.instance.getCamera().ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
                {
                    if (hit.transform.gameObject.tag == "Shining")
                    {
                        SetActiveTalisman(hit.point);
                        if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickOnShining)
                        {
                            GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.DrawOnTalisman);
                        }
                    }
                }

            }
        }

        void SetActiveTalisman(Vector3 position)
        {
            talismanPivot.transform.position = position;
            talismanPivot.transform.LookAt(arCamera.transform);
            talismanPivot.gameObject.SetActive(true);
            shining.SetActive(false);
        }

        private void OnEnable()
        {
            shining.SetActive(true);
        }
    }
}

