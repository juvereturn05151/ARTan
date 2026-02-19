using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    [CreateAssetMenu(fileName = "_RewardItem", menuName = "RewardItem")]
    public class RewardItem: ScriptableObject
    {
        [SerializeField]
        int designatedScore;

        public int _designatedScore
        {
            get
            {
                return designatedScore;
            }
        }


        [SerializeField]
        Sprite picture;

        public Sprite _picture
        {
            get
            {
                return this.picture;
            }
        }

        [SerializeField]
        string rewardName;

        public string _rewardName
        {
            get
            {
                return this.rewardName;
            }
        }

        [SerializeField]
        string soundName;

        public string _soundName
        {
            get
            {
                return this.soundName;
            }
        }
    }
}