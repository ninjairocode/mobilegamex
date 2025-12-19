// using System.Collections;
// using DG.Tweening;
// using UnityEngine;
// using EBAC.Core.Singleton;
// using TMPro;
// using Utils;
//
// namespace Player
// {
//     public class PlayerController : Singleton<PlayerController>
//     {
//         public float speed = 1f;
//         public float lerpSpeed = 1f;
//         public string tagToCheck = "Enemy";
//         public string tagToCheckEndLine = "EndLine";
//         public string tagToCheckWall = "Wall";
//         public GameObject endScreen;
//         public GameObject startScreen;
//         public bool invencible = false;
//
//         public TextMeshPro uiTextPowerUp;
//         public GameObject coinCollector;
//         public bool coinMagnetActive = false;
//
//         public AnimatorManager.AnimatorManager animatorManager;
//         public Transform endLine;
//         public ParticleSystem vfxDeath;
//         public AudioSource gameMusic;
//         public AudioSource runSound;
//         public AudioSource deathSound;
//         
//         [SerializeField] BounceHelper _bounceHelper;
//       
//         private bool _canRun;
//         private float _currentSpeed;
//         private Vector3 _startPosition;
//         private float _baseSpeedAnimation = 7;
//   
//
//         private void Awake()
//         {
//             Instance = this;
//         }
//
//         private void Start()
//         {
//             _startPosition = transform.position;
//             ResetSpeed();
//         }
//
//         public void Bounce()
//         {
//             if (_bounceHelper != null)
//                 _bounceHelper.Bounce();
//         }
//
//         void Update()
//         {
//             if (!_canRun || endLine == null) return;
//             
//             Vector3 targetOnPlane = new Vector3(endLine.position.x, transform.position.y, endLine.position.z);
//             
//             Vector3 direction = (targetOnPlane - transform.position);
//             Vector3 flatDir = new Vector3(direction.x, 0f, direction.z);
//
//             if (flatDir.sqrMagnitude < 0.0001f) return;
//
//             Vector3 moveDir = flatDir.normalized;
//             
//             transform.position += moveDir * _currentSpeed * Time.deltaTime;
//
//             Quaternion lookRotation = Quaternion.LookRotation(moveDir);
//             transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, lerpSpeed * Time.deltaTime);
//         }
//
//         private void OnCollisionEnter(Collision collision)
//         {
//             if (collision.transform.tag == tagToCheckWall)
//             {
//                 Debug.Log("OnCollisionEnter");
//                 SideWall();
//             }
//             
//             if (collision.transform.tag == tagToCheck && !invencible)
//             {
//                 MoveBack();
//                 
//                 EndGame(AnimatorManager.AnimatorManager.AnimationType.DEAD, true);
//             }
//         }
//
//         private void OnTriggerEnter(Collider other)
//         {
//             if (other.CompareTag(tagToCheckEndLine))
//             {
//                 if (!invencible)
//                 {
//                     
//                     EndGame(AnimatorManager.AnimatorManager.AnimationType.IDLE, false);
//                 }
//             }
//         }
//
//         private void MoveBack()
//         {
//             transform.DOMoveZ(-1f, .3f).SetRelative();
//         }
//         
//         private void SideWall()
//         {
//             // implementar comportamento lateral se necessário
//         }
//
//        
//         private void EndGame(AnimatorManager.AnimatorManager.AnimationType animationType = AnimatorManager.AnimatorManager.AnimationType.IDLE, bool playDeathVfx = true)
//         {
//             _canRun = false;
//             endScreen.SetActive(true);
//             animatorManager.Play(animationType);
//
//             
//             runSound?.Stop();
//
//             if (playDeathVfx)
//             {
//                 deathSound?.Play();
//                 vfxDeath?.Play();
//             }
//         }
//
//         public void StartToRun()
//         {
//             if (endLine == null)
//             {
//                 Debug.Log("StartToRun chamado antes do endLine estar pronto. Aguardando...");
//                 StartCoroutine(WaitAndStart());
//                 return;
//             }
//
//             _canRun = true;
//             startScreen.SetActive(false);
//             animatorManager.Play(AnimatorManager.AnimatorManager.AnimationType.RUN, _currentSpeed / _baseSpeedAnimation);
//             runSound?.Play();
//             gameMusic?.Play();
//         }
//
//         #region Powerups
//
//         public void SetPowerUpText(string s)
//         {
//             uiTextPowerUp.text = s;
//         }
//
//         public void PowerUpSpeedUp(float f)
//         {
//             _currentSpeed = f;
//         }
//
//         public void ResetSpeed()
//         {
//             _currentSpeed = speed;
//         }
//
//         public void SetInvencible(bool b = true)
//         {
//             invencible = b;
//         }
//         
//         public void ChangeHeight(float amount, float duration, float animationDuration, Ease ease)
//         {
//             Sequence seq = DOTween.Sequence();
//             seq.Append(transform.DOMoveY(_startPosition.y + amount, animationDuration).SetEase(ease));
//             seq.AppendInterval(duration);
//             seq.Append(transform.DOMoveY(_startPosition.y, animationDuration).SetEase(ease));
//         }
//
//         public void ResetHeight(float animationDuration)
//         {
//             transform.DOMoveY(_startPosition.y, animationDuration);
//         }
//
//         public void ChangeCoinCollectorSize(float amount)
//         {
//             if (coinCollector != null)
//             {
//                 coinCollector.transform.localScale = Vector3.one * amount;
//             }
//         }
//
//         #endregion
//         
//         private IEnumerator WaitAndStart()
//         {
//             float timeout = 2f;
//             float t = 0f;
//             while (endLine == null && t < timeout)
//             {
//                 t += Time.deltaTime;
//                 yield return null;
//             }
//
//             if (endLine == null)
//             {
//                 Debug.LogWarning("WaitAndStart: endLine ainda null após timeout.");
//                 yield break;
//             }
//
//             StartToRun();
//         }
//     }
// }

