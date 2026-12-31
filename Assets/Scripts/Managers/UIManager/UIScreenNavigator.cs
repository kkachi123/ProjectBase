namespace ProjectRE
{
    using System;
    using System.Collections.Generic;
    public class UIScreenNavigator
    {
    
        private readonly Stack<UIScreen> _screenStack = new ();
        private readonly Dictionary<Type , UIScreen> _screenMap  = new ();

        public int Count => _screenStack.Count;

        public void Register(UIScreen screen)
        {
            _screenMap[screen.GetType()] = screen;
            screen.gameObject.SetActive(false);
        }

        public void Push<T>() where T : UIScreen
        {
            UIScreen next = _screenMap[typeof(T)];

            if (_screenStack.Count > 0)
            {
                _screenStack.Peek().OnPause();
            }

            next.OnEnter();
            _screenStack.Push(next);
        }

        public void Pop()
        {
            UIScreen current = _screenStack.Pop();
            current.OnExit();

            if (_screenStack.Count > 0)
            {
                _screenStack.Peek().OnResume();
            }
        }

        public void Clear()
        {
            while (_screenStack.Count > 0)
            {
                UIScreen screen = _screenStack.Pop();
                screen.OnExit();
            }
        }
    }
}
