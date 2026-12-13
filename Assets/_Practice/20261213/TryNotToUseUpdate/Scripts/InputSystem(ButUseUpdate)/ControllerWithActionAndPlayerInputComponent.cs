using UnityEngine;
using UnityEngine.InputSystem;

namespace Hatakoo.Practice.TryNotToUseUpdate
{
    public class ControllerWithActionAndPlayerInputComponent : MonoBehaviour
    {
        /// <summary>
        /// アクションとPlayerInputコンポーネントを一緒に使用する
        /// </summary>
        private float speed = 10f;
        private Vector2 moveInput = Vector2.zero;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            var move = new Vector3(moveInput.x, 0f, moveInput.y) * speed * Time.deltaTime;
            transform.Translate(move);
        }
        public void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if(context.performed) Debug.Log("Jumping");
        }
    }
}
