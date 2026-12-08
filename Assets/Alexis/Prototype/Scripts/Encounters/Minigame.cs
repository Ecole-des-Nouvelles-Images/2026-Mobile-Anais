using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class Minigame : MonoBehaviour
    {
        private Vector2 startTouchPosition;
        private Vector2 endTouchPosition;
        private Vector2 swipeDelta;
        
        [SerializeField] private Vector2 _swipeDamping;
        
        private float minimumSwipeDistance;

        public enum TouchType
        {
            Tap,
            SwipeLeft,
            SwipeRight,
            SwipeUp,
            SwipeDown,
            SwipeDiagonalToUpperRight,
            SwipeDiagonalToUpperLeft,
            SwipeDiagonalToLowerRight,
            SwipeDiagonalToLowerLeft
        }
        
        public TouchType HandleTouch()
        {
            if (Input.touchCount > 0)
            {
                Debug.Log("Ecran touché");
                if (Input.GetTouch(0).phase == TouchPhase.Began)
                {
                    startTouchPosition = Input.GetTouch(0).position;
                }

                if (Input.GetTouch(0).phase == TouchPhase.Ended)
                {
                    swipeDelta = endTouchPosition - startTouchPosition;
                    if (swipeDelta.magnitude >= minimumSwipeDistance)
                    {
                        if (startTouchPosition.y > endTouchPosition.y && startTouchPosition.x > endTouchPosition.x)
                        {
                            return TouchType.SwipeDiagonalToLowerLeft;
                        }

                        if (startTouchPosition.y < endTouchPosition.y && startTouchPosition.x < endTouchPosition.x)
                        {
                            return TouchType.SwipeDiagonalToUpperRight;
                        }

                        if (startTouchPosition.y > endTouchPosition.y && startTouchPosition.x < endTouchPosition.x)
                        {
                            return TouchType.SwipeDiagonalToLowerRight;
                        }

                        if (startTouchPosition.y < endTouchPosition.y && startTouchPosition.x > endTouchPosition.x)
                        {
                            return TouchType.SwipeDiagonalToUpperLeft;
                        }

                        if (startTouchPosition.y < endTouchPosition.y && startTouchPosition.x == endTouchPosition.x)
                        {
                            return TouchType.SwipeUp;
                        }

                        if (startTouchPosition.y > endTouchPosition.y && startTouchPosition.x == endTouchPosition.x)
                        {
                            return TouchType.SwipeDown;
                        }

                        if (startTouchPosition.y == endTouchPosition.y && startTouchPosition.x < endTouchPosition.x)
                        {
                            return TouchType.SwipeRight;
                        }

                        if (startTouchPosition.y == endTouchPosition.y && startTouchPosition.x > endTouchPosition.x)
                        {
                            return TouchType.SwipeLeft;
                        }
                    }
                }
            }
            return TouchType.Tap;
        }
    }
}
