using UnityEngine;

namespace GhostGame
{
    public class Dagger : MonoBehaviour
    {
        [SerializeField]
        Animator anim;

        void Start()
        {
            anim.SetBool("Attack", true);
        }

        public void EndUse()
        {
            Destroy(this.gameObject);
        }
    }
}