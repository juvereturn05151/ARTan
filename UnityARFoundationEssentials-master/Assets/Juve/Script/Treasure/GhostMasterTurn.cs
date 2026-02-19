using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.UI;

namespace GhostGame
{
    [RequireComponent(typeof(ARRaycastManager))]
    [RequireComponent(typeof(ARReferencePointManager))]
    public class GhostMasterTurn : MonoBehaviour
    {

        public static GhostMasterTurn instance { get; private set; }

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            arRaycastManager = GetComponent<ARRaycastManager>();
            arReferencePointManager = GetComponent<ARReferencePointManager>();
            dismissButton.onClick.AddListener(Dismiss);
            placeButton.onClick.AddListener(SpawnObjectPlacement);
            useButton.onClick.AddListener(ExecuteWeapon);
            endTurnButton.onClick.AddListener(EndTurn); 
        }

        #region

        private Pose placementPose;

        private bool placementPoseIsValid = false;

        private bool placementIsOnPolygon = false;

        public delegate void OnPlacementIsOnPolygon();
        public OnPlacementIsOnPolygon OnPlacementIsOnPolygonCallBack;
        public OnPlacementIsOnPolygon OnPlacementIsNotPolygonCallBack;

        #endregion

        private GameplayButton currentGameplayButton;

        public void SetCurrentGameplayButtonToNull()
        {
            currentGameplayButton = null;
            ghostMasterKillingTool.SetUsingKillingTool(false);
        }

        #region UserInterface

        [SerializeField]
        private List<GameplayButton> objectButton = new List<GameplayButton>();

        [SerializeField]
        GameObject crossMark;

        [SerializeField]
        private GameObject introPanel;

        [SerializeField]
        private Button dismissButton;

        [SerializeField]
        private Button placeButton;

        [SerializeField]
        private Button useButton;

        [SerializeField]
        private Text DebugDistance;

        [SerializeField]
        private Button endTurnButton;

        #endregion

        private ARRaycastManager arRaycastManager;

        private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

        private ARReferencePointManager arReferencePointManager;

        private List<ARReferencePoint> referencePoints = new List<ARReferencePoint>();

        Vector3 screenCenter;

        [SerializeField]
        GhostMasterKillerTool ghostMasterKillingTool;

        [SerializeField]
        Text debugText;

        void Start()
        {
            objectButton.AddRange(ghostMasterKillingTool.GetObjectButton());

            foreach (GameplayButton _objectButton in objectButton)
            {
                _objectButton._button.onClick.AddListener(delegate { AssignCurrentObjectButtonWhenClickButton(_objectButton); });
            }

            placeButton.gameObject.SetActive(false);
        }

        private void Dismiss() => introPanel.SetActive(false);

        // Update is called once per frame
        void Update()
        {
            //while th intro panel is active, return
            /*if (introPanel.activeSelf)
            {
                DebugDistance.text = "There is an intro panel";
                return;
            }*/


            if (GameManager.instance.CurrentGameState != GameState.HideTreasure)
            {
                DebugDistance.text = "Wrong Phase";
                return;
            }

            DebugDistance.text = GameManager.instance.GetPlayer().GetSpeed().ToString();
            UpdateCenterCamera();
            if (!ghostMasterKillingTool.GetUsingKillingTool())
            {
                UpdatePlacementPose();
                UpdatePlacementIndicator();
                if (currentGameplayButton)
                    placeButton.gameObject.SetActive(currentGameplayButton.ObjectPlacementPrefab && currentGameplayButton.ObjectShowingPrefab.gameObject.activeSelf && placementIsOnPolygon);
            }
            else
            {
                crossMark.gameObject.SetActive(false);
            }

                useButton.gameObject.SetActive(ghostMasterKillingTool.GetUsingKillingTool());



        }

        void UpdateCenterCamera()
        {
            if (GameManager.instance.getCamera())
            {
                screenCenter = GameManager.instance.getCamera().ViewportToScreenPoint(new Vector3(0.5f, 0.5f));
            }
            else
            {

                screenCenter = new Vector3(0.5f, 0.5f);
            }

        }

