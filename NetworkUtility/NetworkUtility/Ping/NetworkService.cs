using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace NetworkUtility.Ping
{
    public class NetworkService
    {
        public string SendPing()
        {
            return "Success: Ping Sent!";
        }

        public int PingTimeout(int a, int b)
        {
            return a + b;
        }

        public DateTime LastPingDate()
        {
            return DateTime.Now;
        }

        public PingOptions GetPingOptions()
        {
            return new PingOptions
            {
                DontFragment = true,
                Ttl = 128
            };
        }

        public IEnumerable<PingOptions> MostRecentPings()
        {
            IEnumerable<PingOptions> recentPings = new[]
            {
                new PingOptions { DontFragment = true, Ttl = 128 },
                new PingOptions { DontFragment = false, Ttl = 64 },
                new PingOptions { DontFragment = true, Ttl = 255 }
            };
            
            return recentPings;
        }
    }
}
