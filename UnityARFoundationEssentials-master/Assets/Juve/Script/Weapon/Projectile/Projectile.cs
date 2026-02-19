using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField]
        float speed = 0.1f;

        float beginTime;

        [SerializeField]
        float destroyTime = 3.0f;

        Player owner;

        [SerializeField]
        ActionToBeKilled action;

        [SerializeField]
        int damage;

        [SerializeField]
        string soundName;

        public ActionToBeKilled GetActionToBeKilled()
        {
            return action;
        }

        public int GetDamage()
        {
            return damage;
        }

        [SerializeField]
        GameObject destroyEffect;

        // Start is called before the first frame update
        public virtual void Start()
        {
            beginTime = Time.time;
            SoundManager.Instance.Play(soundName);
        }

        // Update is called once per frame
        public virtual void Update()
        {
            transform.Translate(Vector3.forward * speed);
            if (Time.time >= beginTime + destroyTime)
            {
                Destroy(this.gameObject);
            }
        }

        public virtual void OnDestroy()
        {
            if(destroyEffect)
            Instantiate(destroyEffect, this.transform.position, Quaternion.identity);
        }
    }
}