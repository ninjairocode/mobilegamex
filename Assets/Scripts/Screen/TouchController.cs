using UnityEngine;
using UnityEngine.EventSystems;

namespace Screen
{
    
    public class TouchController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Referências")]
        public GameObject playerContainer;  
        public float sensitivity = 0.01f;   
        public float minX = -2f;            
        public float maxX = 2f;              

        private Vector2 pastPosition;
        private bool isDragging = false;

        
        public void OnPointerDown(PointerEventData eventData)
        {
            pastPosition = eventData.position;
            isDragging = true;
        }

        
        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging || playerContainer == null) return;

            Vector2 currentPosition = eventData.position;
            float deltaX = currentPosition.x - pastPosition.x;

            Move(deltaX);

            pastPosition = currentPosition;
        }

        
        public void OnPointerUp(PointerEventData eventData)
        {
            isDragging = false;
        }

        private void Move(float deltaX)
        {
            Vector3 pos = playerContainer.transform.position;
            pos.x += deltaX * sensitivity;

            
            pos.x = Mathf.Clamp(pos.x, minX, maxX);

            playerContainer.transform.position = pos;
        }
    }
}