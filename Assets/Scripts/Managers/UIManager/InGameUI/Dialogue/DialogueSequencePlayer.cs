namespace ProjectRE
{
    public class DialogueSequencePlayer
    {
        private UIDialogueController _dialogue;
        private DialogueDataSO _currentData;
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

        public void Play(DialogueDataSO data)
        {
            if (_dialogue.IsOpen || IsPlaying)
                return;

            _currentData = data;
            _lineIndex = 0;
            IsPlaying = true;

            _dialogue.Open(_currentData.SpeakerName, _currentData.Lines[_lineIndex], Advance);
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
            _dialogue.Close();
            ClearPlaybackState();
        }

        private void ClearPlaybackState()
        {
            _currentData = null;
            _lineIndex = 0;
            IsPlaying = false;
        }
    }
}
