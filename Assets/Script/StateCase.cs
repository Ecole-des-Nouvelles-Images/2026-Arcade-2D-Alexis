using Unity.VisualScripting;

namespace Script
{
    public class StateCase
    {
        private string _name;
        public string Name => _name;
        public StateCase(string name)
        {
            _name = name;
        }
    }
}