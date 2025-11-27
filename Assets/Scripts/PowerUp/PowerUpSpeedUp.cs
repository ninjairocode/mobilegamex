using Player;
using UnityEngine;

namespace PowerUp
{
    public class PowerUpSpeedUp : PowerUpBase
    {
        [Header("SpeedUp")] 
        public float amountToSpeed;

        protected override void StartPowerUp()
        {
            base.StartPowerUp();
            PlayerController.Instance.PowerUpSpeedUp(amountToSpeed);
            PlayerController.Instance.SetPowerUpText("SpeedUp");
        }

        protected override void EndPowerUp()
        {
            base.EndPowerUp();
            PlayerController.Instance.ResetSpeed();
            PlayerController.Instance.SetPowerUpText("");
        }        
    }
}
