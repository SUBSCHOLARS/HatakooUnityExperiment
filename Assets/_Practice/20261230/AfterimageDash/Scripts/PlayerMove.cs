using UnityEngine;
using UnityEngine.InputSystem;

namespace Hatakoo.Practice.AfterimageDash
{
    public class PlayerMove : MonoBehaviour
    {
        [SerializeField]
        private float speed;
        [SerializeField]
        private float dashPower;
        private Vector2 moveInput;
        private Rigidbody rb;
        private bool isDash;
        public bool IsDash => isDash;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            rb = GetComponent<Rigidbody>();
        }

        // Update is called once per frame
        void Update()
        {
            var move = new Vector3(-moveInput.y, 0, moveInput.x) * speed * Time.deltaTime;
            transform.Translate(move);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>();
        }
        public void OnDash(InputAction.CallbackContext context)
        {
            if(context.performed)
            {
                isDash = true;
                var move = new Vector3(-moveInput.y, 0, moveInput.x);
                // Impulseは一瞬だけ力を加えるのでTime.deltaTimeはいらない
                rb.AddForce(move * dashPower, ForceMode.Impulse);
                Debug.Log("Dash: Start");
            }
        }
        public void SetIsDash(bool isDash)
        {
            this.isDash = isDash;
            Debug.Log("Dash: End");
        }
    }
}
