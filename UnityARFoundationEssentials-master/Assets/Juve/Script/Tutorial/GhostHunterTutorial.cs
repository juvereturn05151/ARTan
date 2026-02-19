using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public enum GhostHunterTutorialState
    {
        ClickCandle,
        ClickUseCandle,
        ClickDagger,
        SwipeUpDagger,
        SwipeLeftDagger,
        SwipeRightDagger,
        ClickOnShining,
        DrawOnTalisman,
        ClickWater,
        ClickUseWater,
        ClickKuman,
        ClickUseKuman,
        Free
    }

    public class GhostHunterTutorial : MonoBehaviour
    {
        public static GhostHunterTutorial instance { get; private set; }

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
        DummyGhost dummyGhost;

        [SerializeField]
        HunterTurn ghostMasterTurn;

        Dictionary<string, Button> usedButtonDict = new Dictionary<string, Button>();

        [SerializeField]
        Button[] usedButton;

        [SerializeField]
        GameObject[] textTutorial;

        int tutorialIndex = 0;

        public delegate void OnGhostHunterTutorialChange();
        public OnGhostHunterTutorialChange OnChangeGhostHunterTutorialStateCallback;

        private GhostHunterTutorialState currentGhostHunterTutorialstate = GhostHunterTutorialState.ClickCandle;

        public GhostHunterTutorialState CurrentGhostMasterTutorialstate
        {
            get
            {
                return this.currentGhostHunterTutorialstate;
            }
            set
            {
                currentGhostHunterTutorialstate = value;
            }
        }


        void Start()
        {

            foreach (Button _usedButton in usedButton)
            {
                usedButtonDict.Add(_usedButton.name, _usedButton);
            }


            OnChangeGhostHunterTutorialStateCallback += OnChangeGhostHunterTutorialStateChange;

            OnChangeGhostHunterTutorialStateChange();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void ChangeGhostHunterTutorialState(GhostHunterTutorialState _gameState)
        {
            currentGhostHunterTutorialstate = _gameState;
            if (OnChangeGhostHunterTutorialStateCallback != null)
                OnChangeGhostHunterTutorialStateCallback.Invoke();
        }

        void OnChangeGhostHunterTutorialStateChange()
        {
            switch (currentGhostHunterTutorialstate)
            {
                case GhostHunterTutorialState.ClickCandle:
                    textTutorial[tutorialIndex].SetActive(true);
                    dummyGhost.gameObject.SetActive(true);
                    DisableAllButtons();
                    DoEnableButton("CandleButton");
                    break;
                case GhostHunterTutorialState.ClickUseCandle:
                    OpenSpecificTutorial(1);
                    break;
                case GhostHunterTutorialState.ClickDagger:
                    DoDisableButton("CandleButton");
                    DoEnableButton("DaggerButton");
                    OpenSpecificTutorial(2);
                    break;
                case GhostHunterTutorialState.SwipeUpDagger:
                    OpenSpecificTutorial(3);
                    break;
                case GhostHunterTutorialState.SwipeLeftDagger:
                    OpenSpecificTutorial(4);
                    break;
                case GhostHunterTutorialState.SwipeRightDagger:
                    OpenSpecificTutorial(5);
                    break;
                case GhostHunterTutorialState.ClickOnShining:
                    dummyGhost.ChangeToStunMode(true);
                    DoEnableButton("CandleButton");
                    OpenSpecificTutorial(6);
                    break;
                case GhostHunterTutorialState.DrawOnTalisman:
                    OpenSpecificTutorial(7);
                    break;
                case GhostHunterTutorialState.ClickWater:
                    DoEnableButton("WaterButton");
                    OpenSpecificTutorial(8);
                    break;
                case GhostHunterTutorialState.ClickUseWater:
                    OpenSpecificTutorial(9);
                    break;
                case GhostHunterTutorialState.ClickKuman:
                    DoEnableButton("KumanButton");
                    OpenSpecificTutorial(10);
                    break;
                case GhostHunterTutorialState.ClickUseKuman:
                    OpenSpecificTutorial(11);
                    break;
                default:
                    EnableAllButtons();
                    OpenSpecificTutorial(12);
                    break;
            }
        }

        void OpenSpecificTutorial(int index)
        {
            for (int i = 0; i < textTutorial.Length; i++)
            {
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

      /*  void DeselectEverything()
        {
            foreach (GameplayButton go in FindObjectsOfType<GameplayButton>())
            {

                go.ObjectShowingPrefab.SetInUsing(false);
                go.ObjectShowingPrefab.gameObject.SetActive(false);

                if (go._highLight)
                    go._highLight.SetActive(false);

                ghostMasterTurn.SetCurrentGameplayButtonToNull();
            }
        }*/

    }
}