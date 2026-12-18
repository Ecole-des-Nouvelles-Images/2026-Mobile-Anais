using Alexis.Prototype.Scripts.Player;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class Minigame : MonoBehaviour
    {
        private Vector2 startTouchPosition;
        private Vector2 endTouchPosition;
        private Vector2 swipeDelta;
        
        [Header("EncounterType")]
        public EncounterType TypeOfEncounter;

        [Header("TrapType")] 
        public TrapType TypeOfTrap;
        
        [Header("ObstacleType")] 
        public ObstacleType TypeOfObstacle;

        [HideInInspector] public PlayerHealth PlayerHealth;
        
        [Header("MinimumSwipe"), Space(5)]
        [SerializeField] private float minimumSwipeDistance = 50;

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
            SwipeDiagonalToLowerLeft,
            None
        }
        
        public enum EncounterType
        {
            Enemy,
            Obstacle,
            Trap,
            Boss,
            None
        }

        public enum TrapType
        {
            Pit,
            BearTrap,
            WaterPuddle,
            None
        }
        
        public enum ObstacleType
        {
            Log,
            Rock,
            None
        }
        
        public TouchType HandleTouch()
        {
            if (Input.touchCount > 0)
            {
                if (Input.GetTouch(0).phase == TouchPhase.Began)
                {
                    startTouchPosition = Input.GetTouch(0).position;
                }

                if (Input.GetTouch(0).phase == TouchPhase.Ended)
                {
                    endTouchPosition = Input.GetTouch(0).position;
                    swipeDelta = endTouchPosition - startTouchPosition;
                    
                    if (swipeDelta.magnitude >= minimumSwipeDistance)
                    {
                        return DetectSwipe(swipeDelta);
                    }
                    else {
                        return TouchType.Tap;
                    }
                }
            }
            return TouchType.None;
        }
        
        private TouchType DetectSwipe(Vector2 delta)
        {
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            angle = (angle + 360f) % 360f;
            int direction = Mathf.RoundToInt(angle / 45f) % 8;

            return direction switch
            {
                0 => TouchType.SwipeRight,
                1 => TouchType.SwipeDiagonalToUpperRight,
                2 => TouchType.SwipeUp,
                3 => TouchType.SwipeDiagonalToUpperLeft,
                4 => TouchType.SwipeLeft,
                5 => TouchType.SwipeDiagonalToLowerLeft,
                6 => TouchType.SwipeDown,
                7 => TouchType.SwipeDiagonalToLowerRight,
                _ => TouchType.None
            };
        }
    }
}