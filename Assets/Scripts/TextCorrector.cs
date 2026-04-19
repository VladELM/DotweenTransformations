using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public abstract class TextCorrector : MonoBehaviour
{
    [SerializeField] protected string _setText;
    [SerializeField] protected Text _text;
    [SerializeField] protected float _duration;
    [SerializeField] protected float _delay;
    [SerializeField] protected int _repeats;
    [SerializeField] protected LoopType _loopType;

    private void Start()
    {
        ChangeText();
    }

    public abstract void ChangeText();
}
