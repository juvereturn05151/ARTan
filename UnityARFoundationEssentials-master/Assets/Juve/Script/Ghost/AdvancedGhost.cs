using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public enum ActionToBeKilled
    {
        None,
        SacredRice,
        DaggerStraight,
        DaggerLeft,
        DaggerRight,
        DaggerCounter
    }

    public class AdvancedGhost : Ghost
    {
        float stunPoint;

        [SerializeField]
        Animator motionAnimator;

        [SerializeField]
        Slider stunBarSlider;

        [SerializeField]
        ParticleSystem healthFog;

        [SerializeField]
        KillingAction[] actionsToBeRandomized;

        List<KillingAction> actionsNeedToBeKilled = new List<KillingAction>();

        [SerializeField]
        Image[] killingDisplay = new Image[3];

        [SerializeField]
        Image[] killingDisplayBG = new Image[3];

        int currentKillingActionIndex = 0;

        public override void Start()
        {
            base.Start();
            stunBarSlider.value = currentHealth/ defaultHealth;
            if (healthFog)
            {
                healthFog.startSize = 1.0f - (currentHealth / defaultHealth);
            }
            //GenerateActionsNeedToBeKilled();
        }

        public void GenerateActionsNeedToBeKilled() 
        {
            for (int i = 0; i < 3; i++)
            {
                actionsNeedToBeKilled.Add(actionsToBeRandomized[Random.Range(0, actionsToBeRandomized.Length)]);
                killingDisplay[i].sprite = actionsNeedToBeKilled[i]._picture;
            }
            killingDisplayBG[0].color = Color.green;
        }

        public void CheckKillingAction(ActionToBeKilled action)
        {


            if (action == actionsNeedToBeKilled[0]._action)
            {
                if (currentKillingActionIndex == 2)
                {
                    AIAgent.currentState = new StateStun(AIAgent);
                }
                else
                {
                    actionsNeedToBeKilled.RemoveAt(0);
                    killingDisplayBG[currentKillingActionIndex].color = Color.white;
                    currentKillingActionIndex++;
                    killingDisplayBG[currentKillingActionIndex].color = Color.green;
                }


            }
        }


        public override void ChangeToStunMode(bool stun)
        {
            base.ChangeToStunMode(stun);
            if (motionAnimator)
            {
                motionAnimator.SetBool("Stun", stun);
            }
        }

        public void ChangeToAttackAnimation(bool atk)
        {
            if (motionAnimator)
            {
                motionAnimator.SetBool("Attack", atk);
            }
        }

        public override void OnTriggerEnter(Collider collision)
        {
            if (GameManager.instance.CurrentGameState != GameState.HuntTreasure)
                return;

            if (collision.gameObject.tag == "Weapon" && collision.gameObject.GetComponent<Projectile>())
            {
                SoundManager.Instance.Play(OnSeePlayerSound);
                AIAgent.TargetPlayer = GameManager.instance.GetPlayer();
                AIAgent.currentState = new StateAttack(AIAgent);
                HealthDecrease(collision.gameObject.GetComponent<Projectile>().GetDamage());
                Destroy(collision.gameObject);
                //CheckKillingAction(collision.gameObject.GetComponent<Projectile>().GetActionToBeKilled());
            }
            if (collision.gameObject.tag == "Counter")
            {
                AIAgent.currentState = new StateStun(AIAgent);
            }
            if (collision.gameObject.tag == "Dagger")
            {
                IncreaseStunPoint();
            }
        }

        protected void IncreaseStunPoint()
        {
            stunPoint += 25f;
            stunBarSlider.value = stunPoint;
            if (stunPoint >= 100)
            {
                AIAgent.currentState = new StateStun(AIAgent);
            }
        }

        protected void HealthDecrease(float decreaseAmount)
        {
            currentHealth -= decreaseAmount;
            stunBarSlider.value = currentHealth/defaultHealth;

            if (healthFog)
            {
                healthFog.startSize = 1.0f - (currentHealth / defaultHealth);
            }

            if (currentHealth <= 0)
            {
                AIAgent.currentState = new StateStun(AIAgent);
            }
        }
    }
}