namespace Utilities.Managers.PauseSystem
{
 
    public interface IPausable
    {
        public abstract GameScriptType GameScriptType();
        void OnPause();
        void OnResume();
    }
}