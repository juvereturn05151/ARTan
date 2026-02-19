using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GhostGame
{
    public class SwipeManager : MonoBehaviour
    {
        private bool tap, swipeLeft, swipeRight, swipeUp, swipeDown, isDraging;
        private Vector2 startTouch, swipeDelta;

        private Vector2 touchPosition = default;

        public static SwipeManager instance { get; private set; }

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        // Update is called once per frame
        void Update()
        {
            #region Standalone Inputs
            if (Input.GetMouseButtonDown(0))
            {
                tap = true;
                isDraging = true;
                startTouch = Input.mousePosition;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isDraging = false;
                Reset();
            }
            #endregion

            #region Mobile Inputs
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                touchPosition = touch.position;
                if (touch.phase == TouchPhase.Began)
                {
                    tap = true;
                    isDraging = true;
                    startTouch = touchPosition;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    isDraging = false;
                    Reset();
                }
            }
            #endregion
            swipeDelta = Vector2.zero;
            if (isDraging)
            {
                if (Input.touchCount > 0)
                {
                    Touch touch = Input.GetTouch(0);

                    touchPosition = touch.position;

                    swipeDelta = touchPosition - startTouch;
                }
                else if (Input.GetMouseButton(0))
                {
                    swipeDelta = (Vector2)Input.mousePosition - startTouch;
                }
            }

            if (swipeDelta.magnitude > 125)
            {
                float x = swipeDelta.x;
                float y = swipeDelta.y;
                if (Mathf.Abs(x) > Mathf.Abs(y))
                {
                    if (x < 0)
                    {
                        swipeLeft = true;
                       // Debug.Log("swipeLeft");
                    }
                    else
                    {
                        swipeRight = true;
                       // Debug.Log("swipeRight");
                    }

                }
                else
                {
                    if (y < 0)
                    {
                        swipeDown = true;
                       // Debug.Log("swipeDown");
                    }
                    else
                    {
                        swipeUp = true;
                       // Debug.Log("swipeUp");
                    }

                }
            }
        }

        private void Reset()
        {
            startTouch = swipeDelta = Vector2.zero;
            swipeLeft = false;
            swipeRight = false;
            swipeDown = false;
            swipeUp = false;
        }

        public Vector2 SwipeDelta { get { return swipeDelta; } }
        public bool SwipeLeft { get { return swipeLeft; } }
        public bool SwipeRight { get { return swipeRight; } }
        public bool SwipeUp { get { return swipeUp; } }
        public bool SwipeDown { get { return swipeDown; } }
    }
}