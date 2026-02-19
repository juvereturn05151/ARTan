using UnityEngine;

namespace GhostGame
{
    public class CursedCircle : MonoBehaviour
    {

        float beginTime;

        [SerializeField]
        float destroyTime = 3.0f;

        Player owner;
        // Start is called before the first frame update
        public virtual void Start()
        {
            beginTime = Time.time;
        }

        // Update is called once per frame
        public virtual void Update()
        {
            if (Time.time >= beginTime + destroyTime)
            {
                Destroy(this.gameObject);
            }
        }

        public void OnTriggerExit(Collider other)
        {
            if (GameManager.instance.CurrentGameState == GameState.HuntTreasure)
            {
                if (other.gameObject.tag == "Player")
                {
                    //GameManager.instance.ChangeGameState(GameState.EndGame);
                    //GameManager.instance.GetPlayer().SetWin(false);
                }
            }
        }
    }
}