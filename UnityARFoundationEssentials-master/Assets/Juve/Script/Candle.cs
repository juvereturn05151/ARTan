using UnityEngine;
using UnityEngine.UI;

namespace GhostGame
{
    public class Candle : UsableObject
    {
        Ghost[] ghosts;

        [SerializeField]
        DetectionDevice detectionDevice;

        public override void Use()
        {
            ghosts = FindObjectsOfType<Ghost>();
            foreach (Ghost g in ghosts)
            {
                g.GetGhostTransManager().BeginForming();
            }
            detectionDevice.BeginForming();
        }
    }
}