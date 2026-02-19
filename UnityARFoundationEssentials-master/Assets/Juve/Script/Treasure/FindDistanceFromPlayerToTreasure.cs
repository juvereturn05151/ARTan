using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public class FindDistanceFromPlayerToTreasure : MonoBehaviour
    {
        [SerializeField]
        GameObject CandleLight;

        Treasure Treasure;

        Vector3 currentPlayerPosition;

        Vector3 beginPlayerPosition;

        float maximumDistance;

        float currentDistance;

        [SerializeField]
        Text distanceText;

        [SerializeField]
        Text candleSizeText;

        [SerializeField]
        Slider slider;

        // Start is called before the first frame update
        void Start()
        {

            UpdatePlayerPosition();
            beginPlayerPosition = currentPlayerPosition;
            Treasure = FindObjectOfType<Treasure>();
            if (Treasure)
            {
                maximumDistance = ((currentPlayerPosition - Treasure.transform.position).sqrMagnitude);
            }

        }

        // Update is called once per frame
        void Update()
        {
            if (!Treasure)
            {
                return;
            }
            UpdatePlayerPosition();
            UpdateCurrentDistance();
        }

        void UpdatePlayerPosition()
        {
            currentPlayerPosition = GameManager.instance.GetPlayer().transform.position;
        }

        void UpdateCurrentDistance()
        {
            distanceText.text = currentDistance.ToString();
            currentDistance = (currentPlayerPosition - Treasure.transform.position).sqrMagnitude;
            if (currentDistance >= maximumDistance)
            {
                maximumDistance = currentDistance;
            }
            slider.value = 1.0f - (currentDistance / maximumDistance);
        }

        void UpdateCandleLight()
        {
            float distanceUnit = currentDistance / maximumDistance;
            CandleLight.transform.localScale = (new Vector3(1.0f, 1.0f, 1.0f) - Vector3.Lerp(beginPlayerPosition, Treasure.transform.position, distanceUnit)) / (currentPlayerPosition - Treasure.transform.position).sqrMagnitude / 0.01f;
            candleSizeText.text = CandleLight.transform.localScale.x.ToString();
        }
    }
}