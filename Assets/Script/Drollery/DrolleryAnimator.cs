using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class DrolleryAnimator : MonoBehaviour
{
    public enum AnimatorState
    {
        Iddle, Walking
    }

    private enum AnimationState
    {
        none, started, ended, interupted
    }

    private AnimatorState _currentAnimation;
    private AnimationState _animationState;

    private Drollery _drollery;

    private bool _hasRequestedChange = true;
    public void ChangeState(AnimatorState newState)
    {
        if (_hasRequestedChange)
        {
            _animationState = AnimationState.interupted;
        }
        
        StartCoroutine(WaitForAnimationEnd(newState));
    }

    private IEnumerator WaitForAnimationEnd(AnimatorState newState)
    {
        yield return 0;
        _hasRequestedChange = true;
        while (_animationState != AnimationState.ended)
        {
            if (_animationState == AnimationState.interupted)
            {
                yield break;
            }
            
            yield return 0;
        }

        ChangeAnimation(newState);
        _hasRequestedChange = false;
    }

    private void Start()
    {
        _positionAtStart = transform.localPosition;
    }

    private void Update()
    {
        switch (_currentAnimation)
        {   
            case AnimatorState.Walking :
               Walk();
               break; 
            case AnimatorState.Iddle :
                _animationState = AnimationState.ended;
                break;
        }
    }

    private void ChangeAnimation(AnimatorState newState)
    {
        switch (newState)
        {
            case AnimatorState.Walking :
                _walkCycleCounter = 0;
                break;
        }

        _animationState = AnimationState.started;
        _currentAnimation = newState;

    }

    [SerializeField] private float walkCycle;
    private float _walkCycleCounter;
    [SerializeField] private AnimationCurve walkCurve;
    private float _magnitude = 0.5f;
    private Vector2 _positionAtStart;
    private void Walk()
    {
        _walkCycleCounter += Time.deltaTime;
        if (_walkCycleCounter >= walkCycle)
        {
            if (_hasRequestedChange)
            {
                _animationState = AnimationState.ended;
            }
            else
            {
                _walkCycleCounter = 0;
            }
        }
        else
        {
            transform.localPosition = _positionAtStart = (Vector3)(Vector2.up * (walkCurve.Evaluate(_walkCycleCounter / walkCycle) * _magnitude));
        }
    }

    [SerializeField] private AnimationCurve magnitudeCurve;
    public void SetWalkMagnitude(float speed)
    {
        _magnitude = magnitudeCurve.Evaluate(speed/GameManager.Instance.GlobalStatistics.drolerySpeed + GameManager.Instance.GlobalStatistics.randomSpeedOffsetRange.y) * 0.4f;
    }
}

