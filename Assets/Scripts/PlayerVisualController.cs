using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerVisualController : MonoBehaviour
{
    #region Serialized Fields

    [Header("Injected Dependencies")]
    [SerializeField] private PlayerMovementController _movementController;
    [SerializeField] private PlayerHealthSystem _healthSystem;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    [Header("Player Ship Art")]
    [SerializeField] private Sprite _idleRunSprite;

    [Header("Procedural Lane Banking")]
    [SerializeField] private float _maxBankAngleDegrees = 22f;
    [SerializeField] private float _bankSmoothSpeed = 2.5f;

    [Header("Procedural Jump Visual")]
    [SerializeField] private Vector3 _jumpPeakScaleMultiplier = new Vector3(1.25f, 1.4f, 1f);
    [SerializeField] private float _jumpScaleSmoothSpeed = 3.5f;

    [Header("Hit Blink Feedback")]
    [SerializeField] private Color _hitBlinkColor = Color.red;
    [SerializeField] private float _hitBlinkDuration = 0.4f;
    [SerializeField] private float _hitBlinkSpeed = 22f;

    #endregion

    #region Private Fields

    private Color _defaultColor = Color.white;
    private float _hitFeedbackTimer;
    private float _currentBankAngle;
    private Vector3 _currentJumpScaleMultiplier = Vector3.one;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (_spriteRenderer != null)
        {
            _defaultColor = _spriteRenderer.color;
            if (_idleRunSprite != null)
            {
                _spriteRenderer.sprite = _idleRunSprite;
            }
        }
    }

    private void OnEnable()
    {
        SubscribeToEvents();
    }

    private void OnDisable()
    {
        UnsubscribeFromEvents();
    }

    private void Update()
    {
        UpdateHitBlinkFeedback();
        UpdateLaneBankRotation();
    }

    private void LateUpdate()
    {
        UpdateJumpVisualScale();
    }

    #endregion

    #region Private Methods

    private void SubscribeToEvents()
    {
        if (_healthSystem != null)
        {
            _healthSystem.OnDamageTaken += HandleDamageTaken;
        }
    }

    private void UnsubscribeFromEvents()
    {
        if (_healthSystem != null)
        {
            _healthSystem.OnDamageTaken -= HandleDamageTaken;
        }
    }

    private void HandleDamageTaken()
    {
        _hitFeedbackTimer = _hitBlinkDuration;
    }

    private void UpdateHitBlinkFeedback()
    {
        if (_spriteRenderer == null)
        {
            return;
        }

        if (_hitFeedbackTimer <= 0f)
        {
            _spriteRenderer.color = _defaultColor;
            return;
        }

        _hitFeedbackTimer -= Time.deltaTime;

        // Oscillate between 0 and 1 rapidly and snap for a crisp arcade damage blink
        float wave = Mathf.PingPong(_hitFeedbackTimer * _hitBlinkSpeed, 1f);
        float blinkFactor = Mathf.Round(wave);
        _spriteRenderer.color = Color.Lerp(_defaultColor, _hitBlinkColor, blinkFactor);
    }

    private void UpdateLaneBankRotation()
    {
        if (_movementController == null)
        {
            return;
        }

        float targetBankAngle = 0f;
        if (_movementController.IsTransitioningLane)
        {
            targetBankAngle = -_movementController.LastMoveDirection * _maxBankAngleDegrees;
        }

        float blendFactor = 1f - Mathf.Pow(0.001f, Time.deltaTime * _bankSmoothSpeed);
        _currentBankAngle = MathUtility.InterpolateScalar(_currentBankAngle, targetBankAngle, blendFactor);

        transform.localEulerAngles = new Vector3(0f, 0f, _currentBankAngle);
    }

    private void UpdateJumpVisualScale()
    {
        if (_movementController == null)
        {
            return;
        }

        Vector3 targetMultiplier = _movementController.IsJumping ? _jumpPeakScaleMultiplier : Vector3.one;
        float blendFactor = 1f - Mathf.Pow(0.001f, Time.deltaTime * _jumpScaleSmoothSpeed);
        _currentJumpScaleMultiplier = MathUtility.InterpolateVector(
            _currentJumpScaleMultiplier,
            targetMultiplier,
            blendFactor
        );

        Vector3 perspectiveScale = transform.localScale;
        transform.localScale = new Vector3(
            perspectiveScale.x * _currentJumpScaleMultiplier.x,
            perspectiveScale.y * _currentJumpScaleMultiplier.y,
            perspectiveScale.z * _currentJumpScaleMultiplier.z
        );
    }

    #endregion
}