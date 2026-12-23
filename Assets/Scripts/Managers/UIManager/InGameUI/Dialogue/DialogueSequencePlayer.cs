namespace ProjectRE
{
using System;

public class DialogueSequencePlayer
{
    private UIDialogueController _dialogue;
    private DialogueDataSO _currentData;
    private Action _onFinished;
    private int _lineIndex;

    public bool IsPlaying { get; private set; }

    public void RegisterDialogue(UIDialogueController dialogue)
    {
        _dialogue = dialogue;
    }

    public void UnregisterDialogue()
    {
        Cancel();
        _dialogue = null;
    }

    public bool Play(DialogueDataSO data, Action onFinished = null)
    {
        if (_dialogue.IsOpen || IsPlaying)
            return false;

        _currentData = data;
        _onFinished = onFinished;
        _lineIndex = 0;
        IsPlaying = true;

        _dialogue.Open(_currentData.SpeakerName, _currentData.Lines[_lineIndex], Advance);
        return true;
    }

    public void Cancel()
    {
        if (!IsPlaying) return;

        // 대화 중에 게임을 끄면 Play Scene의 대화창이 맵보다 먼저 파괴된다.
        if (_dialogue != null) _dialogue.Close();
        ClearPlaybackState();
    }

    private void Advance()
    {
        _lineIndex++;
        if (_lineIndex >= _currentData.Lines.Length)
        {
            Finish();
            return;
        }

        _dialogue.UpdateContent(_currentData.Lines[_lineIndex]);
    }

    private void Finish()
    {
        Action onFinished = _onFinished;

        _dialogue.Close();
        ClearPlaybackState();
        onFinished?.Invoke();
    }

    private void ClearPlaybackState()
    {
        _currentData = null;
        _onFinished = null;
        _lineIndex = 0;
        IsPlaying = false;
    }
}
}
