using System;
using Alexis.Prototype.Scripts.Terrain;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class MinigameResolution : Minigame
    {
        [SerializeField] private EncounterResilience _encounterResilience;
        [SerializeField] private TouchType _minigameWiningInput;

        [SerializeField] private int _damageOnLoss = 1;
        [SerializeField] private int _damageReceived = 1;
        
        
        private TileSpawner tileSpawner;
        private TouchType lastTouchDone;

        void Start()
        {
            _encounterResilience = GetComponentInParent<EncounterResilience>();
            _encounterResilience.OnDeath += EncounterResilienceOnDeath;
            tileSpawner = GetComponentInParent<TileSpawner>();
        }
        
        void Update()
        {
            lastTouchDone = HandleTouch();

            if (lastTouchDone == _minigameWiningInput)
            {
                _encounterResilience.TakeDamage(_damageReceived);
            }
            else if(lastTouchDone != TouchType.None)
            {
                PlayerHealth.TakeDamage(_damageOnLoss);
            }
        }
        void EncounterResilienceOnDeath(object sender, EventArgs e)
        {
            tileSpawner.resumeMovement = true;
        }
    }
}
