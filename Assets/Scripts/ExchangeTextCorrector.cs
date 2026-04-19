using DG.Tweening;

public class ExchangeTextCorrector : TextCorrector
{
    public override void ChangeText()
    {
        _text.DOText(_setText, _duration, true, ScrambleMode.All)
            .SetDelay(_delay)
            .SetLoops(_repeats, _loopType);
    }
}
