using Player;
using UnityEngine;
using DG.Tweening;

namespace Item
{
    public class ItemCollectibleCoin : ItemCollectibleBase
    {
        public SoCoin coinData;
        [SerializeField] private Collider coinCollider;

        [Header("Magnet settings")]
        public float magnetRadius = 5f;
        public float moveDuration = 0.35f;
        public float minDistance = 0.5f;

        [HideInInspector] public bool collect = false;
        private bool movingToPlayer = false;
        private Tween followTween;

        private void OnEnable()
        {
            ResetState();
            if (CoinsAnimationManager.Instance != null)
                CoinsAnimationManager.Instance.RegisterCoin(this);
            Debug.Log($"ItemCollectibleCoin OnEnable {name}");
        }

        private void OnDisable()
        {
            if (CoinsAnimationManager.Instance != null)
                CoinsAnimationManager.Instance.UnregisterCoin(this);

            followTween?.Kill();
            followTween = null;
        }

        private void OnDestroy()
        {
            if (CoinsAnimationManager.Instance != null)
                CoinsAnimationManager.Instance.UnregisterCoin(this);

            followTween?.Kill();
            followTween = null;
        }

        protected override void OnCollect()
        {
            base.OnCollect();

            collect = true;
            if (coinCollider != null) coinCollider.enabled = false;

            if (coinData != null)
            {
                if (ItemManager.Instance != null)
                    ItemManager.Instance.AddCoins(coinData);
                else
                    Debug.LogWarning("ItemManager.Instance é null ao adicionar moedas.");
            }
            else
            {
                Debug.LogWarning("CoinData faltando");
            }

            if (!movingToPlayer)
                StartTweenToPlayer();

            if (PlayerController.Instance != null)
                PlayerController.Instance.Bounce();
        }

        private void StartTweenToPlayer()
        {
            if (PlayerController.Instance == null)
            {
                Debug.LogWarning("PlayerController.Instance é null. Não é possível mover a moeda.");
                return;
            }

            movingToPlayer = true;

            if (CoinsAnimationManager.Instance != null)
                CoinsAnimationManager.Instance.UnregisterCoin(this);

            Transform playerT = PlayerController.Instance.transform;

            followTween?.Kill();

            float progress = 0f;
            followTween = DOTween.To(() => progress, x => progress = x, 1f, moveDuration)
                .SetEase(Ease.InQuad)
                .SetLink(gameObject)
                .OnUpdate(() =>
                {
                    if (playerT == null) return;

                    Vector3 dir = (playerT.position - transform.position);
                    float dist = dir.magnitude;
                    if (dist > 0f)
                    {
                        float speed = Mathf.Max(dist / (moveDuration * 0.5f), 2f);
                        transform.position = Vector3.MoveTowards(transform.position, playerT.position, speed * Time.deltaTime);
                    }

                    if (Vector3.Distance(transform.position, playerT.position) <= minDistance)
                    {
                        followTween.Kill(false);
                        CompleteCollect();
                    }
                })
                .OnComplete(() =>
                {
                    CompleteCollect();
                });
        }

        private void CompleteCollect()
        {
            if (CoinsAnimationManager.Instance != null)
                CoinsAnimationManager.Instance.HideItem(this);

            if (gameObject != null)
                Destroy(gameObject);
        }

        protected override void Collect()
        {
            OnCollect();
        }

        private void Update()
        {
            if (PlayerController.Instance == null) return;
            if (collect || movingToPlayer) return;

            float distance = Vector3.Distance(transform.position, PlayerController.Instance.transform.position);

            if (PlayerController.Instance.coinMagnetActive && distance < magnetRadius)
            {
                Collect();
            }
        }

        public void ResetState()
        {
            collect = false;
            movingToPlayer = false;
            if (coinCollider != null) coinCollider.enabled = true;
            followTween?.Kill();
            followTween = null;
            gameObject.SetActive(true);
            
            var rend = GetComponentInChildren<Renderer>(true);
            if (rend != null) rend.SetPropertyBlock(null);

        }
    }
}