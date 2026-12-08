using Alexis.Prototype.Scripts.Terrain;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class MinigameResolution : Minigame
    {
        [SerializeField] private TouchType _minigameWiningInput;
        
        
        private TileSpawner tileSpawner;
        private TouchType lastTouchDone;

        void Start()
        {
            tileSpawner = GetComponentInParent<TileSpawner>();
        }
        
        void Update()
        {
            lastTouchDone = HandleTouch();

            if (lastTouchDone == _minigameWiningInput)
            {
                tileSpawner.resumeMovement = true;
                Destroy(gameObject);
            }
        }
    }
}
