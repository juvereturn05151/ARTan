using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace GhostGame
{
    public class GameplayButton : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        [SerializeField]
        private ObjectPlacement objectPlacementPrefab;

        public ObjectPlacement ObjectPlacementPrefab
        {
            get
            {
                return this.objectPlacementPrefab;
            }
            set
            {
                ObjectPlacementPrefab = value;
            }
        }

        [SerializeField]
        int amountIfObjectsThatCanBeSpawned;

        public int AmountIfObjectsThatCanBeSpawned

        {
            get
            {
                return this.amountIfObjectsThatCanBeSpawned;
            }
            set
            {
                AmountIfObjectsThatCanBeSpawned = value;
            }
        }


        [SerializeField]
        Text amountIfObjectsThatCanBeSpawnedText;

        [SerializeField]
        Button button;

        [SerializeField]
        bool infinity = false;

        public bool GetInfinity()
        {
            return infinity;
        }

        public Button _button
        {
            get
            {
                return this.button;
            }
            set
            {
                _button = value;
            }
        }

        [SerializeField]
        GameObject highLight;

        public GameObject _highLight
        {
            get
            {
                return this.highLight;
            }
            set
            {
                _highLight = value;
            }
        }

        [SerializeField]
        ObjectShow ObjectShowing;


        public ObjectShow ObjectShowingPrefab
        {
            get
            {
                return this.ObjectShowing;
            }
            set
            {
                ObjectShowingPrefab = value;
            }
        }

        [SerializeField]
        float coolDownAmount = 1.0f;

        [SerializeField]
        float coolDownIncreaseRate = 1.0f;

        [SerializeField]
        Image DisableImage;

        public float GetCoolDownAmount()
        {
            return coolDownAmount;
        }


        void Awake()
        {
            button = GetComponent<Button>();

            if (infinity)
            {
                if (amountIfObjectsThatCanBeSpawnedText)
                    amountIfObjectsThatCanBeSpawnedText.text = "Inf.";

                UpdateCoolDownUI();
            }
            else
            {
                if (amountIfObjectsThatCanBeSpawnedText)
                    amountIfObjectsThatCanBeSpawnedText.text = amountIfObjectsThatCanBeSpawned.ToString();
            }

        }

        void Update()
        {
            if (coolDownAmount < 1.0f)
            {
                coolDownAmount += Time.deltaTime * coolDownIncreaseRate;

                UpdateCoolDownUI();
            }
        }

        public void ResetCoolDownAmount()
        {
            coolDownAmount = 0.0f;

            UpdateCoolDownUI();
        }

        public void UpdateCoolDownUI()
        {
            GetComponent<Image>().fillAmount = coolDownAmount;
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (highLight)
                highLight.SetActive(true);

            if (ObjectShowing)
            {
                ObjectShowing.SetInUsing(true);
                ObjectShowing.gameObject.SetActive(true);
            }

            DeselectEverythingExceptItSelf();
        }

        public void OnDeselect(BaseEventData data)
        {


            if (ObjectShowing)
            {

                if (!ObjectShowing.GetInUsing())
                {
                    ObjectShowing.gameObject.SetActive(false);

                    if (highLight)
                        highLight.SetActive(false);

                    /*if (amountIfObjectsThatCanBeSpawned <= 0)
                    {
                        DisableButton();
                    }*/
                }
            }


        }

        public void decreaseTheAmountThatCanBeSpawned()
        {
            amountIfObjectsThatCanBeSpawned--;
            if (amountIfObjectsThatCanBeSpawned <= 0)
            {
                amountIfObjectsThatCanBeSpawned = 0;

                DisableButton();
            }
            amountIfObjectsThatCanBeSpawnedText.text = amountIfObjectsThatCanBeSpawned.ToString();

            if (GameManager.instance.OnUseItemGhostMasterCallBack != null)
                GameManager.instance.OnUseItemGhostMasterCallBack.Invoke();
        }

        void DeselectEverythingExceptItSelf()
        {
            foreach (GameplayButton go in FindObjectsOfType<GameplayButton>())
            {
                if (go.Equals(this))
                    continue;

                go.ObjectShowing.SetInUsing(false);
                go.ObjectShowing.gameObject.SetActive(false);

                if (go.highLight)
                    go.highLight.SetActive(false);
            }
        }

        public void DisableButton()
        {
            if(ObjectShowing)
            ObjectShowing.gameObject.SetActive(false);

            if (highLight)
                highLight.SetActive(false);

            if(DisableImage)
            DisableImage.gameObject.SetActive(true);

            button.enabled = false;
        }

        public void EnableButton()
        {
            if (DisableImage)
                DisableImage.gameObject.SetActive(false);

            button.enabled = true;
        }

        private void OnDisable()
        {
            DisableButton();
        }

        private void OnEnable()
        {
            EnableButton();
        }
    }
}