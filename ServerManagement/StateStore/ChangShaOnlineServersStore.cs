using System.Reflection.Metadata.Ecma335;

namespace ServerManagement.StateStore
{
    public class ChangShaOnlineServersStore:ObServer
    {
        private int _numServersOnline;

        public int GetNumberServersOnline() => _numServersOnline;

        public void SetNumberServersOnline(int value)
        {
            _numServersOnline = value;
            base.BroadcastStateChange();
        }
    }
}
