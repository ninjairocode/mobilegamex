using UnityEngine;

namespace Screen
{
    public class LerpHelper : MonoBehaviour
    {
    
        public Transform target;

        public float lerpSpeed = 1f;
        
       
        
        void Update()
        {
            transform.position = Vector3.Lerp(transform.position, target.position, lerpSpeed * Time.deltaTime);    
        }
    }
}
