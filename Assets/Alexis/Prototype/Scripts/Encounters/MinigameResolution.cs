using System;
using System.Collections.Generic;
using Alexis.Prototype.Scripts.Encounters.Ennemies;
using Alexis.Prototype.Scripts.Terrain;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
        
        [Header("PitCollider"), Space(5)]
        [SerializeField] private GameObject _pitCollider;

        [Header("Log Timer"), Space(5)] 
        [SerializeField] private float _timeBetweenSwipes;
        private bool hasSwipped;
        private float timeSinceSwap = 0;
        
        
        [Header("Components")]
        private EncounterResilience _encounterResilience;
        private TileSpawner tileSpawner;
        
        [Header("Dico")]
        private Dictionary<TouchType, Texture2D> stances = new();
        
        private TouchType lastTouchDone;
        
        private bool pitJumped = false;

        private void Start()
        {
            _encounterResilience = GetComponentInParent<EncounterResilience>();
            _encounterResilience.OnDeath += EncounterResilienceOnDeath;
            tileSpawner = GetComponentInParent<TileSpawner>();
            foreach (EnnemyStanceSo stance in _stances)
            {
                stances.Add(stance.TouchType, stance.Texture2D);
            }
        }

        private void Update()
        {
            switch (TypeOfEncounter)
            {
                case EncounterType.Enemy or EncounterType.Boss:
                {
                    if (!EventSystem.current.IsPointerOverGameObject()) {
                        lastTouchDone = HandleTouch();
                    }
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

                    break;
                }
                case EncounterType.Obstacle:
                {
                    lastTouchDone = HandleTouch();
                    if (TypeOfObstacle == ObstacleType.Rock)
                    {
                        if (lastTouchDone == _minigameWiningInput)
                        {
                            _minigameWiningInput = _possibleInputs[Random.Range(0, _possibleInputs.Length)];
                            EncounterDamaged();
                        }
                    }
                
                    else if (TypeOfObstacle == ObstacleType.Log)
                    {
                        TouchType lastWinningInput = _minigameWiningInput;
                        TouchType newWinningInput = TouchType.None;
                        if (hasSwipped)
                        {
                            timeSinceSwap += Time.deltaTime;
                            if (timeSinceSwap >= _timeBetweenSwipes)
                            {
                                hasSwipped = false;
                                timeSinceSwap = 0;
                                _minigameWiningInput = _possibleInputs[0];
                                _encounterResilience.HealMax();
                            }
                        }
                        if (lastTouchDone == _minigameWiningInput)
                        {
                            foreach (TouchType input in _possibleInputs)
                            {
                                if (lastWinningInput != input && input != TouchType.None)
                                {
                                    newWinningInput = input;
                                }
                            }
                            _minigameWiningInput = newWinningInput;
                            EncounterDamaged();
                            hasSwipped = true;
                        }
                    }

                    break;
                }
                case EncounterType.Trap:
                {
                    if (TypeOfTrap == TrapType.Pit)
                    {
                        lastTouchDone = HandleTouch();
                    
                        if (lastTouchDone == _minigameWiningInput && !pitJumped && GameManager.Instance.Player.transform.position.y == 0)
                        {
                            pitJumped = true;
                            GameManager.Instance.Player.transform.Translate(Vector3.up, Space.World);
                            _pitCollider.SetActive(false);
                        }
                    }

                    break;
                }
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