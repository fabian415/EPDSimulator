using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EPDDispatcherTestTool.utility
{
    public static class CommonUtils
    {
        public static Int64 id = 0;
        public static String generateMac(int number)
        { // format: 0000e04f4302da28
            int digitCount = (int)Math.Floor(Math.Log10(number) + 1);
            String mac = "0000" + new String('a', 12 - digitCount) + number;
            return mac;
        }

        public static string MacToAgentId(string mac)
        {
            if (mac == null || mac.Length < 4)
            {
                throw new ArgumentException("MAC address is invalid.");
            }

            return "00000001-0000-0000-" + mac.Substring(0, 4) + "-" + mac.Substring(4);
        }

        public static string AgentIdToMac(string agentid)
        {
            return agentid.Substring(19, 4) + agentid.Substring(24, 12);
        }

        public static int randomRSSI() 
        {
            // 使用Guid生成一个唯一的种子
            Guid seedGuid = Guid.NewGuid();
            byte[] bytes = seedGuid.ToByteArray();
            int seed = BitConverter.ToInt32(bytes, 0);

            Random random = new Random(seed);
            int randomNumber = random.Next(-99, -29);
            return randomNumber;
        }

        public static long generateTransId() 
        {
            id = id + 1;
            if (id > 9999999) 
            {
                id = 1;
            }
            return id;
        }
    }
}
