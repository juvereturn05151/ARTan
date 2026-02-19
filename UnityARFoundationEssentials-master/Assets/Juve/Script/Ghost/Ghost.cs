using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class Ghost : ObjectPlacement
    {
        [SerializeField]
        protected float defaultHealth = 1;

        protected float currentHealth;

        public float GetHealth()
        {
            return currentHealth;
        }



        [SerializeField]
        GameObject RedEyes;

        [SerializeField]
        GameObject StunPic;

        [SerializeField]
        GameObject talisman;

        [SerializeField]
        protected GameObject explosionEffect;

        [SerializeField]
        Visor visor;

        [SerializeField]
        GhostTransformingManager ghostTransManager;
        public GhostTransformingManager GetGhostTransManager()
        {
            return ghostTransManager;
        }

        [SerializeField]
        protected AIAgent AIAgent;

        public AIAgent GetAIAgent()
        {
            return AIAgent;
        }

        [SerializeField]
        protected Animator animator;

        bool stunned = false;
        public bool GetStunned()
        {
            return stunned;
        }

        bool death = false;
        public bool GetDeath()
        {
            return death;
        }

        [SerializeField]
        protected int score = 0;

        public virtual void Start()
        {
            currentHealth = defaultHealth;
        }

        [SerializeField]
        public string OnSeePlayerSound;


        [SerializeField]
        public string DeathSound;

        public void DestroyItself()
        {
            if (GameManager.instance.GetPlayer())
            {
                GameManager.instance.GetPlayer().addGhostkilled(score);
            }
            CreateDeathExplosion();
            Destroy(this.gameObject);
        }

        public void CreateDeathExplosion()
        {
            SoundManager.Instance.Play(DeathSound);

            Instantiate(explosionEffect, this.transform.position, this.transform.rotation);
        }

        public void ChangeToAggresiveMode()
        {
            ghostTransManager.ChangeToAggressiveMaterial();

            if (RedEyes)
                RedEyes.SetActive(true);
        }

        public virtual void ChangeToStunMode(bool stun)
        {
            stunned = stun;

            ghostTransManager.ChangeToNormalMaterial();

            talisman.SetActive(stunned);

            if (StunPic)
                StunPic.SetActive(stunned);

            if (visor)
                visor.gameObject.SetActive(!stunned);

            if (animator)
            {
                animator.SetBool("Stun", stunned);
            }
        }

        public void ChangeToDeathMode(bool die)
        {
            death = die;
            AIAgent.currentState = new StateDeath(AIAgent);
            if (animator)
            {
                animator.SetBool("Die", die);
            }
        }

        public void SetActiveTalisman(bool act)
        {
            if (talisman)
                talisman.SetActive(act);
        }

        public void ChangeToNormalMode()
        {
            ghostTransManager.ChangeToNormalMaterial();

            if (RedEyes)
                RedEyes.SetActive(false);
            if (StunPic)
                StunPic.SetActive(false);
        }

        public virtual void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.tag == "Weapon")
            {
                //DecreaseHealth();
                AIAgent.currentState = new StateDeath(AIAgent);
            }
            if (collision.gameObject.tag == "TalismanProjectile")
            {
                //DecreaseHealth();
                SetActiveTalisman(true);
            }
            if (collision.gameObject.tag == "Dagger")
            {
                CreateDeathExplosion();
                DecreaseHealth();
            }
        }

        public virtual void OnTriggerEnter(Collider collision)
        {
            if (GameManager.instance.CurrentGameState != GameState.HuntTreasure)
                return;

            if (collision.gameObject.tag == "Weapon")
            {
                SoundManager.Instance.Play(OnSeePlayerSound);
                AIAgent.TargetPlayer = GameManager.instance.GetPlayer();
                AIAgent.currentState = new StateAttack(AIAgent);
                DecreaseHealth();
                Destroy(collision.gameObject);
                //AIAgent.currentState = new StateDeath(AIAgent);
            }
            if (collision.gameObject.tag == "TalismanProjectile")
            {
                //DecreaseHealth();
                SetActiveTalisman(true);
            }
            if (collision.gameObject.tag == "Dagger")
            {
                DecreaseHealth();
            }
        }

        protected void DecreaseHealth()
        {
            currentHealth--;
            if (currentHealth <= 0)
            {
                AIAgent.currentState = new StateStun(AIAgent);
                /*if (GetAIAgent().TargetPlayer)
                {
                    GetAIAgent().TargetPlayer.addGhostkilled();
                }
                CreateDeathExplosion();
                Destroy(this.gameObject);*/
            }
        }

        private void OnDestroy()
        {
            
        }

    }
}