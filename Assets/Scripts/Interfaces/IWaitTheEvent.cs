
using personalLibrary;

namespace Interfaces
{
    public interface IWaitTheEvent 
    {
        public EnumLibrary.TypeOfEvent EventType { get; }
        public void MethodForEvent(object value);
    }
}
