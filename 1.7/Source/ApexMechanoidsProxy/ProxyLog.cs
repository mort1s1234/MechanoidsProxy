using Verse;

namespace ApexMechanoidsProxy
{
    public static class ProxyLog
    {
        private const string Prefix = "[Apex Mechanoids Proxy] ";

        public static void Error(string message)
        {
            Log.Error(Prefix + message);
        }
    }
}
