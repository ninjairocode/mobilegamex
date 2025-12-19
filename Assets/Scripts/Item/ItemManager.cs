using System;
using EBAC.Core.Singleton;
using UnityEngine;

namespace Item
{
    public class ItemManager : Singleton<ItemManager>
    {
        [Header("UI")]
        [SerializeField] private TMPro.TextMeshProUGUI countCoins;

        [Header("Coin template")]
      
        [SerializeField] private SoCoin coinDataTemplate;

        private int _coins = 0;

        public event Action<int> OnCoinsChanged;

        private const string PlayerPrefsKey = "Player_TotalCoins";

        private void Awake()
        {
            
            _coins = 0;
            UpdateUI();
        }

       
        public void ResetForNewLevel()
        {
            _coins = 0;
            OnCoinsChanged?.Invoke(_coins);
            UpdateUI();
            Debug.Log("ItemManager: ResetForNewLevel chamado, coins = 0");
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;
            _coins += amount;
            OnCoinsChanged?.Invoke(_coins);
            UpdateUI();
            Debug.Log($"ItemManager: AddCoins +{amount} => total {_coins}");
        }

        public void AddCoins(SoCoin coin)
        {
            if (coin == null)
            {
                Debug.LogWarning("ItemManager.AddCoins recebeu SoCoin null.");
                return;
            }
            AddCoins(coin.coins);
        }

        public int GetCoins() => _coins;

        private void UpdateUI()
        {
            if (countCoins != null)
                countCoins.text = _coins.ToString();
        }

        #region Optional Persistence
        public void SaveTotalToPrefs()
        {
            PlayerPrefs.SetInt(PlayerPrefsKey, _coins);
            PlayerPrefs.Save();
        }

        public void LoadTotalFromPrefs()
        {
            if (PlayerPrefs.HasKey(PlayerPrefsKey))
            {
                _coins = PlayerPrefs.GetInt(PlayerPrefsKey, 0);
                OnCoinsChanged?.Invoke(_coins);
                UpdateUI();
            }
        }
        #endregion
    }
}