using System.Collections;
using DG.Tweening;
using UnityEngine;
using EBAC.Core.Singleton;
using TMPro;
using Utils;

namespace Player
{
    public class PlayerController : Singleton<PlayerController>
    {
        public float speed = 1f;
        public float lerpSpeed = 1f;
        public string tagToCheck = "Enemy";
        public string tagToCheckEndLine = "EndLine";
        public string tagToCheckWall = "Wall";
        public GameObject endScreen;
        public GameObject startScreen;
        public bool invencible = false;

        [Header("End line behavior")]
        [Tooltip("Se true, o jogador finaliza o nível mesmo estando invencível.")]
        public bool finishWhileInvincible = true;

        public TextMeshPro uiTextPowerUp;
        public GameObject coinCollector;
        public bool coinMagnetActive = false;

        public AnimatorManager.AnimatorManager animatorManager;
        public Transform endLine;
        public ParticleSystem vfxDeath;
        public AudioSource gameMusic;
        public AudioSource runSound;
        public AudioSource deathSound;
        
        [SerializeField] BounceHelper _bounceHelper;
      
        private bool _canRun;
        private float _currentSpeed;
        private Vector3 _startPosition;
        private float _baseSpeedAnimation = 7;
  

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            _startPosition = transform.position;
            ResetSpeed();
        }

        public void Bounce()
        {
            if (_bounceHelper != null)
                _bounceHelper.Bounce();
        }

        void Update()
        {
            if (!_canRun || endLine == null) return;
            
            Vector3 targetOnPlane = new Vector3(endLine.position.x, transform.position.y, endLine.position.z);
            
            Vector3 direction = (targetOnPlane - transform.position);
            Vector3 flatDir = new Vector3(direction.x, 0f, direction.z);

            if (flatDir.sqrMagnitude < 0.0001f) return;

            Vector3 moveDir = flatDir.normalized;
            
            transform.position += moveDir * _currentSpeed * Time.deltaTime;

            Quaternion lookRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, lerpSpeed * Time.deltaTime);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.transform.tag == tagToCheckWall)
            {
                Debug.Log("OnCollisionEnter");
                SideWall();
            }
            
            if (collision.transform.tag == tagToCheck && !invencible)
            {
                MoveBack();
                
                EndGame(AnimatorManager.AnimatorManager.AnimationType.DEAD, true);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag(tagToCheckEndLine)) return;

            
            if (finishWhileInvincible)
            {
                EndGame(AnimatorManager.AnimatorManager.AnimationType.IDLE, false);
            }
            else
            {
                if (!invencible)
                    EndGame(AnimatorManager.AnimatorManager.AnimationType.IDLE, false);
            }
        }

        private void MoveBack()
        {
            transform.DOMoveZ(-1f, .3f).SetRelative();
        }
        
        private void SideWall()
        {
            // implementar comportamento lateral se necessário
        }

        private void EndGame(AnimatorManager.AnimatorManager.AnimationType animationType = AnimatorManager.AnimatorManager.AnimationType.IDLE, bool playDeathVfx = true)
        {
            _canRun = false;
            if (endScreen != null) endScreen.SetActive(true);
            animatorManager?.Play(animationType);

            runSound?.Stop();

            if (playDeathVfx)
            {
                deathSound?.Play();
                vfxDeath?.Play();
            }
        }

        public void StartToRun()
        {
            if (endLine == null)
            {
                Debug.Log("StartToRun chamado antes do endLine estar pronto. Aguardando...");
                StartCoroutine(WaitAndStart());
                return;
            }

            _canRun = true;
            if (startScreen != null) startScreen.SetActive(false);
            animatorManager?.Play(AnimatorManager.AnimatorManager.AnimationType.RUN, _currentSpeed / _baseSpeedAnimation);
            runSound?.Play();
            gameMusic?.Play();
        }

        #region Powerups

        public void SetPowerUpText(string s)
        {
            uiTextPowerUp.text = s;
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
            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOMoveY(_startPosition.y + amount, animationDuration).SetEase(ease));
            seq.AppendInterval(duration);
            seq.Append(transform.DOMoveY(_startPosition.y, animationDuration).SetEase(ease));
        }

        public void ResetHeight(float animationDuration)
        {
            transform.DOMoveY(_startPosition.y, animationDuration);
        }

        public void ChangeCoinCollectorSize(float amount)
        {
            if (coinCollector != null)
            {
                coinCollector.transform.localScale = Vector3.one * amount;
            }
        }

        #endregion
        
        private IEnumerator WaitAndStart()
        {
            float timeout = 2f;
            float t = 0f;
            while (endLine == null && t < timeout)
            {
                t += Time.deltaTime;
                yield return null;
            }

            if (endLine == null)
            {
                Debug.LogWarning("WaitAndStart: endLine ainda null após timeout.");
                yield break;
            }

            StartToRun();
        }
    }
}

