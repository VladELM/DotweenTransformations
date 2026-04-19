using DG.Tweening;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] private Vector3 _rotation;
    [SerializeField] private float _duration;
    [SerializeField] private RotateMode _rotateMode;
    [SerializeField] private float _delay;
    [SerializeField] private int _repeats;
    [SerializeField] private LoopType _loopType;

    void Start()
    {
        transform.DORotate(_rotation, _duration, _rotateMode)
                .SetDelay(_delay)  
                .SetLoops(_repeats, _loopType);
    }
}
