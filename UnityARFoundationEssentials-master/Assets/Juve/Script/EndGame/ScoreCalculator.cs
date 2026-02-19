using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public class ScoreCalculator : MonoBehaviour
    {
        #region EndGametextUI

        [SerializeField]
        Text timeLeftText;

        [SerializeField]
        Text ghostKilledText;

        [SerializeField]
        Text injuryText;

        [SerializeField]
        Text totalScoreText;

        #endregion

        #region InGametextUI

        int score;

        [SerializeField]
        Text scoreText;

        #endregion

        [SerializeField]
        float expectedTime;

        [SerializeField]
        int freeScore = 10000;

        [SerializeField]
        RewardGenerator rewardGenerator;

        public int GetScore()
        {
            return score;
        }

        public void CalculateFinalScore(float timeUsed, int ghostKilled, float injury)
        {
            score += freeScore;

            float timeScore = (expectedTime-timeUsed);

            score += (int)timeScore;
            score += (int)injury;

            AssignToGameOverText(timeScore.ToString(), ghostKilled.ToString(), injury.ToString(), score.ToString());

            if(rewardGenerator)
            rewardGenerator.Generatereward();
        }


        public void UpdateScore(int updateScore)
        {
            score += updateScore;
            scoreText.text = score.ToString();
        }

        void AssignToGameOverText(string timeLeft, string ghostKilled, string injury, string totalScore)
        {
            timeLeftText.text = timeLeft;
            ghostKilledText.text = ghostKilled;
            injuryText.text = injury;
            totalScoreText.text = totalScore;
        }
    }
}