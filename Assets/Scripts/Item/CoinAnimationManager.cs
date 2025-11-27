using System.Collections.Generic;
using UnityEngine;

namespace Item
{
    public class CoinsAnimationManager : MonoBehaviour
    {
        public static CoinsAnimationManager Instance { get; private set; }

        [Header("Idle animation")]
        public float bobAmplitude = 0.15f;
        public float bobFrequency = 1.5f;
        public float rotateSpeed = 45f;

        private readonly List<ItemCollectibleCoin> coins = new List<ItemCollectibleCoin>();
        private readonly Dictionary<ItemCollectibleCoin, Vector3> basePositions = new Dictionary<ItemCollectibleCoin, Vector3>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            float t = Time.time;
            for (int i = 0; i < coins.Count; i++)
            {
                var coin = coins[i];
                if (coin == null || coin.collect) continue;

                if (!basePositions.ContainsKey(coin))
                    basePositions[coin] = coin.transform.position;

                Vector3 basePos = basePositions[coin];

                float bob = Mathf.Sin(t * bobFrequency + i) * bobAmplitude;
                coin.transform.position = new Vector3(basePos.x, basePos.y + bob, basePos.z);
                coin.transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            }
        }

        public void RegisterCoin(ItemCollectibleCoin coin)
        {
            if (coin == null || coins.Contains(coin)) return;
            coins.Add(coin);
            basePositions[coin] = coin.transform.position;
        }

        public void UnregisterCoin(ItemCollectibleCoin coin)
        {
            if (coin == null) return;
            coins.Remove(coin);
            basePositions.Remove(coin);
        }

        
        public void HideItens(ItemCollectibleCoin coin)
        {
            if (coin == null) return;
            UnregisterCoin(coin);
            
        }
    }
}