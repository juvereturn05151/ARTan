using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public enum GhostMasterTutorialState
    {
        WalkAway,
        ClickAtTreasure,
        FindTheSpaceToPlaceTreasure,
        PlaceTreasure,
        ClickAtHuman,
        FindTheSpaceToPlaceHuman,
        PlaceHuman,
        ClickAtWeapon,
        ChooseWeapon1,
        ExecuteHuman1,
        ChooseWeapon2,
        ExecuteHuman2,
        Free
    }

    public class GhostMasterTutorial : MonoBehaviour
    {
        public static GhostMasterTutorial instance { get; private set; }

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
        }

        [SerializeField]
        GhostMasterTurn ghostMasterTurn;

        Dictionary<string, Button> usedButtonDict = new Dictionary<string, Button>();

        [SerializeField]
        Button[] usedButton;

        [SerializeField]
        GameObject[] textTutorial;

        int tutorialIndex = 0;

        public delegate void OnGhostMasterTutorialChange();
        public OnGhostMasterTutorialChange OnChangeGhostMasterTutorialStateCallback;

        private GhostMasterTutorialState currentGhostMasterTutorialstate = GhostMasterTutorialState.WalkAway;

        public GhostMasterTutorialState CurrentGhostMasterTutorialstate
        {
            get
            {
                return this.currentGhostMasterTutorialstate;
            }
            set
            {
                currentGhostMasterTutorialstate = value;
            }
        }


        void Start()
        {

            foreach (Button _usedButton in usedButton)
            {
                usedButtonDict.Add(_usedButton.name, _usedButton);
            }


            OnChangeGhostMasterTutorialStateCallback += OnChangeGhostMasterTutorialStateChange;

            OnChangeGhostMasterTutorialStateChange();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void ChangeGhostMasterTutorialState(GhostMasterTutorialState _gameState)
        {
            currentGhostMasterTutorialstate = _gameState;
            Debug.Log(currentGhostMasterTutorialstate);
            if (OnChangeGhostMasterTutorialStateCallback != null)
                OnChangeGhostMasterTutorialStateCallback.Invoke();
        }

        void OnChangeGhostMasterTutorialStateChange()
        {
            switch (currentGhostMasterTutorialstate)
            {
                case GhostMasterTutorialState.WalkAway:
                    textTutorial[tutorialIndex].SetActive(true);
                    DisableAllButtons();
                    break;
                case GhostMasterTutorialState.ClickAtTreasure:
                    DoEnableButton("TreasureButton");
                    OpenSpecificTutorial(1);
                    break;
                case GhostMasterTutorialState.FindTheSpaceToPlaceTreasure:
                    OpenSpecificTutorial(2);
                    break;
                case GhostMasterTutorialState.PlaceTreasure:
                    OpenSpecificTutorial(3);
                    break;
                case GhostMasterTutorialState.ClickAtHuman:
                    DoDisableButton("TreasureButton");
                    DoEnableButton("HumanButton");
                    OpenSpecificTutorial(4);
                    break;
                case GhostMasterTutorialState.FindTheSpaceToPlaceHuman:
                    OpenSpecificTutorial(5);
                    break;
                case GhostMasterTutorialState.PlaceHuman:
                    OpenSpecificTutorial(6);
                    break;
                case GhostMasterTutorialState.ClickAtWeapon:
                    DoDisableButton("TreasureButton");
                    DoDisableButton("HumanButton");
                    DoEnableButton("WeaponButton");
                    OpenSpecificTutorial(7);
                    break;
                case GhostMasterTutorialState.ChooseWeapon1:
                    DoDisableButton("BackButton");
                    OpenSpecificTutorial(8);
                    break;
                case GhostMasterTutorialState.ExecuteHuman1:
                    OpenSpecificTutorial(9);
                    break;
                case GhostMasterTutorialState.ChooseWeapon2:
                    DeselectEverything();
                    OpenSpecificTutorial(10);
                    break;
                case GhostMasterTutorialState.ExecuteHuman2:
                    OpenSpecificTutorial(11);
                    break;
                default:
                    EnableAllButtons();
                    DoDisableButton("TreasureButton");
                    OpenSpecificTutorial(12);
                    break;
            }
        }

        void OpenSpecificTutorial(int index)
        {
            for (int i = 0; i < textTutorial.Length; i++) {
                if (i == index)
                {
                    textTutorial[i].SetActive(true);
                }
                else
                {
                    textTutorial[i].SetActive(false);
                }
            }
        }

        void Next()
        {
            Debug.Log("Next");
            textTutorial[tutorialIndex++].SetActive(false);
            textTutorial[tutorialIndex].SetActive(true);

        }


        void DisableAllButtons()
        {
            foreach (Button bt in usedButton)
            {
                if (bt.GetComponent<GameplayButton>())
                {
                    bt.GetComponent<GameplayButton>().DisableButton();
                }
                if (bt.GetComponent<ChangingPageButton>())
                {
                    bt.GetComponent<ChangingPageButton>().DisableButton();
                }
            }
        }

        void EnableAllButtons()
        {
            foreach (Button bt in usedButton)
            {
                if (bt.GetComponent<GameplayButton>())
                {
                    bt.GetComponent<GameplayButton>().EnableButton();
                }
                if (bt.GetComponent<ChangingPageButton>())
                {
                    bt.GetComponent<ChangingPageButton>().EnableButton();
                }
            }
        }

        void DoEnableButton(string buttonName)
        {
            if (usedButtonDict.TryGetValue(buttonName, out Button temp))
            {
                if (temp.GetComponent<GameplayButton>())
                {
                    temp.GetComponent<GameplayButton>().EnableButton();
                }
                if (temp.GetComponent<ChangingPageButton>())
                {
                    temp.GetComponent<ChangingPageButton>().EnableButton();
                }
            }
        }

        void DoDisableButton(string buttonName)
        {
            if (usedButtonDict.TryGetValue(buttonName, out Button temp))
            {
                if (temp.GetComponent<GameplayButton>())
                {
                    temp.GetComponent<GameplayButton>().DisableButton();
                }
                if (temp.GetComponent<ChangingPageButton>())
                {
                    temp.GetComponent<ChangingPageButton>().DisableButton();
                }
            }
        }

        void DeselectEverything()
        {
            foreach (GameplayButton go in FindObjectsOfType<GameplayButton>())
            {

                go.ObjectShowingPrefab.SetInUsing(false);
                go.ObjectShowingPrefab.gameObject.SetActive(false);

                if (go._highLight)
                    go._highLight.SetActive(false);

                ghostMasterTurn.SetCurrentGameplayButtonToNull();
            }
        }
    }


}