using System.Net.NetworkInformation;

namespace Boleteria.Infrastructure.Helpers
{
    public static class NetworkHelper
    {
        public static bool HayInternet()
        {
            try
            {
                using var ping = new Ping();
                var reply = ping.Send("8.8.8.8", 1500);
                return reply.Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }
    }
}
