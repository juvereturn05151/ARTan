using UnityEngine;

namespace GhostGame {
    public class GhostTransformingManager : MonoBehaviour
    {

        [SerializeField]
        Ghost ghostAgent;

        [SerializeField]
        GameObject bodyObject;

        [SerializeField]
        GameObject stunBarUI;

        public GameObject GetBodyObject() { return bodyObject; }

        [SerializeField]
        private Renderer rend;

        [SerializeField]
        private Material normalMaterial;

        [SerializeField]
        private Material aggressiveMaterial;

        bool isDissolving = false;

        bool isForming = false;

        bool isVisible = false;

        float beginVisibleTime;

        [SerializeField]
        float visibleTime = 3.0f;

        float changingValue = -3.0f;

        [SerializeField]
        float changeSpeed = 1.5f;

        [SerializeField]
        bool formingWhenStart = true;

        public virtual void Start()
        {
            if (formingWhenStart)
            {
                BeginForming();
            }

        }

        [SerializeField]
        string OnAppearSound;

        // Update is called once per frame
        void Update()
        {
            if (isVisible)
            {
                UpdateDissolving();
                UpdateWhenVisible();
            }
            else
            {
                UpdateForming();
            }
//           Debug.Log(rend.material.GetFloat("_DissolveValue"));
        }

        public void BeginDissolving()
        {
            isDissolving = true;
        }

        public void BeginForming()
        {
            SoundManager.Instance.Play(OnAppearSound);

            if (!isVisible)
            {
                isForming = true;

                changingValue = -3.0f;
                rend.material.SetFloat("_DissolveValue", changingValue);
            }

        }

        void BeginBeingVisible()
        {
            isVisible = true;
            isDissolving = false;
            bodyObject.SetActive(true);
            /*if (stunBarUI)
                stunBarUI.SetActive(true);*/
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
                    bodyObject.SetActive(false);
                   /* if(stunBarUI)
                    stunBarUI.SetActive(false);*/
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
           // Debug.Log("I'm visible");
            if (!isDissolving)
            {
                if (Time.time >= beginVisibleTime + visibleTime)
                {
                    BeginDissolving();
                }
            }
        }

        public void ChangeToAggressiveMaterial()
        {
            rend.material = aggressiveMaterial;
            rend.material.SetFloat("_DissolveValue", changingValue);
        }

        public void ChangeToNormalMaterial()
        {
            rend.material = normalMaterial;
            rend.material.SetFloat("_DissolveValue", changingValue);
        }

    }
}