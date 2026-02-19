using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public class Player : MonoBehaviour
    {
        [SerializeField]
        float MaxHealth = 10;

        float health;

        [SerializeField]
        Image healthUI;

        float speed;

        bool cursed = false;

        bool timeCount = false;

        float timeUsed;

        int ghostKilled;

        float damageTaken;

        bool win = false;

        public void SetWin(bool condition)
        {
            win = condition;
        }

        public bool GetWin()
        {
            return win;
        }

        [SerializeField]
        ScoreCalculator scoreCalculator;

        [SerializeField]
        CursedCircle cursedCirlce;

        CursedCircle currentCursedCirlce;

        [SerializeField]
        Text timeLeft;

        [SerializeField]
        float expectedTime;

        private void Start()
        {
            health = MaxHealth;

            GameManager.instance.OnGameOver += GameOver;

        }

        private void Update()
        {
            if (timeCount)
            {
                timeUsed += Time.deltaTime;
                timeLeft.text = (expectedTime - timeUsed).ToString();
            }
            speed = Input.acceleration.sqrMagnitude;
        }

        public void DecreaseHealth(float healthDecreaseAmount)
        {
            health -= healthDecreaseAmount;
            damageTaken += healthDecreaseAmount;
            if (health <= 0)
            {
                GameManager.instance.ChangeGameState(GameState.EndGame);
                GameManager.instance.GetPlayer().SetWin(false);
            }
            else
            {
                SoundManager.Instance.Play2("PlayerHit");
            }
            UpdateHealth();
        }

        public void ReplenishHealth()
        {
            health = MaxHealth;
            UpdateHealth();
        }

        void UpdateHealth()
        {
            healthUI.color = new Color(healthUI.color.r, healthUI.color.g, healthUI.color.b, 1.0f - (health / MaxHealth));
        }

        public void addGhostkilled()
        {
            ghostKilled++;
            scoreCalculator.UpdateScore(10);
        }

        public void addGhostkilled(int score)
        {
            ghostKilled++;
            scoreCalculator.UpdateScore(score);
        }

        public void StartTimeCount(bool start)
        {
            timeCount = start;
        }

        public void OnTriggerStay(Collider other)
        {
            if (GameManager.instance.CurrentGameState == GameState.HuntTreasure)
            {
                if (other.gameObject.tag == "Ghost")
                {
                    DecreaseHealth(Time.deltaTime);
                    /*if (!currentCursedCirlce)
                    {
                        CreateCursedCircle();
                    }*/
                }
            }

        }

        public void OnTriggerEnter(Collider other)
        {
            if (GameManager.instance.CurrentGameState == GameState.HuntTreasure)
            {
                if (other.gameObject.tag == "GhostProjectile")
                {
                    DecreaseHealth(10.0f);
                    Destroy(other.gameObject);
                }
                if (other.gameObject.tag == "GhostCollision")
                {
                    DecreaseHealth(20.0f);
                }
            }
        }

        void CreateCursedCircle()
        {
            currentCursedCirlce = Instantiate(cursedCirlce, transform.position + new Vector3(0.0f,-5.0f,0.0f), cursedCirlce.transform.rotation);
        }

        public float GetSpeed()
        {
            return speed;
        }

        void GameOver()
        {
            scoreCalculator.CalculateFinalScore(timeUsed, ghostKilled, damageTaken);
        }
    }
}