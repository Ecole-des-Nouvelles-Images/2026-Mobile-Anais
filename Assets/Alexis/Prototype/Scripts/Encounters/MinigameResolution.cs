using System;
using System.Collections.Generic;
using Alexis.Prototype.Scripts.Encounters.Ennemies;
using Alexis.Prototype.Scripts.Terrain;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class MinigameResolution : Minigame
    {
        [Header("ScriptableObject")]
        [SerializeField] private EnnemyStanceSo[] _stances;
        
        [Header("Win conditions"), Space(5)]
        public TouchType _minigameWiningInput;
        [SerializeField] private TouchType[] _possibleInputs;
        
        [Header("Damages"), Space(5)]
        [SerializeField] private int _damageOnLoss = 1;
        [SerializeField] private int _damageReceived = 1;

        [Header("Timer"), Space(5)]
        [SerializeField ] private float _timeBeforeAttack = 5;
        private float timeInEncounter;
        
        [Header("Components")]
        private EncounterResilience _encounterResilience;
        private TileSpawner tileSpawner;
        
        [Header("Dico")]
        private Dictionary<TouchType, Material> stances = new();
        
        
        private TouchType lastTouchDone;

        void Start()
        {
            _encounterResilience = GetComponentInParent<EncounterResilience>();
            _encounterResilience.OnDeath += EncounterResilienceOnDeath;
            tileSpawner = GetComponentInParent<TileSpawner>();
            foreach (EnnemyStanceSo stance in _stances)
            {
                stances.Add(stance.TouchType, stance.Material);
            }
        }
        
        void Update()
        {
            timeInEncounter += Time.deltaTime;
            if (timeInEncounter >= _timeBeforeAttack)
            {
                PlayerHealth.TakeDamage(_damageOnLoss);
                timeInEncounter = 0;
            }
            
            lastTouchDone = HandleTouch();
            if (lastTouchDone == _minigameWiningInput)
            {
                _minigameWiningInput = _possibleInputs[Random.Range(0, _possibleInputs.Length)];
                //Debug.Log(stances[_minigameWiningInput]);
                _encounterResilience.TakeDamage(_damageReceived, stances[_minigameWiningInput]);
                Debug.Log("Minigame Wining input is : " + _minigameWiningInput);
                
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
