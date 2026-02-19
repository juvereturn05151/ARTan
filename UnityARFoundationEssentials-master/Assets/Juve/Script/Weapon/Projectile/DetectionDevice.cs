using UnityEngine;

namespace GhostGame
{
    public class DetectionDevice : MonoBehaviour
    {

        [SerializeField]
        private Renderer rend;

        bool isDissolving = false;

        bool isForming = false;

        bool isVisible = false;

        float beginVisibleTime;

        [SerializeField]
        float visibleTime = 3.0f;

        float changingValue = 1.0f;

        [SerializeField]
        float changeSpeed = 1.5f;

        [SerializeField]
        GameObject CandleFire;

        private void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (CandleFire)
                CandleFire.transform.localScale = new Vector3(1 - (changingValue / -3.0f), 1 - (changingValue / -3.0f), 1 - (changingValue / -3.0f));

            if (isVisible)
            {
                UpdateDissolving();
                UpdateWhenVisible();
            }
            else
            {
                UpdateForming();
            }
//            Debug.Log(rend.material.GetFloat("_DissolveValue"));
        }

        public void BeginDissolving()
        {
            isDissolving = true;
        }

        public void BeginForming()
        {

            isForming = true;

            changingValue = -3.0f;
            rend.material.SetFloat("_DissolveValue", changingValue);
        }

        void BeginBeingVisible()
        {
            isVisible = true;
            beginVisibleTime = Time.time;
        }

        void UpdateDissolving()
        {
            if (isDissolving)
            {
                changingValue -= Time.deltaTime * changeSpeed;
                rend.material.SetFloat("_DissolveValue", changingValue);
                if (rend.material.GetFloat("_DissolveValue") <= -3.0f)
                {
                    isVisible = false;
                    isDissolving = false;
                }
            }
        }

        void UpdateForming()
        {
            if (isForming)
            {
                changingValue += Time.deltaTime * changeSpeed;
                rend.material.SetFloat("_DissolveValue", changingValue);
                if (rend.material.GetFloat("_DissolveValue") >= 0.0f)
                {
                    isForming = false;
                    BeginBeingVisible();
                }
            }
        }

        void UpdateWhenVisible()
        {
            if (!isDissolving)
            {
                if (Time.time >= beginVisibleTime + visibleTime)
                {
                    BeginDissolving();
                }
            }
        }

    }
}