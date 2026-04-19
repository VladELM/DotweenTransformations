using DG.Tweening;

public class SimpleTextCorrector : TextCorrector
{
    public override void ChangeText()
    {
        _text.DOText(_setText, _duration)
            .SetDelay(_delay)
            .SetLoops(_repeats, _loopType);
    }
}
