using System;
using EBAC.Core.Singleton;
using UnityEngine;

namespace Item
{
    public class ItemManager : Singleton<ItemManager>
    {
        public TMPro.TextMeshProUGUI countCoins;
        
        
        //public int coins;

        public SoCoin coinData;

        
        private void Start()
        {
            Reset();
        }

        private void Reset()
        {
            coinData.coins = 0;
            if (countCoins != null)
            {
                countCoins.text = coinData.coins.ToString();
            }
            
        }

        public void AddCoins(SoCoin coin)
        {
            coinData.coins += coin.coins;

            if (countCoins != null)
            {
                countCoins.text = coinData.coins.ToString();
            }
        }
    }
}
