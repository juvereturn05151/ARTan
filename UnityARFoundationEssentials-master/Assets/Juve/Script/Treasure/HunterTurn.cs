using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.UI;

namespace GhostGame
{
    enum HunterState
    {
        DoNothing,
        Shoot,
        Slash,
        UseItem
    }

    [RequireComponent(typeof(ARRaycastManager))]
    public class HunterTurn : MonoBehaviour
    {
        [SerializeField]
        private GameObject introPanel;

        [SerializeField]
        private Button dismissButton;

        [SerializeField]
        private GameObject shootButton;

        [SerializeField]
        private GameObject slashButton;

        [SerializeField]
        private Button useButton;

        [SerializeField]
        private Camera arCamera;

        private Vector2 touchPosition = default;

        HunterState currentHunterState = HunterState.DoNothing;
        GameplayButton currentUsingItemButton;

        [SerializeField]
        private List<GameplayButton> objectButton = new List<GameplayButton>();

        [SerializeField]
        private GameObject gunner;

        [Tooltip("shooting frequency. the higher the more frequent")]
        [SerializeField]
        float fireRate = 1.0f;
        //Cooldown time for the next fire
        float nextFire = 0.0f;
        //keep track of the curren cooldown time
        float currentFireCount = 0.0f;

        [SerializeField]
        private Button startHuntButton;

        [SerializeField]
        GameObject EndTurnUI;

        void Awake()
        {
            dismissButton.onClick.AddListener(Dismiss);
            useButton.onClick.AddListener(Use);
            startHuntButton.onClick.AddListener(StartHunt);
        }

        void Start()
        {
            foreach (GameplayButton _objectButton in objectButton)
            {
                _objectButton._button.onClick.AddListener(delegate { AssignCurrentObjectButtonWhenClickButton(_objectButton); });
            }

        }

        private void StartHunt() {
            EndTurnUI.SetActive(false);
            GameManager.instance.ChangeGameState(GameState.HuntTreasure);
        } 

        private void Dismiss() => introPanel.SetActive(false);

        void Update()
        {

            //while th intro panel is active, return
            /*if (introPanel.activeSelf)
                return;*/

            if (GameManager.instance.CurrentGameState != GameState.HunterTutorial && GameManager.instance.CurrentGameState != GameState.HuntTreasure)
                return;

            CheckGrabbingTreasure();
            shootButton.gameObject.SetActive(currentHunterState == HunterState.Shoot);
            slashButton.gameObject.SetActive(currentHunterState == HunterState.Slash);
            useButton.gameObject.SetActive(currentHunterState == HunterState.UseItem);

            Attack();
        }

        void CheckGrabbingTreasure()
        {
            if (GameManager.instance.CurrentGameState != GameState.HuntTreasure)
                return;

            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                touchPosition = touch.position;

                if (touch.phase == TouchPhase.Began)
                {
                    Ray ray = arCamera.ScreenPointToRay(touch.position);
                    RaycastHit hitObject;
                    if (Physics.Raycast(ray, out hitObject))
                    {
                        Treasure treasure = hitObject.transform.GetComponent<Treasure>();
                        if (treasure != null)
                        {
                            GameManager.instance.GetPlayer().SetWin(true);

                            GameManager.instance.ChangeGameState(GameState.EndGame);
                            

                        }
                    }
                }
            }

            if (Input.GetMouseButton(0))
            {
                Ray ray = GameManager.instance.getCamera().ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, Mathf.Infinity))
                {
                    Treasure treasure = hit.transform.GetComponent<Treasure>();
                    if (treasure != null)
                    {
                        GameManager.instance.GetPlayer().SetWin(true);

                        GameManager.instance.ChangeGameState(GameState.EndGame);


                    }
                }

            }
        }

        void Shoot()
        {
            if (SwipeManager.instance.SwipeUp)
            {
                UseWeapon();
            }
        }

        void Slash()
        {
            if (SwipeManager.instance.SwipeLeft || SwipeManager.instance.SwipeRight || SwipeManager.instance.SwipeUp )
            {
                UseWeapon();
            }
            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.SwipeUpDagger)
            {
                if ( SwipeManager.instance.SwipeUp)
                {
                    GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.SwipeLeftDagger);
                }
            }
            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.SwipeLeftDagger)
            {
                if (SwipeManager.instance.SwipeLeft)
                {
                    GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.SwipeRightDagger);
                }
            }
            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.SwipeRightDagger)
            {
                if (SwipeManager.instance.SwipeRight)
                {
                    GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.ClickOnShining);
                }
            }
        }

        void Attack()
        {
            currentFireCount += Time.deltaTime;

            if (currentFireCount > nextFire)
            {
                if (currentHunterState == HunterState.Shoot)
                {
                    Shoot();
                }
                if (currentHunterState == HunterState.Slash)
                {
                    Slash();
                }

            }
        }

        void UseWeapon()
        {
            Use();
            nextFire = fireRate;
            currentFireCount = 0.0f;
        }

        void Use()
        {
            if (currentUsingItemButton.ObjectPlacementPrefab.GetComponent<UsableObject>())
            {
                if (currentUsingItemButton.GetInfinity())
                {
                    if (currentUsingItemButton.GetCoolDownAmount() >= 1.0f)
                    {
                        currentUsingItemButton.ObjectPlacementPrefab.GetComponent<UsableObject>().Use();

                        currentUsingItemButton.ResetCoolDownAmount();
                    }
                }
                else
                {
                    if (currentUsingItemButton.AmountIfObjectsThatCanBeSpawned > 0)
                    {
                        currentUsingItemButton.ObjectPlacementPrefab.GetComponent<UsableObject>().Use();

                        currentUsingItemButton.decreaseTheAmountThatCanBeSpawned();

                        if (currentUsingItemButton.AmountIfObjectsThatCanBeSpawned > 0)
                        {
                            currentUsingItemButton._button.Select();
                        }
                    }
                }
                if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickUseCandle)
                {
                    if (currentUsingItemButton.name == "CandleButton")
                    {
                        GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.ClickDagger);
                    }
                }
                if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickUseWater)
                {
                    if (currentUsingItemButton.name == "WaterButton")
                    {
                        GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.ClickKuman);
                    }
                }
                

            }
        }

        void AssignCurrentObjectButtonWhenClickButton(GameplayButton temp)
        {
            currentUsingItemButton = temp;
            if (currentUsingItemButton.ObjectPlacementPrefab.GetComponent<ProjectileSpawner>() != null)
            {
                currentHunterState = HunterState.Shoot;
            }
            else if (currentUsingItemButton.ObjectPlacementPrefab.GetComponent<DaggerWeapon>() != null)
            {
                currentHunterState = HunterState.Slash;
            }
            else
            {
                currentHunterState = HunterState.UseItem;
            }

            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickCandle)
            {
                if (currentUsingItemButton.name == "CandleButton")
                {
                    GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.ClickUseCandle);
                }
            }
            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickDagger)
            {
                if (currentUsingItemButton.name == "DaggerButton")
                {
                    GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.SwipeUpDagger);
                }
            }
            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickWater)
            {
                if (currentUsingItemButton.name == "WaterButton")
                {
                    GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.ClickUseWater);
                }
            }
            if (GhostHunterTutorial.instance.CurrentGhostMasterTutorialstate == GhostHunterTutorialState.ClickKuman)
            {
                if (currentUsingItemButton.name == "KumanButton")
                {
                    GhostHunterTutorial.instance.ChangeGhostHunterTutorialState(GhostHunterTutorialState.ClickUseKuman);
                }
            }
        }
    }
}

