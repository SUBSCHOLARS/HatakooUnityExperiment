using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Hatakoo.Practice.ThreePhaseAttack
{
    public class PlayerAction : MonoBehaviour
    {
        private float _speed = 10f;
        private Vector2 _moveInput = Vector2.zero;

        [SerializeField]
        private float _attackPhaseInterval = 0f;
        [SerializeField]
        private Material[] materials;
        [SerializeField]
        private GameObject attackDetectCollision;

        private YieldInstruction _yieldInstruction;
        private AttackPhase _attackPhase;
        private Renderer _playerRenderer;
        private Coroutine _currentCoroutine;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _yieldInstruction = new WaitForSeconds(_attackPhaseInterval);
            _attackPhase = AttackPhase.Idle;
            _playerRenderer = GetComponent<Renderer>();
            attackDetectCollision.SetActive(false);
        }

        // Update is called once per frame
        void Update()
        {
            var move = new Vector3(_moveInput.x, 0f, _moveInput.y) * _speed * Time.deltaTime;
            transform.Translate(move);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            var currentAttackPhase = _attackPhase;
            _moveInput = Vector2.zero;
            if(currentAttackPhase == AttackPhase.Idle) _moveInput = context.ReadValue<Vector2>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if(_currentCoroutine != null) return;
            var currentAttackPhase = _attackPhase;
            if (context.performed)
            {
                _currentCoroutine =StartCoroutine(AttackPhaseRoutine(currentAttackPhase));
            }
        }
        public IEnumerator AttackPhaseRoutine(AttackPhase currentAttackPhase)
        {
            try
            {
                switch(currentAttackPhase)
                {
                    case AttackPhase.Idle:
                        _attackPhase = AttackPhase.Prepare;
                        attackDetectCollision.SetActive(false);
                        _playerRenderer.material = materials[(int)_attackPhase];
                        yield return _yieldInstruction;
                        break;
                    case AttackPhase.Prepare:
                        _attackPhase = AttackPhase.Detect;
                        attackDetectCollision.SetActive(true);
                        _playerRenderer.material = materials[(int)_attackPhase];
                        yield return _yieldInstruction;
                        break;
                    case AttackPhase.Detect:
                        _attackPhase = AttackPhase.Stiff;
                        attackDetectCollision.SetActive(false);
                        _playerRenderer.material = materials[(int)_attackPhase];
                        yield return _yieldInstruction;
                        break;
                    case AttackPhase.Stiff:
                        _attackPhase = AttackPhase.Idle;
                        attackDetectCollision.SetActive(false);
                        _playerRenderer.material = materials[(int)_attackPhase];
                        yield return _yieldInstruction;
                        yield break;
                }
                yield return StartCoroutine(AttackPhaseRoutine(_attackPhase));
            }
            finally
            {
                _currentCoroutine = null;
            }
        }
    }
    public enum AttackPhase
    {
        Idle = 0,
        Prepare = 1,
        Detect = 2,
        Stiff = 3
    }
}
