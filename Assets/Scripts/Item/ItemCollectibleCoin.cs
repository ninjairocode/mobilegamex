using Player;
using UnityEngine;
using DG.Tweening;

namespace Item
{
    public class ItemCollectibleCoin : ItemCollectibleBase
    {
        public SoCoin coinData;
        public Collider collider;

        [Header("Magnet settings")]
        public float magnetRadius = 5f;
        public float moveDuration = 0.35f; 
        public float minDistance = 0.5f;

        public bool collect = false;
        private bool movingToPlayer = false;

        private void Start()
        {
            CoinsAnimationManager.Instance.RegisterCoin(this);
        }

        protected override void OnCollect()
        {
            base.OnCollect();
            collect = true;
            if (collider != null) collider.enabled = false;

            if (coinData != null)
                ItemManager.Instance.AddCoins(coinData);
            else
                Debug.LogWarning("CoinData faltando");

            if (!movingToPlayer)
                StartTweenToPlayer();
        }

        private void StartTweenToPlayer()
        {
            movingToPlayer = true;
            CoinsAnimationManager.Instance.UnregisterCoin(this);

            var target = PlayerController.Instance.transform;
           
            Vector3 targetPos = target.position;

            transform.DOMove(targetPos, moveDuration)
                     .SetEase(Ease.InQuad)
                     .OnComplete(() =>
                     {
                         CoinsAnimationManager.Instance.HideItens(this);
                         Destroy(gameObject);
                     });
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
    }
}