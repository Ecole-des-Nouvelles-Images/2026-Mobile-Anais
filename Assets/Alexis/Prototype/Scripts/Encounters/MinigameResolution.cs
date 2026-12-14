using System;
using System.Collections.Generic;
using Alexis.Prototype.Scripts.Encounters.Ennemies;
using Alexis.Prototype.Scripts.Terrain;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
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
        [SerializeField] private TextMeshProUGUI _timeText;
        [SerializeField] private float _timeBeforeAttack = 5;
        private float timeInEncounter;
        private int printedNumber;
        
        [Header("Slider"), Space(5)]
        [SerializeField] private Slider _slider;
        
        [Header("Components")]
        private EncounterResilience _encounterResilience;
        private TileSpawner tileSpawner;
        
        [Header("Dico")]
        private Dictionary<TouchType, Texture2D> stances = new();
        
        private TouchType lastTouchDone;

        void Start()
        {
            _encounterResilience = GetComponentInParent<EncounterResilience>();
            _encounterResilience.OnDeath += EncounterResilienceOnDeath;
            tileSpawner = GetComponentInParent<TileSpawner>();
            foreach (EnnemyStanceSo stance in _stances)
            {
                stances.Add(stance.TouchType, stance.Texture2D);
            }
        }
        
        void Update()
        {
            if (EncounterType == EncouterType.Enemy)
            {
                lastTouchDone = HandleTouch();
                timeInEncounter += Time.deltaTime;
                printedNumber = (int)_timeBeforeAttack - (int)timeInEncounter;
                _timeText.text = printedNumber.ToString();
                if (timeInEncounter >= _timeBeforeAttack)
                {
                    PlayerDamaged();
                }
                
                if (lastTouchDone == _minigameWiningInput)
                {
                    _minigameWiningInput = _possibleInputs[Random.Range(0, _possibleInputs.Length)];
                    EncounterDamaged();
                }
                
                else if(lastTouchDone != TouchType.None)
                {
                    PlayerDamaged();
                }
            }
            
            else if (EncounterType == EncouterType.Obstacle)
            {
                if (lastTouchDone == _minigameWiningInput)
                {
                    _minigameWiningInput = _possibleInputs[Random.Range(0, _possibleInputs.Length)];
                    EncounterDamaged();
                }
            }
            
            else if (EncounterType == EncouterType.Trap) 
            {
                
            }
        }
        
        private void EncounterResilienceOnDeath(object sender, EventArgs e)
        {
            tileSpawner.ResumeMovement = true;
        }

        private void PlayerDamaged()
        {
            PlayerHealth.TakeDamage(_damageOnLoss);
            timeInEncounter = 0;
        }
        
        private void EncounterDamaged()
        {
            _encounterResilience.TakeDamage(_damageReceived, stances[_minigameWiningInput]);
            timeInEncounter = 0;
        }

        public void MovePlayer(float value)
        {
            PlayerHealth.gameObject.transform.position = new Vector3(value, 0, 0);
        }
    }
}