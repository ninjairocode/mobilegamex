using System;
using DG.Tweening;
using UnityEngine;

namespace Utils
{
    public class BounceHelper : MonoBehaviour
    {
        [Header("BOUNCE-ANIMATION")] 
        public float scaleDuration = .2f;
        public float scaleBounce = 1.2f;
        public Ease ease = Ease.OutBack;
        
        [Header("PLAYERBOUNCE-ANIMATION")] 
        public float playerScaleDuration = .2f;
        public float playerScaleBounce = 1.2f;
        public Ease ease2 = Ease.OutBack;
        
        public GameObject playerBounce;

        private void Start()
        {
            if (playerBounce != null)
            {
                PlayerBounce();
            }
        }

        public void Bounce()
        {
            transform.DOScale(scaleBounce, scaleDuration).SetEase(ease).SetLoops(2, LoopType.Yoyo).OnComplete(() =>
            {
                transform.localScale = Vector3.one;
            });

        }

        public void PlayerBounce()
        {
            
            transform.localScale = Vector3.zero;

            
            transform.DOScale(Vector3.one * playerScaleBounce, playerScaleDuration)
                .SetEase(ease2);
        }

    }
}