        private void UpdatePlacementIndicator()
        {
            if (placementPoseIsValid)
            {
                crossMark.gameObject.SetActive(true);
                crossMark.transform.SetPositionAndRotation(placementPose.position, placementPose.rotation);
                float targetDistance = (placementPose.position - GameManager.instance.getCamera().transform.position).sqrMagnitude;

                if (targetDistance >= 0.1f && targetDistance <= 12.5f)
                {
                    OnPlacementIsOnPolygonCallBack.Invoke();
                    placementIsOnPolygon = true;
                    if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.FindTheSpaceToPlaceTreasure)
                    {
                        if (currentGameplayButton.name == "TreasureButton")
                        {
                            GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.PlaceTreasure);
                        }
                    }
                    if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.FindTheSpaceToPlaceHuman)
                    {
                        if (currentGameplayButton.name == "HumanButton")
                        {
                            GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.PlaceHuman);
                        }
                    }
                }
                else
                {
                    OnPlacementIsNotPolygonCallBack.Invoke();
                    placementIsOnPolygon = false;
                    if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.PlaceTreasure)
                    {
                        if (currentGameplayButton.name == "TreasureButton")
                        {
                            GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.FindTheSpaceToPlaceTreasure);
                        }
                    }
                    if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.PlaceHuman)
                    {
                        if (currentGameplayButton.name == "HumanButton")
                        {
                            GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.FindTheSpaceToPlaceHuman);
                        }
                    }
                }
            }
            else
            {
                crossMark.gameObject.SetActive(false);
            }
        }

        private void UpdatePlacementPose()
        {
            arRaycastManager.Raycast(screenCenter, hits, UnityEngine.XR.ARSubsystems.TrackableType.Planes);

            placementPoseIsValid = hits.Count > 0;
            if (placementPoseIsValid)
            {
                placementPose = hits[0].pose;

                var cameraForward = GameManager.instance.getCamera().transform.forward;
                var cameraBearing = new Vector3(cameraForward.x, 0 , cameraForward.z).normalized;
                placementPose.rotation = Quaternion.LookRotation(cameraBearing);

            }
        }

        private void SpawnObjectPlacement()
        {
            if (placementIsOnPolygon && currentGameplayButton.AmountIfObjectsThatCanBeSpawned > 0)
            {

                ARReferencePoint referencePoint = arReferencePointManager.AddReferencePoint(placementPose);

                Instantiate(currentGameplayButton.ObjectPlacementPrefab, placementPose.position, placementPose.rotation, referencePoint.transform);

                if (referencePoint)
                {
                    referencePoints.Add(referencePoint);
                }

                currentGameplayButton.decreaseTheAmountThatCanBeSpawned();

                if (currentGameplayButton.AmountIfObjectsThatCanBeSpawned > 0)
                {
                    currentGameplayButton._button.Select();
                }

                if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.PlaceTreasure)
                {
                    if (currentGameplayButton.name == "TreasureButton")
                    {
                        GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.ClickAtHuman);
                    }
                }
                if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.PlaceHuman)
                {
                    if (currentGameplayButton.name == "HumanButton")
                    {
                        GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.ClickAtWeapon);
                    }
                }
            }

        }

        private void ExecuteWeapon()
        {
            if (currentGameplayButton.ObjectPlacementPrefab.GetComponent<UsableObject>())
            {
                if (currentGameplayButton.AmountIfObjectsThatCanBeSpawned > 0)
                {
                    currentGameplayButton.ObjectPlacementPrefab.GetComponent<UsableObject>().Use();

                    currentGameplayButton.decreaseTheAmountThatCanBeSpawned();

                    if (currentGameplayButton.AmountIfObjectsThatCanBeSpawned > 0)
                    {
                        currentGameplayButton._button.Select();
                    }
                }
            }
        }


        void AssignCurrentObjectButtonWhenClickButton(GameplayButton temp)
        {
            currentGameplayButton = temp;
            ghostMasterKillingTool.SetUsingKillingTool(currentGameplayButton.ObjectPlacementPrefab.GetComponent<UsableObject>() != null);
            if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.ClickAtTreasure)
            {
                if (currentGameplayButton.name == "TreasureButton")
                {
                    GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.FindTheSpaceToPlaceTreasure);
                }
            }
            if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.ClickAtHuman)
            {
                if (currentGameplayButton.name == "HumanButton")
                {
                    GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.FindTheSpaceToPlaceHuman);
                }
            }
            if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.ChooseWeapon1)
            {
                if (currentGameplayButton.name == "GunButton" || currentGameplayButton.name == "SwordButton" || currentGameplayButton.name == "FlamethrowerButton")
                {
                    GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.ExecuteHuman1);
                }
            }
            if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.ChooseWeapon2)
            {
                if (currentGameplayButton.name == "GunButton" || currentGameplayButton.name == "SwordButton" || currentGameplayButton.name == "FlamethrowerButton")
                {
                    GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.ExecuteHuman2);
                }
            }
        }


        void EndTurn()
        {
            crossMark.gameObject.SetActive(false);
            GameManager.instance.ChangeGameState(GameState.HunterTutorial);
        }
    }
}

