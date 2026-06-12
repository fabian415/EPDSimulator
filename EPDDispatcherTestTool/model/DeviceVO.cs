

using EPDDispatcherTestTool.utility;

namespace EPDDispatcherTestTool.model
{
    class DeviceVO
    {
        public MQTTClient client { get; set; }
        public string mac { get; set; }
        public string model { get; set; }
        public int rssi { get; set; }
        public int battery { get; set; }
        public int refreshcount { get; set; }
        public int nodesync { get; set; }

        public DeviceVO(MQTTClient client, string mac, string model, int rssi, int battery, int refreshcount, int nodesync) 
        {
            this.client = client;
            this.mac = mac;
            this.model = model;
            this.rssi = rssi;
            this.battery = battery;
            this.refreshcount = refreshcount;
            this.nodesync = nodesync;
        }
    }
}
