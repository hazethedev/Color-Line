using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;

public class CameraController : Singleton<CameraController>
{
    [SerializeField] private Transform _cameraParent;
    [SerializeField] private Transform _cameraHolder;
    [SerializeField] private Camera _camera;
    private Transform _cameraTransform;

    [SerializeField, Range(.0f, 100.0f)] private float distance;
    [SerializeField, Range(1.0f, 20.0f)] private float lerpTime;

    [SerializeField] private InGameEventChannel inGameEventChannel;

    #region Camera Structure

    public Transform cameraParent => _cameraParent;
    public Transform cameraHolder => _cameraHolder;
    public Camera cam => _camera;
    public Transform camTransform => _cameraTransform;

    #endregion

    private bool _isFollowing = true;

    private Vector3 cameraHolderOffset;

    private Vector3 targetPosition;

    private void Start()
    {
        BuildStruct();
        cameraHolderOffset = _cameraHolder.localPosition;
        targetPosition = _cameraParent.position;
    }

    void LateUpdate()
    {
        if (_isFollowing)
        {
            _cameraParent.position = Vector3.Lerp(_cameraParent.position, targetPosition, Time.deltaTime * lerpTime);
        }
    }

    public void LockAndFocus(Vector3 position)
    {
        _isFollowing = false;
        targetPosition = position;

        _cameraParent.DOMove(position, .5f)
            .OnStart(() =>
            {
                enabled = false;
                Vector3 camHolderPos = cameraHolderOffset;
                camHolderPos.y = _cameraHolder.localPosition.y;

                _cameraHolder.DOLocalMove(cameraHolderOffset, .5f);
            })
            .SetEase(Ease.InQuad)
            .OnComplete(() =>
            {
                _isFollowing = true;
                targetPosition = position;
            });
    }

    private void BuildStruct()
    {
        _camera = _camera != null ? _camera : GetComponent<Camera>() ? GetComponent<Camera>() : Camera.main;
        _cameraHolder = _cameraHolder == null ? _camera.transform.parent : _cameraHolder;
        _cameraParent = _cameraParent == null ? _cameraHolder.parent : _cameraParent;
        _cameraTransform = _camera.transform;
    }
}