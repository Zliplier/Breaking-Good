using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gameplay.Interaction;
using Gameplay.Player;
using InputSO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zlipacket.Core.Scene;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Scene
{
    public class HeistScene : Singleton<HeistScene>
    {
        public RectTransform alertDisplay;
        public Slider alertBar;
        public RectTransform escapeDisplay;
        public Slider escapeBar;

        public Button pauseButton;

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

        public int heistScore { get; private set; } = 0;
        
        [Header("Input")]
        [field: SerializeField] public PlayerMapContext playerInputMap { get; private set; }
        
        [Header("Events")]
        public UnityEvent<HeistMode> onModeChanged;
        
        private List<ItemHolder> heistItems = new();
        private int stealProgress = 0;
        private Timer escapeTimer;

        //private Coroutine barSwitch = null;

        [SerializeField] private HeistMode mode = HeistMode.Steal;
        
        public HeistMode Mode
        {
            get => mode;
            private set
            {
                mode = value;
                onModeChanged?.Invoke(mode);
            }
        }

        public bool IsGameOver { get; private set; } = false;
        public bool IsPlayerWin { get; private set; } = false;

        private void OnEnable()
        {
            playerInputMap.OnEscape += PauseInput;
        }

        private void OnDisable()
        {
            playerInputMap.OnEscape -= PauseInput;
        }

        public override void Awake()
        {
            base.Awake();
            escapeTimer = new Timer(escapeTime);
            escapeTimer.OnTimerComplete += GameOver;
            
            pauseButton?.onClick.AddListener(Pause);
            
            alertDisplay?.gameObject.SetActive(Mode == HeistMode.Steal);
            escapeDisplay?.gameObject.SetActive(Mode == HeistMode.Escape);
        }

        private void Start()
        {
            heistItems = FindObjectsByType<ItemHolder>(FindObjectsSortMode.None).ToList();

            foreach (var heistItem in heistItems)
                heistItem.onSteal.AddListener(OnSteal);

            Alert = 0;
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
            if (Mode != HeistMode.Steal)
                return;
            stealProgress++;
            if (stealProgress >= heistItems.Count)
                EnterEscapeMode();
        }

        public Coroutine process = null;
        public bool IsRuning => process != null;

        public void Win()
        {
            if (IsPlayerWin)
                return;
            
            Debug.Log("Win");
            IsPlayerWin = true;
            playerInputMap.OnEscape -= PauseInput;
            CalculateScore();
            
            if (process != null)
                StopCoroutine(process);
            
            process = StartCoroutine(Winning());
        }

        public IEnumerator Winning()
        {
            
            yield return new WaitForSecondsRealtime(1.5f);
            SceneManager.Instance.LoadSceneAdditive("WinScene");
        }
        
        public void GameOver()
        {
            if (IsGameOver)
                return;
            
            Debug.Log("Game Over");
            IsGameOver = true;
            playerInputMap.OnEscape -= PauseInput;
            CalculateScore();
            
            if (process != null)
                StopCoroutine(process);
            process = StartCoroutine(Failing());
        }

        public IEnumerator Failing()
        {
            PlayerController.Instance.Fail();
            // TODO: Zoom in.
            yield return new WaitForSecondsRealtime(2f);
            SceneManager.Instance.LoadSceneAdditive("FailScene");
        }

        public void PauseInput(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;
            
            Pause();
        }
        
        public void Pause()
        {
            if (IsGameOver || IsPlayerWin)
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

        public void CalculateScore()
        {
            int score = 0;
            
            if (heistItems.FirstOrDefault(i => i.holdItem == null) != null)
                score = 1;
            else if (heistItems.FirstOrDefault(i => !i.CheckItem()) != null)
                score = 2;
            else
                score = 3;

            heistScore = score;
            GameManager.Instance.CurrentLevelScore = score;
        }
    }

    public enum HeistMode
    {
        Steal, 
        Escape, 
    }
}