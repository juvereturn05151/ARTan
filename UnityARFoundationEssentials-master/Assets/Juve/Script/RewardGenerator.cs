using UnityEngine;
using UnityEngine.UI;


namespace GhostGame
{
    public class RewardGenerator : MonoBehaviour
    {
        [SerializeField]
        ScoreCalculator scoreCalculator;

        [SerializeField]
        RewardItem[] rewardItems;

        [SerializeField]
        Image rewardImage;

        [SerializeField]
        Text rewardName;

        RewardItem currentReward;


        public void Generatereward()
        {
            int score = scoreCalculator.GetScore();

            currentReward = rewardItems[0];
            foreach (RewardItem Reward in rewardItems)
            {
                if (score >= Reward._designatedScore)
                {
                    currentReward = Reward;
                }
            }

            rewardImage.sprite = currentReward._picture;

            rewardName.text = currentReward._rewardName;
        }
    }
}