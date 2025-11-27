using Player;
using UnityEngine;
using DG.Tweening;




namespace PowerUp
{
    public class PowerUpHeight : PowerUpBase
    {
        [Header("Power Up Height")]
        public float amountHeight = 2;
        public float animationDuration = .1f;
        public DG.Tweening.Ease ease = DG.Tweening.Ease.OutBack;
        protected override void StartPowerUp()
        {
            base.StartPowerUp();
            PlayerController.Instance.ChangeHeight(amountHeight, duration, animationDuration, ease);
            PlayerController.Instance.SetPowerUpText("Voando");
        }

        protected override void EndPowerUp()
        {
            base.EndPowerUp();
            PlayerController.Instance.ResetHeight(animationDuration);
            PlayerController.Instance.SetPowerUpText("");
        }

    }
}
