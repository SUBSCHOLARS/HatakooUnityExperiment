using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hatakoo.Practice.ThreePhaseAttackUniTask
{
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField]
        private int waitSeconds;
        [SerializeField]
        private GameObject attackObject;
        [SerializeField]
        private float speed;
        private Renderer _playerRender;
        private AttackState _cuurentAttackState;
        private Vector2 _moveInput = Vector2.zero;
        private CancellationTokenSource _cts;
        private bool isAttacking = false;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _playerRender = GetComponent<Renderer>();
            _cuurentAttackState = AttackState.Idle;
            /// Startでnew CncellationTokenSourceは非推奨。そもそもCancellationTokenSourceは再利用できない使い捨て。
            // _cts = new CancellationTokenSource();
            attackObject.SetActive(false);
        }

        // Update is called once per frame
        void Update()
        {
            var move = new Vector3(_moveInput.x, 0f, _moveInput.y) * speed * Time.deltaTime;
            var currentAttackState = _cuurentAttackState;
            if(currentAttackState == AttackState.Idle) transform.Translate(move);
        }
        public void OnMove(InputAction.CallbackContext context)
        {
            _moveInput = context.ReadValue<Vector2>();
        }
        public async void AttackAsync(InputAction.CallbackContext context)
        {
            if(!context.performed) return;

            if(isAttacking) return;

            isAttacking = true;
            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            await ChangePlayerStateAndWaitAsync(Color.yellow, AttackState.Prepare, token);

            await ChangePlayerStateAndWaitAsync(Color.red, AttackState.Detect, token);
            
            await ChangePlayerStateAndWaitAsync(Color.gray, AttackState.Stiff, token);

            ChangePlayerStateAndWaitAsync(Color.white, AttackState.Idle, token).Forget();
            CancelAndDispose();
            isAttacking = false;
        }
        public async UniTask ChangePlayerStateAndWaitAsync(Color color, AttackState attackState, CancellationToken token)
        {
            if(token.IsCancellationRequested) return;
            ChangeColor(color);
            _cuurentAttackState = attackState;
            Debug.Log($"Phase: {attackState}");
            attackObject.SetActive(attackState == AttackState.Detect);
            
            await UniTask.Delay(waitSeconds * 1000, cancellationToken: token).SuppressCancellationThrow();
        }
        public void OnCancel(InputAction.CallbackContext context)
        {
            if(!context.performed) return;
            if(_cts == null) return;
            var canceledToken = _cts.Token;
            CancelAndDispose();
            CancelIndication(canceledToken);
        }
        public void Destroy(InputAction.CallbackContext context)
        {
            if(!context.performed) return;
            CancelAndDispose();
            Destroy(this.gameObject);
        }
        public void CancelIndication(CancellationToken canceledToken)
        {
            ChangeColor(Color.white);
            _cuurentAttackState = AttackState.Idle;
            Debug.Log($"Phase: {_cuurentAttackState} (Canceled)");
            attackObject.SetActive(_cuurentAttackState == AttackState.Detect);
        }
        public void ChangeColor(Color color)
        {
            _playerRender.material.color = color;
        }
        public void CancelAndDispose()
        {
            _cts?.Cancel(); // 処理をキャンセル
            _cts?.Dispose(); // メモリ解法
            _cts = null; // 参照をクリア
        }

        void OnDestroy()
        {
            CancelAndDispose();
        }
    }
    public enum AttackState
    {
        Idle,
        Prepare,
        Detect,
        Stiff
    }
}
