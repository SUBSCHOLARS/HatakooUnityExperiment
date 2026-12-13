using UnityEngine;
using UnityEngine.InputSystem;

namespace Hatakoo.Practice.TryNotToUseUpdate
{
    public class ControllerWithAction : MonoBehaviour
    {
        /// <summary>
        /// コードからアクションにアクセスする
        /// </summary>
        private float speed = 10f;
        private InputAction moveAction;
        private InputAction jumpAction;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // MoveとJumpのリファレンスを探す
            moveAction = InputSystem.actions.FindAction("Move");
            jumpAction = InputSystem.actions.FindAction("Jump");
        }

        // Update is called once per frame
        void Update()
        {
            // 移動処理
            var moveValue = moveAction.ReadValue<Vector2>();
            var move = new Vector3(moveValue.x, 0f, moveValue.y) * speed * Time.deltaTime;
            transform.Translate(move);

            // ジャンプ処理
            if(jumpAction.IsPressed())
            {
                Debug.Log("Jumping");
            }
        }
    }
}