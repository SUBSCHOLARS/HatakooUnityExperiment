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
        private Vector3 moveVector;
        private Rigidbody rb;
        private bool isDash;
        public bool IsDash => isDash;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            rb = GetComponent<Rigidbody>();
            moveVector = new Vector3(-1, 0, 0);
        }

        // Update is called once per frame
        void Update()
        {
            var rawMove = new Vector3(-moveInput.y, 0, moveInput.x);
            var move = rawMove  * speed * Time.deltaTime;
            transform.Translate(move);
            // 以前はspeedやTime.deltaTimeなどの余計なものをかけたままmoveを入れていたが、瞬間的に力を加えるときに使う数値にTime.deltaTimeを入れると結果が変わってしまう
            if(rawMove != Vector3.zero)
            {
                moveVector = rawMove;
            }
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
                // Impulseは一瞬だけ力を加えるのでTime.deltaTimeはいらない
                rb.AddForce(moveVector * dashPower, ForceMode.Impulse);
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
