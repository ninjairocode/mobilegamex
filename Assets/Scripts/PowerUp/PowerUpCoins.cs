using Player;
using UnityEngine;

namespace PowerUp
{
    public class PowerUpCoins : PowerUpBase
    {
        [Header("Coin Collector")] 
        public float sizeAmount = 7;

        protected override void StartPowerUp()
        {
            base.StartPowerUp();
            PlayerController.Instance.coinMagnetActive = true;
            PlayerController.Instance.ChangeCoinCollectorSize(sizeAmount);
            PlayerController.Instance.SetPowerUpText("Coletando");
        }


        protected override void EndPowerUp()
        {
            base.EndPowerUp();
            PlayerController.Instance.coinMagnetActive = false;
            PlayerController.Instance.ChangeCoinCollectorSize(1);
            PlayerController.Instance.SetPowerUpText("");
        }

    }

}
