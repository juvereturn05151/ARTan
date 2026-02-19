using System.Collections.Generic;
using UnityEngine;

namespace GhostGame {
    enum GhostType 
    { 
        HandGhost,
        HandicappedGhost = 3,
        BurningGhost = 4,
        RevengeGhost = 5
    }

    public class Human : ObjectPlacement
    {
        const float maxHealth = 2;

        float health;

        int killerInput1;

        int killerInput2;

        DictionaryScript killTypeDict;

        [SerializeField]
        Ghost[] ghosts;

        [SerializeField]
        GameObject flame;

        [SerializeField]
        GameObject blood;

        [SerializeField]
        GameObject spawnEffect;

        Dictionary<string, Ghost> ghostDict = new Dictionary<string, Ghost>();

        [SerializeField]
        Animator anim;

        // Start is called before the first frame update
        void Start()
        {
            SoundManager.Instance.Play("SomebodyHelpsme");

            foreach (Ghost _ghost in ghosts)
            {
                ghostDict.Add(_ghost.name, _ghost);
            }

            killTypeDict = GetComponent<DictionaryScript>();

             health = maxHealth;

            anim.SetInteger("Health", (int)health);
        }

        public void DecreaseHealthAndAssignKillerInput(string inputName) 
        {
            if (inputName == "Burn")
            {
                flame.SetActive(true);
            }
            else
            {
                blood.SetActive(true);
            }
            SoundManager.Instance.Play("Urgh");
            if (health == 2)
            {
                killerInput1 = killTypeDict.TryGetValue(inputName);
            }
            else if(health == 1)
            {
                killerInput2 = killTypeDict.TryGetValue(inputName);
            }
            health--;
            UpdateStatusWithHealth();
        }

        void UpdateStatusWithHealth()
        {
            anim.SetInteger("Health", (int)health);

        }

        public void SpawnGhost()
        {
            switch (health)
            {
                case 1:

                    break;
                default:
                    switch (killerInput1 + killerInput2)
                    {
                        case (int)GhostType.HandicappedGhost:
                            if (ghostDict.TryGetValue("HandSpawnerGhost", out Ghost temp0))
                            {
                                Instantiate(temp0, this.transform.position, this.transform.rotation);
                            }
                            break;
                        case (int)GhostType.BurningGhost:
                            Debug.Log("BurningGhost");
                            if (ghostDict.TryGetValue("BurningGhost", out Ghost temp1))
                            {
                                Instantiate(temp1, this.transform.position, this.transform.rotation);
                            }
                            break;
                        case (int)GhostType.RevengeGhost:
                            if (ghostDict.TryGetValue("WitchGhost", out Ghost temp2))
                            {
                                Instantiate(temp2, this.transform.position, this.transform.rotation);
                            }
                            Debug.Log("RevengeGhost");
                            break;
                        default:
                            if (ghostDict.TryGetValue("NormalGhostPrefab", out Ghost temp3))
                            {
                                Instantiate(temp3, this.transform.position, this.transform.rotation);
                            }
                            Debug.Log("HandGhostGhost");
                            break;
                    }
                    break;
            }
            SoundManager.Instance.Play("TransformStorm");
            Instantiate(spawnEffect, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }
}