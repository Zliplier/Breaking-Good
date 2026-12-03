using System;
using System.Collections.Generic;
using System.Linq;
using Gameplay.Interaction;
using InputSO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zlipacket.Core.Scene;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Scene
{
    public class HeistManager : Singleton<HeistManager>
    {
        public RectTransform alertDisplay;
        public Slider alertBar;
        public RectTransform escapeDisplay;
        public Slider escapeBar;

        private float alert = 0f;
        public float Alert
        {
            get => alert;
            set
            {
                alert = value;
                alertBar.value = alert / maxAlert;
            }
        }

        public float maxAlert;

        public float escapeTime;
        
        [Header("Input")]
        [field: SerializeField] public PlayerMapContext playerInputMap { get; private set; }
        
        private List<ItemHolder> heistItems = new();
        private int stealProgress = 0;
        private Timer escapeTimer;
        
        [field: SerializeField] public HeistMode Mode { get; private set; } = HeistMode.Steal;
        
        public bool IsGameOver { get; private set; } = false;
        public bool IsPlayerWin { get; private set; } = false;

        private void OnEnable()
        {
            playerInputMap.OnEscape += Pause;
        }

        private void OnDisable()
        {
            playerInputMap.OnEscape -= Pause;
        }

        public override void Awake()
        {
            base.Awake();
            escapeTimer = new Timer(escapeTime);
            escapeTimer.OnTimerComplete += GameOver;
            
            alertDisplay?.gameObject.SetActive(Mode == HeistMode.Steal);
            escapeDisplay?.gameObject.SetActive(Mode == HeistMode.Escape);
        }

        private void Start()
        {
            heistItems = FindObjectsByType<ItemHolder>(FindObjectsSortMode.None).ToList();

            foreach (var heistItem in heistItems)
                heistItem.onSteal.AddListener(OnSteal);
        }

        private void Update()
        {
            escapeTimer.Tick(Time.deltaTime);
            if (Mode == HeistMode.Escape)
            {
                escapeBar.value = Mathf.Clamp(1 - escapeTimer.NormalizedTime, 0f, 1f);
            }
        }

        public void EnterEscapeMode()
        {
            if (Mode == HeistMode.Escape)
                return;
            
            Debug.Log("Enter Escape Mode");
            Mode = HeistMode.Escape;
            alertDisplay?.gameObject.SetActive(false);
            escapeDisplay?.gameObject.SetActive(true);
            escapeTimer.Start();
        }

        public void OnSteal()
        {
            stealProgress++;
            if (stealProgress >= heistItems.Count)
                EnterEscapeMode();
        }

        public void Win()
        {
            IsPlayerWin = true;
            playerInputMap.OnEscape -= Pause;
        }
        
        public void GameOver()
        {
            if (IsGameOver)
                return;
            
            IsGameOver = true;
            IsPlayerWin = false;
            playerInputMap.OnEscape -= Pause;
        }

        public void Pause(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            if (!PauseManager.Instance.IsPaused)
            {
                PauseManager.Instance.Pause();
                SceneManager.Instance.LoadSceneAdditive("PauseScene");
            }
            else
            {
                PauseManager.Instance.Resume();
                SceneManager.Instance.UnloadScene("PauseScene");
            }
        }
    }

    public enum HeistMode
    {
        Steal, 
        Escape, 
    }
}