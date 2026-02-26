namespace Platform
{
    public class PlatformNumberGenerator : INumberGenerator
    {
        private int _current = 0;

        public int Next()
        {
            _current++;
            return _current;
        }
    }
}