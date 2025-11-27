using DG.Tweening;
using UnityEngine;
using UnityEngine.PlayerLoop;
using EBAC.Core.Singleton;
using TMPro;


namespace Player
{
    public class PlayerController : Singleton<PlayerController>
    {

        public float speed = 1f;
        public Transform target;
        public float lerpSpeed = 1f;
        public string tagToCheck = "Enemy";
        public string tagToCheckEndLine = "EndLine";
        public GameObject endScreen;
        public GameObject startScreen;
        public bool invencible = false;

        public TextMeshPro uiTextPowerUp;
        public GameObject coinCollector;
        public bool coinMagnetActive = false;
        
        
        private bool _canRun;
        private Vector3 _pos;
        private float _currentSpeed;
        private Vector3 _startPosition;
        
        private void Awake()
        {
            Instance = this;
        }



        private void Start()
        {
            _startPosition = transform.position;
            ResetSpeed();
        }
        
       

        
        void Update()
        {
            if (!_canRun) return;
            
            
            _pos = target.position;
            _pos.y = transform.position.y;
            _pos.z = transform.position.z;
            
            transform.position = Vector3.Lerp(transform.position, _pos, lerpSpeed * Time.deltaTime); 
            transform.Translate(transform.forward  * _currentSpeed * Time.deltaTime);
        
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.transform.tag == tagToCheck)
            {
                if(!invencible) EndGame();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.transform.tag == tagToCheckEndLine)
            {
                if(!invencible) EndGame();
            }
        }

        private void EndGame()
        {
            _canRun = false;
            endScreen.SetActive(true);
        }
        
        public void StartToRun()
        {
            _canRun = true;
            startScreen.SetActive(false);
        }

        #region Powerups

        public void SetPowerUpText(string s)
        {
            uiTextPowerUp.text =s;
        }

        public void PowerUpSpeedUp(float f)
        {
            _currentSpeed = f;
        }

        public void ResetSpeed()
        {
            _currentSpeed = speed;
        }

        public void SetInvencible(bool b = true)
        {
            invencible = b;
        }

        public void ChangeHeight(float amount, float duration, float animationDuration, Ease ease)
        {
            // var p = transform.position;
            // p.y = _startPosition.y + amount;
            // transform.position = p;
            
            transform.DOMoveY(_startPosition.y + amount, animationDuration).SetEase(ease);
            Invoke(nameof(ResetHeight), duration);
        }

        public void ResetHeight(float animationDuration)
        {
            // var p = transform.position;
            // p.y = _startPosition.y;
            // transform.position = p;
            transform.DOMoveY(_startPosition.y, animationDuration);
        }

        public void ChangeCoinCollectorSize(float amount)
        {
            coinCollector.transform.localScale = Vector3.one * amount;
        }

        #endregion
    }
}
