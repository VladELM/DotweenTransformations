using DG.Tweening;

public class AdditionalTextCorrector : TextCorrector
{
    public override void ChangeText()
    {
        _text.DOText(_setText, _duration)
            .SetDelay(_delay)
            .SetRelative()
            .SetLoops(_repeats, _loopType);
    }
}
