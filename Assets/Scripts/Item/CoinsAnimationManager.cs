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
        private readonly Dictionary<ItemCollectibleCoin, float> phases = new Dictionary<ItemCollectibleCoin, float>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            coins.Clear();
            basePositions.Clear();
            phases.Clear();
        }

        private void Update()
        {
            float t = Time.time;

            for (int i = coins.Count - 1; i >= 0; i--)
            {
                var coin = coins[i];
                if (coin == null)
                {
                    coins.RemoveAt(i);
                    continue;
                }

                if (coin.collect)
                {
                    UnregisterCoin(coin);
                    continue;
                }

                Transform ct = coin.transform;

                if (!basePositions.TryGetValue(coin, out Vector3 basePos))
                {
                    basePos = ct.position;
                    basePositions[coin] = basePos;
                }

                if (!phases.TryGetValue(coin, out float phase))
                {
                    phase = (coin.GetInstanceID() % 1000) * 0.1f;
                    phases[coin] = phase;
                }

                float bob = Mathf.Sin(t * bobFrequency + phase) * bobAmplitude;
                ct.position = new Vector3(basePos.x, basePos.y + bob, basePos.z);
                ct.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            }
        }

        public void RegisterCoin(ItemCollectibleCoin coin)
        {
            if (coin == null) return;

            if (!coins.Contains(coin))
                coins.Add(coin);

            basePositions[coin] = coin.transform.position;
            phases[coin] = (coin.GetInstanceID() % 1000) * 0.1f;
        }

        public void UnregisterCoin(ItemCollectibleCoin coin)
        {
            if (coin == null) return;
            coins.Remove(coin);
            basePositions.Remove(coin);
            phases.Remove(coin);
        }

        public void HideItem(ItemCollectibleCoin coin)
        {
            if (coin == null) return;
            UnregisterCoin(coin);
            coin.gameObject.SetActive(false);
        }

        public void ResetForNewLevel()
        {
            coins.Clear();
            basePositions.Clear();
            phases.Clear();
        }
    }
}