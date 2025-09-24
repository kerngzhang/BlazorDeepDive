namespace ServerManagement.StateStore
{
    /// <summary>
    /// 观察者
    /// </summary>
    public class ObServer
    {
        protected Action? _listeners;

        public void AddStateChangeListeners(Action? listener)
        {
            if (listener != null)
            {
                _listeners += listener;
            }
        }

        public void RemoveStateChangeListeners(Action? listener)
        {
            if (listener != null)
            {
                _listeners -= listener;
            }
        }

        /// <summary>
        /// 广播
        /// </summary>
        public void BroadcastStateChange()
        {
            _listeners?.Invoke();
        }
    }
}
