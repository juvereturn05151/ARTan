using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public class ChangingPageButton : MonoBehaviour
    {
        [SerializeField]
        private Button changingPageButton;

        [SerializeField]
        private GameObject disablePage;

        [SerializeField]
        private GameObject enablePage;

        [SerializeField]
        private GameObject placementIndicator;

        [SerializeField]
        Image disableImage;

        [SerializeField]
        GhostMasterTurn ghostMasterTurn;

        // Start is called before the first frame update
        void Awake()
        {
            changingPageButton.onClick.AddListener(Change);
        }


        // Update is called once per frame
        void Change()
        {
            if (disablePage)
                disablePage.SetActive(false);

            if (enablePage)
                enablePage.SetActive(true);

            if (placementIndicator)
                placementIndicator.SetActive(false);

            /*if (ghostMasterTurn)
                ghostMasterTurn.SetCurrentGameplayButtonToNull();*/

            if (GhostMasterTutorial.instance.CurrentGhostMasterTutorialstate == GhostMasterTutorialState.ClickAtWeapon)
            {
                if (changingPageButton.name == "WeaponButton")
                {
                    GhostMasterTutorial.instance.ChangeGhostMasterTutorialState(GhostMasterTutorialState.ChooseWeapon1);
                }
            }
        }

        private void OnDisable()
        {
            DisableButton();
        }

        private void OnEnable()
        {
            EnableButton();
        }

        public void DisableButton()
        {
            disableImage.gameObject.SetActive(true);
            changingPageButton.enabled = false;
        }

        public void EnableButton()
        {
            disableImage.gameObject.SetActive(false);
            changingPageButton.enabled = true;
        }

    }
}