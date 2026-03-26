using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class Draggable : MonoBehaviour
{
    public bool isDraggable = true;
    private bool _allowedToDrag;
    public bool isAllowedToDrag => _allowedToDrag;

    #region Components
    [SerializeField] protected Transform _core;
    [SerializeField] protected Transform _parent;
    protected Rigidbody _rigidbody;
    protected Collider _collider;
    #endregion

    #region Drag States
    public bool isDragging { get; private set; }
    #endregion

    Vector3 _snapPoint;
    public Vector3 snapPoint => _snapPoint;
    Vector3 _dragOffset;
    float zCoord;
    Tween dragTween;

    Camera cam => CameraController.Instance.cam;

    protected virtual void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();

        _snapPoint = _snapPoint == null ? Vector3.zero : _snapPoint;
        _allowedToDrag = isDraggable;
    }

    void OnMouseDown()
    {
        if (!isDraggable || !_allowedToDrag)
            return;

        if (dragTween != null)
        {
            dragTween.Kill();
        }

        dragTween = _core.DOLocalMoveY(_core.transform.localPosition.y + 7.5f, .25f)
            .OnComplete(() => dragTween = null);

        zCoord = cam.WorldToScreenPoint(_parent.position).z;
        _dragOffset = _parent.position - GetWorldPoint();
    }

    void OnMouseDrag()
    {
        if (!isDraggable || !_allowedToDrag)
            return;

        _parent.position = GetWorldPoint() + _dragOffset;

        //_rigidbody.isKinematic = true;

        if (!isDragging)
        {
            isDragging = true;
            OnDragStart();
        }
        
        OnDrag();
    }

    void OnMouseUp()
    {
        if (!isDraggable || !_allowedToDrag)
            return;

        OnDragEnd();
        Snap();
    }

    public void SetSnapPoint(Vector3 snapPoint, bool allowedToDrag = true)
    {
        this._snapPoint = snapPoint;
        this._allowedToDrag = allowedToDrag;
    }

    void Snap()
    {
        Sequence sequence = DOTween.Sequence();
        float duration = .25f;

        Tween parentMoveTween = _parent.DOMove(_snapPoint, duration);
        Tween coreMoveTween = _core.DOLocalMove(Vector3.zero, duration);

        sequence.Join(parentMoveTween).Join(coreMoveTween)
            .OnStart(() =>
            {
                isDraggable = false;
            })
            .OnComplete(() =>
            {
                dragTween = null;
                isDraggable = true;

                //_rigidbody.isKinematic = false;

                isDragging = false;
                OnSnapped();
                //OnDragEnd();
            });
    }

    Vector3 GetWorldPoint()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = zCoord;
        Vector3 worldPoint = cam.ScreenToWorldPoint(mousePosition);
        worldPoint.z = worldPoint.y * 1.4f;
        worldPoint.y = zCoord;
        worldPoint.x *= .75f;
        return worldPoint;
    }

    #region Drag Events
    protected virtual void OnDragStart()
    {

    }

    protected virtual void OnDrag()
    {

    }

    protected virtual void OnDragEnd()
    {

    }

    protected virtual void OnSnapped()
    {

    }
    #endregion
}
