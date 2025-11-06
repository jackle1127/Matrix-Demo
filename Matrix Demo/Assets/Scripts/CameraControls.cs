using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraControls : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 10f;
    [SerializeField] private float _rotationSpeed = 100f;

    private InputAction _moveAction;
    private InputAction _lookAction;
    private InputAction _enableAction;

    private bool _isEnabled = false;

    private bool _canTeleport = true;

    private void OnEnable()
    {
        _moveAction = InputSystem.actions.FindAction("Player/Move");
        _lookAction = InputSystem.actions.FindAction("Player/Look");
        _enableAction = InputSystem.actions.FindAction("Player/Enable");
        _enableAction.performed += OnEnableActionPerformed;

        if (_moveAction != null)
            _moveAction.Enable();
        if (_lookAction != null)
            _lookAction.Enable();
        if (_enableAction != null)
            _enableAction.Enable();
    }

    private void OnEnableActionPerformed(InputAction.CallbackContext context)
    {
        _isEnabled = !_isEnabled;
    }

    private void OnDisable()
    {
        if (_moveAction != null)
            _moveAction.Disable();
        if (_lookAction != null)
            _lookAction.Disable();
        if (_enableAction != null)
            _enableAction.Disable();
    }

    void Update()
    {
        if (!_isEnabled)
        {
            return;
        }

        if (_lookAction != null)
        {
            Vector2 lookValue = _lookAction.ReadValue<Vector2>();
            transform.rotation = Quaternion.AngleAxis(lookValue.x * _rotationSpeed, Vector3.up) * transform.rotation;
            transform.rotation = Quaternion.AngleAxis(-lookValue.y * _rotationSpeed, transform.right) * transform.rotation;
        }

        if (_moveAction != null)
        {
            Vector2 moveValue = _moveAction.ReadValue<Vector2>();
            moveValue *= transform.localScale.x;
            transform.position += transform.forward * moveValue.y * _moveSpeed * Time.deltaTime;
            transform.position += transform.right * moveValue.x * _moveSpeed * Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.GetComponent<PortalController>() != null)
        {
            if (!_canTeleport)
            {
                return;
            }

            var teleportedMatrix = other.gameObject.GetComponent<PortalController>().TeleportMatrix(transform.localToWorldMatrix);
            transform.position = teleportedMatrix.GetPosition();
            transform.rotation = teleportedMatrix.rotation;
            transform.localScale = teleportedMatrix.lossyScale;

            _canTeleport = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.GetComponent<PortalController>() != null)
        {
            _canTeleport = true;
        }
    }
}
