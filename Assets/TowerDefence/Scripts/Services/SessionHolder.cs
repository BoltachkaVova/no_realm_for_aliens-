using System;

namespace TowerDefence.Scripts.Services
{
    public class SessionHolder
    {
        private IDisposable _currentSession;

        public void Set(IDisposable session)
        {
            _currentSession?.Dispose();
            _currentSession = session;
        }

        public void Clear() => Set(null);

        public T Get<T>() where T : class, IDisposable
        {
            return _currentSession as T ?? throw new InvalidOperationException(
                $"Active session is not {typeof(T).Name}");
        }
    }
}