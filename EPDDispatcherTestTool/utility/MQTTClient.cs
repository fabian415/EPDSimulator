using System;
using System.Text;
using System.Threading;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace EPDDispatcherTestTool.utility
{
    class MQTTClient
    {
        private MqttClient client;
        private string hostname;
        private int port;
        private string clientId;
        private string username;
        private string password;
        private string[] topics;
        private byte[] qoslevels;
        private bool isAutoRecovery = false;
        private bool isChecking = false;
        private bool isForceClose = false;
        public event EventHandler<PublishEventArgs> PublishArrivedEvent;

        public MQTTClient(string hostname, int port, string clientId, string username, string password, string[] topics, byte[] qoslevels, bool isAutoRecovery)
        {
            this.hostname = hostname;
            this.port = port;
            this.clientId = clientId;
            this.username = username;
            this.password = password;
            this.topics = topics;
            this.qoslevels = qoslevels;

            // new a MQTT client
            client = new MqttClient(hostname, port, false, null, null, MqttSslProtocols.None);
            //如果有出現相同的id 會把前一個id 給踢掉
            client.Connect(clientId, username, password);
            client.Subscribe(topics, qoslevels);
            client.MqttMsgPublishReceived += new MqttClient.MqttMsgPublishEventHandler(client_PublishArrived);
            client.ConnectionClosed += new MqttClient.ConnectionClosedEventHandler(client_ConnectionClosed);
            this.isAutoRecovery = isAutoRecovery;
            Logger.Instance.writeLog("MQTT Client Connection Success. IP: " + hostname + " | clientId: " + clientId, LogType.INFO);
        }

        private void client_PublishArrived(object sender, MqttMsgPublishEventArgs e)
        {
            EventHandler<PublishEventArgs> handler = PublishArrivedEvent;
            if (handler != null)
            {
                PublishEventArgs args = new PublishEventArgs();
                args.Message = Encoding.UTF8.GetString(e.Message);
                args.Topic = e.Topic;
                handler(this, args);
            }
        }

        private void client_ConnectionClosed(object sender, EventArgs e)
        {
            Logger.Instance.writeLog("MQTT Client Lost Connection. IP: " + hostname + " | clientId: " + clientId, LogType.WARN);
            if (!isAutoRecovery || isChecking) return;

            isChecking = true;
            Thread t = new Thread(new ThreadStart(() =>
            {
                bool connected = client.IsConnected;
                while (!connected && !isForceClose)
                {
                    try
                    {
                        Thread.Sleep(5000);
                        client.Connect(clientId, username, password);
                        client.Subscribe(topics, qoslevels);
                        Logger.Instance.writeLog("MQTT Client Try To Reconnect... IP: " + hostname + " | clientId: " + clientId, LogType.WARN);
                    }
                    catch (Exception ex)
                    {
                        Logger.Instance.writeLog("MQTT Client Reconnet Failed. IP: " + hostname + " | clientId: " + clientId, LogType.ERROR);
                    }
                    Thread.Sleep(5000);
                    connected = client.IsConnected;
                }
                isChecking = false;
            }));
            t.Start();
        }
        public bool isConnected()
        {
            return client.IsConnected;
        }

        public void publish(string topic, string message, byte qoslevel, bool retain)
        {
            if (topic == null || "".Equals(topic.Trim()))
            {
                return;
            }

            if (message != null)
            {
                this.client.Publish(topic, Encoding.UTF8.GetBytes(message), qoslevel, retain);
            }
            else
            { // clear retain
                this.client.Publish(topic, null, qoslevel, retain);
            }

        }

        public void close(bool forceClose)
        {
            if (forceClose) isForceClose = true;
            if (client.IsConnected && !isChecking)
            {
                client.Disconnect();
                // Logger.Instance.writeLog("MQTT Client Connection Closed. IP: " + hostname + " | clientId: " + clientId, LogType.INFO);
            }
        }
    }
}
