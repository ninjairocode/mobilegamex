using Item;
using Player;
using UnityEngine;

namespace PowerUp
{
    public class PowerUpBase : ItemCollectibleBase
    {
        [Header("PowerUp")]
        public float duration;

        protected override void OnCollect()
        {
            base.OnCollect();
            StartPowerUp();
            PlayerController.Instance.Bounce();
            
        }

        protected virtual void StartPowerUp()
        {
            Debug.Log("Starting PowerUp");
            Invoke(nameof(EndPowerUp), duration);
        }

        protected virtual void EndPowerUp()
        {
            Debug.Log("Ending PowerUp");
        }
    }
}
