using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.Rendering.PostProcessing;

namespace GhostGame
{
    public enum GameState
    {
        HideTreasure,
        HunterTutorial,
        HuntTreasure,
        EndGame
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager instance { get; private set; }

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
        ARPlaneManager arPlaneManager;

        [SerializeField]
        ARReferencePointManager aRReferencePointManager;

        private GameState currentGameState = GameState.HideTreasure;

        public GameState CurrentGameState
        {
            get
            {
                return this.currentGameState;
            }
            set
            {
                currentGameState = value;
            }
        }

        Dictionary<string, GameObject> tutorialDict = new Dictionary<string, GameObject>();

        [SerializeField]
        GameObject[] tutorial;

        [SerializeField]
        GameObject GhostMasterUI;

        [SerializeField]
        GameObject HunterUI;

        [SerializeField]
        GameObject EndGameUI;

        [SerializeField]
        Player player;

        [SerializeField]
        Camera ARCamera;

        public Camera getCamera()
        { return ARCamera; }

        public Player GetPlayer()
        {
            return player;
        }

        [SerializeField]
        GameObject InventoryShow;

        [SerializeField]
        GameObject GhostMasterInventory;

        public delegate void OnChangeGameState();
        public OnChangeGameState OnChangeGameStateCallback;
        public OnChangeGameState OnGameOver;

        [SerializeField]
        GameObject WinningUI;

        [SerializeField]
        GameObject LosingUI;

        [SerializeField]
        GameplayButton[] RequireItemToEndGhostMasterTurns;

        [SerializeField]
        GameObject EndTurnUI;

        public delegate void OnUseItemGhostMaster();
        public OnUseItemGhostMaster OnUseItemGhostMasterCallBack;

        [SerializeField]
        private PostProcessVolume m_PostProcessVolume = null;

        [SerializeField]
        GameObject ghostMasterTutorialText;

        public void CheckIfValidTOEndGhostMasterTurn()
        {
            foreach (GameplayButton gb in RequireItemToEndGhostMasterTurns)
            {
                if (gb.AmountIfObjectsThatCanBeSpawned > 0)
                {
                    return;
                }

            }

            Human []humans = FindObjectsOfType<Human>();
            if (humans.Length > 0)
            {
                return;
            }

            ghostMasterTutorialText.SetActive(false);
            EndTurnUI.SetActive(true);
        }

        private void Update()
        {
            CheckIfValidTOEndGhostMasterTurn();
        }

        public void ChangeGameState(GameState _gameState)
        {
            currentGameState = _gameState;
            if (OnChangeGameStateCallback != null)
                OnChangeGameStateCallback.Invoke();
        }

        void Start()
        {
#if UNITY_EDITOR
            EndTurnUI.SetActive(true);
#endif

            foreach (GameObject _tutorial in tutorial)
            {
                tutorialDict.Add(_tutorial.name, _tutorial);
            }


            OnChangeGameStateCallback += OnGameStateChange;

            OnUseItemGhostMasterCallBack += CheckIfValidTOEndGhostMasterTurn;

            OnGameStateChange();
        }

        void OnGameStateChange()
        {
            if (currentGameState == GameState.HideTreasure)
            {
                if (tutorialDict.TryGetValue("Intro", out GameObject temp))
                {
                    temp.SetActive(true);
                }
                SoundManager.Instance.Play("GhostMasterBGM");
                GhostMasterUI.SetActive(true);

            }
            else if (currentGameState == GameState.HunterTutorial)
            {
                if (tutorialDict.TryGetValue("Ghost Hunter", out GameObject temp))
                {
                    temp.SetActive(true);
                }
                SoundManager.Instance.Stop("GhostMasterBGM");
                SoundManager.Instance.Play("HunterBGM");
                arPlaneManager.enabled = false;
                foreach (ARPlane plane in arPlaneManager.trackables)
                {
                    plane.gameObject.SetActive(false);
                }
                foreach (ARReferencePoint point in aRReferencePointManager.trackables)
                {
                    point.gameObject.SetActive(false);
                }
                m_PostProcessVolume.gameObject.SetActive(true);
                GhostMasterUI.SetActive(false);
                HunterUI.SetActive(true);
                GhostMasterInventory.SetActive(false);
                InventoryShow.SetActive(true);
            }
            else if (currentGameState == GameState.HuntTreasure)
            {
                foreach (ARReferencePoint point in aRReferencePointManager.trackables)
                {
                    point.gameObject.SetActive(true);
                }
                player.StartTimeCount(true);
            }
            else if (currentGameState == GameState.EndGame)
            {
                WinningUI.SetActive(player.GetWin());
                LosingUI.SetActive(!player.GetWin());
                OnGameOver.Invoke();
                GhostMasterUI.SetActive(false);
                HunterUI.SetActive(false);
                EndGameUI.SetActive(true);
            }
        }

        public void Retry()
        {
            HunterUI.SetActive(true);
            EndGameUI.SetActive(false);
            GameManager.instance.ChangeGameState(GameState.HuntTreasure);
            GameManager.instance.GetPlayer().ReplenishHealth();
        }

    }
}


