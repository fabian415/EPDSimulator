using EPDDispatcherTestTool.model;
using EPDDispatcherTestTool.utility;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using uPLibrary.Networking.M2Mqtt.Messages;
using WebSocketSharp;
using System.Threading.Tasks;
using System.Net.Http;

namespace EPDDispatcherTestTool
{
    public partial class Form1 : Form
    {
        //public EPDDispatcher epdDispatcher = new EPDDispatcher();
        private Dictionary<string, DeviceVO> devices = new Dictionary<string, DeviceVO>();
        private System.Timers.Timer deviceStatusCheckerTimer = new System.Timers.Timer(1000 * 60 * 1); // device status timer
        private System.Timers.Timer scheduleTransmitTimer; // schedule transmit timer
        private CustomThreadPool jobThreadPool = new CustomThreadPool(8);
        private Hashtable jobs = Hashtable.Synchronized(new Hashtable());
        private Dictionary<string, string> templateMap = new Dictionary<string, string>();
        private Int64 numJobs = 0;
        private Int64 numSuccess = 0;
        private Int64 numFailure = 0;
        private static object lockNumJobs = new object();
        private static object lockNumSuccess = new object();
        private static object lockNumFailure = new object();
        private ConfigVO configVO = null;

        public static String TOPIC_ESL_REPORT = "ESL/IP/Tag/Report";
        // EPD Cmd-Id
        public static int CMD_ID_REGISTER = 50;
        public static int CMD_ID_REPORT = 52;
        public static int CMD_ID_COMMAND_RECEIVED = 48;
        public static int CMD_ID_UPDATE_IMAGE_RESULT = 818;
        public static int CMD_ID_REFRESH_IMAGE_RESULT = 820;
        public static int CMD_ID_UPDATE_ITEM_RESULT = 837;

        public static int CMD_TYPE_REPORT = 1;
        public static int CMD_TYPE_REQUEST = 2;
        public static int CMD_TYPE_ACTION = 3;

        public static int CMD_ER_CODE_SUCCESS = 0;               
        public static int CMD_ER_CODE_NOT_SUPPORT = 1;      
        public static int CMD_ER_CODE_CMD_PARAS_ERR = 2;      
        public static int CMD_ER_CODE_CMD_ERR = 3;               
        public static int CMD_ER_CODE_CMD_TIMEOUT = 4;            
        public static int CMD_ER_CODE_TAG_BUSY = 5;               
        public static int CMD_ER_CODE_JSON_ERR = 999;
       
        public static int ACT_ER_CODE_SUCCESS = 0;
        public static int ACT_ER_CODE_LOW_POWER_ALERT = 257;
        public static int ACT_ER_CODE_PANEL_ERR = 258;
        public static int ACT_ER_CODE_EXT_FLASH_ERR = 259;
        public static int ACT_ER_CODE_IMAGE_NOT_FOUND = 261;
        public static int ACT_ER_CODE_BATTERY_ABNORMAL = 262;
        public static int ACT_ER_CODE_IMAGE_NOT_FIND = 513;
        public static int ACT_ER_CODE_IMAGE_DISPLAY_CRC_ERR = 514;
        public static int ACT_ER_CODE_PANNEL_ERR = 515;
        public static int ACT_ER_CODE_TIMEOUT_ERR = 516;      
        public static int ACT_ER_CODE_LOW_BATTERY = 517;
        public static int ACT_ER_CODE_TFTP_HOST_NOT_FIND = 592;
        public static int ACT_ER_CODE_IMAGE_INDEX_ERR = 593;
        public static int ACT_ER_CODE_TFTP_START_ERR = 594;
        public static int ACT_ER_CODE_IMAGE_TRAFFIC_CRC_ERR = 595;
        public static int ACT_ER_CODE_EPD_TIMEOUT_ERR = 596;
        public static int ACT_ER_CODE_OTA_CRC_ERR = 769;              
        public static int ACT_ER_CODE_OTA_NO_BOOTLOADER = 770;    
        public static int ACT_ER_CODE_OTA_SAME_VERSION = 771;  
        public static int ACT_ER_CODE_OTA_LOW_BATTERY = 772;    
        public static int ACT_ER_CODE_OTA_NOT_SUPPORT = 773;        

        public string EPD_MODEL = "EPD-780";
        public WebSocket ws = null;

        public Form1()
        {
            InitializeComponent();
            initMain();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            destroyMain();
        }


        private void initMain()
        {
            //// Initial EPD Dispatcher
            //bool result = epdDispatcher.Initial();
            //if (result)
            //    Console.WriteLine("EPD Manager Initial Success");
            //else
            //    Console.WriteLine("EPD Manager Initial Failure");

            configVO = Config.Instance.read();

            //// Set Listener
            //epdDispatcher.ProcessStateListener = this;

            // GUI Setting
            otherGUISetting();

            // Get Data and Templates
            getData();

            // init web socket
            initWebSocketClient();
        }

        private void destroyMain() 
        {
            foreach (var item in devices)
            {
                DeviceVO device = item.Value;
                if (device.client != null)
                {
                    // Close MQTT client
                    device.client.close(true);
                    device.client.PublishArrivedEvent -= onPublishArrived;
                }
            }
            devices.Clear();
            deviceStatusCheckerTimerStop();

            // destroy web socket
            closeWebSocketClient();
        }

        private void otherGUISetting()
        {
            this.btnDisconnect.Enabled = false;
            this.btnTranTest.Enabled = false;
            this.btnTranStart.Enabled = false;
            this.btnTranStop.Enabled = false;

            this.cbModel.Items.Clear();
            this.cbModel.Items.Add("EPD-562");
            this.cbModel.Items.Add("EPD-662");
            this.cbModel.Items.Add("EPD-662-W");
            this.cbModel.Items.Add("EPD-660");
            this.cbModel.Items.Add("EPD-770");
            this.cbModel.Items.Add("EPD-780");
            this.cbModel.Items.Add("EPD-870");
            this.cbModel.Items.Add("EPD-880");
            this.cbModel.Items.Add("EPD-765");
            this.cbModel.Items.Add("EPD-258");
            this.cbModel.Items.Add("EPM-288-W");
            this.cbModel.SelectedIndex = 4;
            this.btnBind.Enabled = false;
        }

        private void getData()
        {
            this.cbTemplate.Items.Clear();
            this.cbItem.Items.Clear();
            templateMap.Clear();
            JObject res = req(configVO.url + "/esl/v1/templates/simple?_=" + DateTime.Now.Millisecond, "GET", configVO.user, configVO.password, new JObject());
            if (res != null && (int)res["statusCode"] == 200)
            {
                JObject result = (JObject)res["result"];
                JArray templates = (JArray)result["templates"];
                bool check = false;
                for (int i = 0; i < templates.Count; i++)
                {
                    if ((string)templates[i]["paneltype"] == EPD_MODEL)
                    {
                        this.cbTemplate.Items.Add((string)templates[i]["name"]);
                        templateMap.Add((string)templates[i]["name"], (string)templates[i]["itemgroup"]);
                        check = true;
                    }
                }
                if (check) 
                {
                    this.cbTemplate.SelectedIndex = 0;
                }
            }
        }

        private void initWebSocketClient()
        {
            string auth = configVO.user + ":" + configVO.password;
            byte[] bytes = Encoding.UTF8.GetBytes(auth);
            string base64Encoded = Convert.ToBase64String(bytes);
            string[] url = configVO.url.Split('/');
            string wsUrl = "ws://" + url[2] + "/event/" + base64Encoded + "/";
            ws = new WebSocket(wsUrl);
            ws.OnMessage += (sender, e) =>
            {
                try
                {
                    string message = e.Data;
                    JObject obj = JObject.Parse(message);
                    JArray events = (JArray) obj.GetValue("events");
                    for (int i = 0; i < events.Count; i++) 
                    {
                        JObject event1 = JObject.Parse((string) events[i]);
                        string subtype = (string) event1.GetValue("subtype");
                        if (subtype == "TRANSMIT_TAG_IMAGE") 
                        {
                            string msg = (string)event1.GetValue("message");
                            JObject extMsg = (JObject) event1.GetValue("extMsg");
                            string transactionId = (string)extMsg["transaction_id"];
                            if (jobs.ContainsKey(transactionId))
                            {
                                if (msg == "TRANSMIT_TAG_IMAGE_SUCCESSFULLY" || msg == "TRANSMIT_TAG_IMAGE_FAILED")
                                {
                                    string mac = (string)jobs[transactionId];
                                    DeviceVO device = null;
                                    bool bResult = devices.TryGetValue(mac, out device);
                                    if (bResult)
                                    {
                                        device.refreshcount = device.refreshcount + 1;
                                        if (msg == "TRANSMIT_TAG_IMAGE_SUCCESSFULLY")
                                        {
                                            jobs.Remove(transactionId);
                                            lock (lockNumSuccess)
                                            {
                                                numSuccess++;
                                            }
                                            modifyUI(this.labSuccess, numSuccess);
                                            EventLogger.Instance.writeLog(device.mac, transactionId, EventType.SUCCESS, message);
                                        }
                                        else
                                        {
                                            jobs.Remove(transactionId);
                                            lock (lockNumFailure)
                                            {
                                                numFailure++;
                                            }
                                            modifyUI(this.labFailure, numFailure);
                                            EventLogger.Instance.writeLog(device.mac, transactionId, EventType.ERROR, message);
                                        }
                                    }
                                }
                                else if (msg == "TRANSMIT_TAG_IMAGE_ACCEPTED")
                                {
                                    string mac = (string)jobs[transactionId];
                                    DeviceVO device = null;
                                    bool bResult = devices.TryGetValue(mac, out device);
                                    if (bResult)
                                    {
                                        EventLogger.Instance.writeLog(device.mac, transactionId, EventType.ACCEPTED, message);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) {
                    Console.WriteLine(ex.Message);
                }
            };

            ws.OnClose += (sender, e) =>
            {
                if (e.Code == 1000)
                {
                    Console.WriteLine("Connection closed normally with code 1000.");
                }
                else
                {
                    Console.WriteLine($"Connection closed with code {e.Code}, reason: {e.Reason}");
                    closeWebSocketClient();
                    initWebSocketClient();
                }
            };

            ws.Connect();
            Console.WriteLine("Connected to the server");
        }

        private void closeWebSocketClient() 
        {
            if (ws != null) 
            {
                ws.Close();
            }
        }

       
        //public void onProcessState(EPDDispatcher.TaskState state, string transactionId, string message)
        //{
        //    if (jobs.ContainsKey(transactionId)) 
        //    {
        //        if (state == EPDDispatcher.TaskState.Failure || state == EPDDispatcher.TaskState.Success)
        //        {
        //            string mac = (string)jobs[transactionId];
        //            DeviceVO device = null;
        //            bool bResult = devices.TryGetValue(mac, out device);
        //            if (bResult)
        //            {
        //                device.refreshcount = device.refreshcount + 1;
        //                if (state == EPDDispatcher.TaskState.Success)
        //                {
        //                    jobs.Remove(transactionId);
        //                    lock (lockNumSuccess)
        //                    {
        //                        numSuccess++;
        //                    }
        //                    modifyUI(this.labSuccess, numSuccess);
        //                    EventLogger.Instance.writeLog(device.mac, transactionId, EventType.SUCCESS, message);
        //                }
        //                else
        //                {
        //                    jobs.Remove(transactionId);
        //                    lock (lockNumFailure)
        //                    {
        //                        numFailure++;
        //                    }
        //                    modifyUI(this.labFailure, numFailure);
        //                    EventLogger.Instance.writeLog(device.mac, transactionId, EventType.ERROR, message);
        //                }
        //            }
        //        } else if (state == EPDDispatcher.TaskState.Accepted) 
        //        {
        //            string mac = (string)jobs[transactionId];
        //            DeviceVO device = null;
        //            bool bResult = devices.TryGetValue(mac, out device);
        //            if (bResult)
        //            {
        //                EventLogger.Instance.writeLog(device.mac, transactionId, EventType.ACCEPTED, message);
        //            }
        //        }
        //    }
        //}


        private void btnConnect_Click(object sender, EventArgs e)
        {
            int startNo = Int32.Parse(this.tbDevStart.Text);
            int endNo = Int32.Parse(this.tbDevEnd.Text);
            String brokerIP = configVO.brokerIP;
            int brokerPort = configVO.brokerPort;
            String brokerUser = configVO.brokerUser;
            String brokerPassword = configVO.brokerPassword;

            Thread t = new Thread(new ThreadStart(() =>
            {
                this.btnConnect.InvokeIfRequired(() =>
                {
                    this.btnConnect.Enabled = false;
                    this.btnDisconnect.Enabled = true;
                });

                for (int i = startNo; i <= endNo; i++)
                {
                    try
                    {
                        string mac = CommonUtils.generateMac(i);

                        // New a MQTT client
                        string[] topics = {
                            String.Format("ESL/IP/Tag/{0}/Action", mac.Substring(4)),
                            String.Format("wise/Tag/{0}/Action", mac.Substring(4))
                        };
                        byte[] qoslevels = { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE };
                        MQTTClient mqttClient = new MQTTClient(brokerIP, brokerPort, mac, brokerUser, brokerPassword, topics, qoslevels, true);
                        mqttClient.PublishArrivedEvent += onPublishArrived;

                        DeviceVO deviceVO = new DeviceVO(mqttClient, mac, EPD_MODEL, CommonUtils.randomRSSI(), 100, 0, 1);
                        devices.Add(mac, deviceVO);

                        // Send Register
                        sendRegister(deviceVO);

                        Console.WriteLine("Initial MQTT Client Success." + mac);
                        modifyUI(this.labDevice, devices.Count);
                        Thread.Sleep(50);
                    }
                    catch (Exception ex)
                    {
                        utility.Logger.Instance.writeLog("Initial MQTT Client Failure. Reason: " + ex.Message, LogType.ERROR);
                    }
                }

                deviceStatusCheckerTimerStop();
                deviceStatusCheckerTimerStart();

                this.btnTranTest.InvokeIfRequired(() =>
                {
                    this.btnTranTest.Enabled = true;
                    this.btnTranStart.Enabled = true;
                    this.btnTranStop.Enabled = false;
                });
            }));
            t.Start();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            this.labDevice.InvokeIfRequired(() =>
            {
                this.btnConnect.Enabled = true;
                this.btnDisconnect.Enabled = false;
                this.btnTranTest.Enabled = false;
                this.btnTranStart.Enabled = false;
                this.btnTranStop.Enabled = false;
                this.labDevice.Text = string.Format("{0:n0}", devices.Count);
            });
            destroyMain();
        }

        // ====================== deviceStatusTimer: START ======================
        private void deviceStatusCheckerTimerStart()
        {
            deviceStatusCheckerTimer.Elapsed += new ElapsedEventHandler(deviceStatusCheckerTimer_Elapsed);
            deviceStatusCheckerTimer.Start();
        }

        private void deviceStatusCheckerTimerStop()
        {
            deviceStatusCheckerTimer.Elapsed -= new ElapsedEventHandler(deviceStatusCheckerTimer_Elapsed);
            deviceStatusCheckerTimer.Stop();
        }

        private void deviceStatusCheckerTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            foreach (var item in devices)
            {
                DeviceVO device = item.Value;
                device.rssi = CommonUtils.randomRSSI();
                // Send Report
                sendReport(device);
            }
        }
        // ====================== deviceStatusTimer: END ======================

        // ====================== scheduleTransmitTimer: START ======================
        private void scheduleTransmitTimerStart()
        {
            scheduleTransmitTimer.Elapsed += new ElapsedEventHandler(scheduleTransmitTimer_Elapsed);
            scheduleTransmitTimer.Start();
        }

        private void scheduleTransmitTimerStop()
        {
            scheduleTransmitTimer.Elapsed -= new ElapsedEventHandler(scheduleTransmitTimer_Elapsed);
            scheduleTransmitTimer.Stop();
        }

        private void scheduleTransmitTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            sendImageAsync();
        }
        // ====================== scheduleTransmitTimer: END ======================

        // MQTT Message Arrived
        private void onPublishArrived(object sender, PublishEventArgs e)
        {
            parseMessage(e);
        }

        private void parseMessage(PublishEventArgs e) 
        {
            try
            {
                if (e.Topic != null)
                {
                    if (e.Topic.StartsWith("ESL/IP/Tag/"))
                    {
                        if (e.Message == "") 
                        {
                            return;
                        }
                        JObject json = JObject.Parse(e.Message);
                        string macAddress = (string)json["Device-Address"];
                        int cmdId = (int)json["Cmd-Id"];
                        int cmdType = (int)json["Cmd-Type"];
                        int transId = (int)json["Transaction-Id"];
                        JObject param = (JObject)json["Parameter"];

                        DeviceVO device = null;
                        bool bResult = devices.TryGetValue(macAddress, out device);
                        if (!bResult) 
                        {
                            return;
                        }
                        if (cmdId == 818)
                        {
                            string imageName = (string)param["image-name"];
                            string imageCRC = (string)param["image-crc"];
                            JObject location = (JObject)param["images_location"];
                            string address = (string)location["address"];
                            string account = (string)location["account"];
                            string password = (string)location["password"];
                            sendAccepted(device, transId, CMD_ER_CODE_SUCCESS);
                            sendResult(address, account, password, imageName, imageCRC, device, transId);
                        }
                        else if (cmdId == 837)
                        { // Update Item Data Fabian
                            Console.WriteLine(DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss") + " " + device.mac);
                            sendUpdateSuccess(device, transId, CMD_ER_CODE_SUCCESS);
                        }
                    }
                    else if (e.Topic.StartsWith("wise/Tag/"))
                    {
                        JObject json = JObject.Parse(e.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private void sendUpdateSuccess(DeviceVO device, int transactionId, int errorCode)
        {
            string topic = TOPIC_ESL_REPORT;
            JObject data = new JObject();
            data.Add("Device-Address", device.mac);
            data.Add("Cmd-Id", CMD_ID_UPDATE_ITEM_RESULT);
            data.Add("Cmd-Type", CMD_TYPE_ACTION);
            data.Add("Transaction-Id", CommonUtils.generateTransId());
            JObject Parameter = new JObject();
            Parameter.Add("command-error-code", errorCode);
            Parameter.Add("transaction-id", transactionId);
            data.Add("Parameter", Parameter);
            if (device.client != null)
            {
                device.client.publish(topic, data.ToString(), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
            }
        }

        private void sendResult(string address, string account, string password, string imageName, string imageCRC, DeviceVO device, int transId) 
        {
            Thread t = new Thread(new ThreadStart(() =>
            {
                try
                {
                    Thread.Sleep(Int32.Parse(this.tb_Delay.Text) * 1000);
                    int errorCode = downloadTask(address, account, password, imageName, imageCRC);
                    // ===== 在這裡加入：下載成功後 Delay 3 秒 =====
                    Thread.Sleep(10000);
                    if (errorCode == 0)
                    {
                        sendResult(device, transId, ACT_ER_CODE_SUCCESS, CMD_ID_UPDATE_IMAGE_RESULT);
                    }
                    else if (errorCode == 1)
                    {
                        sendResult(device, transId, ACT_ER_CODE_IMAGE_NOT_FOUND, CMD_ID_UPDATE_IMAGE_RESULT);
                    }
                    else if (errorCode == 2)
                    {
                        sendResult(device, transId, ACT_ER_CODE_IMAGE_DISPLAY_CRC_ERR, CMD_ID_UPDATE_IMAGE_RESULT);
                    }
                }
                catch (Exception ex)
                {
                    utility.Logger.Instance.writeLog(ex.Message, LogType.ERROR);
                    sendResult(device, transId, ACT_ER_CODE_PANNEL_ERR, CMD_ID_UPDATE_IMAGE_RESULT);
                }
            }));
            t.Start();
        }

        private int downloadTask(string address, string account, string password, string imageName, string imageCRC) 
        {
            int bResult = 1; // 0: Success, 1: File Not Found, 2: CRC Not Match
            int retry = 0;
            while (bResult != 0 && retry < 3) 
            {
                FTPClient client = new FTPClient(address, account, password);
                string crc = client.calculateCRCforTaskFile(imageName);
                if (crc == null)
                {
                    bResult = 1;
                }
                else {
                    bool check = crc.ToUpper().Equals(imageCRC.ToUpper());
                    if (check)
                    {
                        bResult = 0;
                    }
                    else {
                        bResult = 2;
                    }
                }
                retry++;
            }
          
            return bResult;
        }

        private void sendRegister(DeviceVO device) 
        {
            string topic = TOPIC_ESL_REPORT;
            JObject data = new JObject();
            data.Add("Device-Address", device.mac);
            data.Add("Cmd-Id", CMD_ID_REGISTER);
            data.Add("Cmd-Type", 1);
            data.Add("Transaction-Id", 1071395511);
            JObject Parameter = new JObject();
            Parameter.Add("tag-type", device.model);
            Parameter.Add("rssi", device.rssi);
            Parameter.Add("epd-refresh-count", device.refreshcount);
            Parameter.Add("node-sync-period", device.nodesync);

            Parameter.Add("tx-level", 31);
            Parameter.Add("fw-version", "E132RS00XMV3002B05");
            Parameter.Add("image-page", 0);
            Parameter.Add("image-crc", "e184139b");
            Parameter.Add("max-image-page", 14);
            Parameter.Add("state-report-period", 3600);
            Parameter.Add("reason_str", "Server request");
            data.Add("Parameter", Parameter);
            if (device.client != null)
            {
                Console.WriteLine(data.ToString());
                device.client.publish(topic, data.ToString(), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
                Console.WriteLine("Register Success." + device.mac);
            }
        }

        private void sendReport(DeviceVO device) 
        {
            string topic = TOPIC_ESL_REPORT;
            JObject data = new JObject();
            data.Add("Device-Address", device.mac);
            data.Add("Cmd-Id", CMD_ID_REPORT);
            data.Add("Cmd-Type", CMD_TYPE_REPORT);
            data.Add("Transaction-Id", 61987003);
            JObject Parameter = new JObject();
            Parameter.Add("battery", device.battery);
            Parameter.Add("rssi", device.rssi);
            Parameter.Add("epd-refresh-count", device.refreshcount);
            Parameter.Add("image-page", 0);
            Parameter.Add("image-crc", "e184139b");
            Parameter.Add("alert-status", 0);
            Parameter.Add("power-source", "battery");
            Parameter.Add("carousel-mode", 0);
            Parameter.Add("watchdog-reset-count", 112);
            Parameter.Add("system_reboot_count", 54544);
            Parameter.Add("ssid", "A66-ePaper");
            Parameter.Add("ap-mac-addr", "74:fe:48:35:ee:66");
            Parameter.Add("used-page", 1);
            data.Add("Parameter", Parameter);
            if (device.client != null)
            {
                device.client.publish(topic, data.ToString(), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
                // Console.WriteLine("Report Success." + device.mac);
            }
        }

        private void sendAccepted(DeviceVO device, int transactionId, int errorCode)
        {
            string topic = TOPIC_ESL_REPORT;
            JObject data = new JObject();
            data.Add("Device-Address", device.mac);
            data.Add("Cmd-Id", CMD_ID_COMMAND_RECEIVED);
            data.Add("Cmd-Type", CMD_TYPE_ACTION);
            data.Add("Transaction-Id", CommonUtils.generateTransId());
            JObject Parameter = new JObject();
            Parameter.Add("command-error-code", errorCode);
            Parameter.Add("transaction-id", transactionId);
            data.Add("Parameter", Parameter);
            if (device.client != null)
            {
                device.client.publish(topic, data.ToString(), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
            }
        }

        private void sendResult(DeviceVO device, int transactionId, int errorCode, int cmdId)
        {
            string topic = TOPIC_ESL_REPORT;
            JObject data = new JObject();
            data.Add("Device-Address", device.mac);
            data.Add("Cmd-Id", cmdId);
            data.Add("Cmd-Type", CMD_TYPE_ACTION);
            data.Add("Transaction-Id", CommonUtils.generateTransId());
            JObject Parameter = new JObject();
            Parameter.Add("command-error-code", errorCode);
            Parameter.Add("transaction-id", transactionId);
            data.Add("Parameter", Parameter);
            if (device.client != null)
            {
                device.client.publish(topic, data.ToString(), MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE, false);
            }
        }

        //private void sendImage()
        //{
        //    utility.Logger.Instance.writeLog("Transmit Schedule Start", LogType.INFO);
        //    foreach (var item in devices)
        //    {
        //        jobThreadPool.Execute(() =>
        //        {
        //            try
        //            {
        //                DeviceVO device = item.Value;
        //                sendPush(device);
        //            }
        //            catch (Exception ex)
        //            {
        //                utility.Logger.Instance.writeLog(ex.Message, LogType.ERROR);
        //            }
        //        });
        //    }
        //}


        static SemaphoreSlim semaphore = new SemaphoreSlim(5); // 限制同時最多 5 個任務
        async Task RunTaskAsync(DeviceVO device)
        {
            await semaphore.WaitAsync();
            try
            {
                Console.WriteLine("Send image: " + device.mac);
                JObject obj = new JObject();
                obj.Add("agentid", CommonUtils.MacToAgentId(device.mac));
                obj.Add("refresh", 1);
                obj.Add("page", 0);
                obj.Add("templatename", "MeetingRoom");
                JObject bItem = new JObject();
                bItem.Add("code", "LK-201");
                bItem.Add("name", "MeetingRoom");
                bItem.Add("location", "LK-201");
                bItem.Add("content", "{\"roomID\":\"LK-201\",\"room\":\"LK-201\",\"date\":\"2019.08.02\",\"ext\":\"#8868\",\"subject\":\"meeting\",\"nextTime\":\"16:30~17:30\",\"nextExt\":\"#9362\",\"nextAppointer\":\"Ryan Ray\",\"time\":\"13:00~16:30\",\"appointer\":\"Alma Bates\",\"status\":\"BOOKED\"}");
                obj.Add("item", bItem);
                obj.Add("timeout", 4);
                sendPushImage(obj);
            }
            finally
            {
                semaphore.Release();
            }
        }

        private async Task sendImageAsync()
        {
            utility.Logger.Instance.writeLog("Transmit Schedule Start", LogType.INFO);
            //List<Task> tasks = new List<Task>();
            //foreach (var item in devices)
            //{
            //    DeviceVO device = item.Value;
            //    tasks.Add(RunTaskAsync(device));
            //}
            //await Task.WhenAll(tasks);
            //Console.WriteLine("All tasks completed");

            Console.WriteLine("Main thread started.");
            foreach (var item in devices)
            {
                DeviceVO device = item.Value;
                ThreadPool.QueueUserWorkItem(DoWork, device);
            }

            Console.WriteLine("Main thread finished queueing work.");
            Console.ReadLine(); // 等待使用者輸入避免主線程結束
        }

        void DoWork(object state)
        {
            DeviceVO device = (DeviceVO)state;
            Console.WriteLine("Send image: " + device.mac);
            JObject obj = new JObject();
            obj.Add("agentid", CommonUtils.MacToAgentId(device.mac));
            obj.Add("refresh", 1);
            obj.Add("page", 0);
            obj.Add("templatename", "MeetingRoom");
            JObject bItem = new JObject();
            bItem.Add("code", "LK-201");
            bItem.Add("name", "MeetingRoom");
            bItem.Add("location", "LK-201");
            bItem.Add("content", "{\"roomID\":\"LK-201\",\"room\":\"LK-201\",\"date\":\"2019.08.02\",\"ext\":\"#8868\",\"subject\":\"meeting\",\"nextTime\":\"16:30~17:30\",\"nextExt\":\"#9362\",\"nextAppointer\":\"Ryan Ray\",\"time\":\"13:00~16:30\",\"appointer\":\"Alma Bates\",\"status\":\"BOOKED\"}");
            obj.Add("item", bItem);
            obj.Add("timeout", 4);
            sendPushImage(obj);
        }

        public void sendPushImage(JObject data)
        {
            // Draw Image
            JObject res = req(configVO.url + "/esl/v1/tags/setImageWithData", "POST", configVO.user, configVO.password, data);
            if (res != null && (int)res["statusCode"] == 200)
            {
                JObject obj = (JObject)res["result"];
                string transId = (string)obj["transaction_id"];
                string status = (string)obj["status"];
                string agentid = (string)data["agentid"];
                if ("set image okay".Equals(status))
                {
                    lock (lockNumSuccess)
                    {
                        numSuccess++;
                    }
                    modifyUI(this.labSuccess, numSuccess);
                }
                else {
                    lock (lockNumFailure)
                    {
                        numFailure++;
                    }
                    modifyUI(this.labFailure, numFailure);
                }
                Console.WriteLine(transId);
                Console.WriteLine(status);
                Console.WriteLine(agentid);
                getStatus(agentid);
            }
        }

        public void getStatus(string agentid) 
        {
            JObject res = req(configVO.url + "/esl/v1/tags/tag/?agentid=" + agentid, "GET", configVO.user, configVO.password, new JObject());
            if (res != null && (int)res["statusCode"] == 200)
            {
                JObject obj = (JObject)res["result"];
            }
        }

        private void sendPushImages(List<DeviceVO> list)
        {
            // Draw Image
            JObject data = new JObject();
            JArray transmit = new JArray();
            foreach (DeviceVO device in list) 
            {
                JObject obj = new JObject();
                obj.Add("agentid", CommonUtils.MacToAgentId(device.mac));
                obj.Add("refresh", 1);
                obj.Add("page", 0);
                transmit.Add(obj);
            }
            data.Add("transmit", transmit);


            JObject res = req(configVO.url + "/esl/v1/tags/setBatchImage", "POST", configVO.user, configVO.password, data);
            if (res != null && (int)res["statusCode"] == 200)
            {
                JObject obj = (JObject)res["result"];
                bool result = (bool)obj["result"];
                if (result) 
                {
                    JArray transaction = (JArray)obj["transaction"];
                    for (int i = 0; i < transaction.Count; i++) 
                    {
                        string transId = (string)transaction[i]["transaction_id"];
                        string agentid = (string)transaction[i]["agentid"];
                        string mac = CommonUtils.AgentIdToMac(agentid);

                        jobs.Add(transId, mac);
                        lock (lockNumJobs)
                        {
                            numJobs++;
                        }
                        modifyUI(this.labStart, numJobs);
                        utility.Logger.Instance.writeLog("[Draw Image] Transaction_ID: " + transId + " MAC: " + mac, LogType.DEBUG);
                        EventLogger.Instance.writeLog(mac, transId, EventType.SENT, "Command Sent");
                    }

                    JArray missing_tags = (JArray)obj["missing_tags"];
                    for (int i = 0; i < missing_tags.Count; i++)
                    {
                        string agentid = (string)transaction[i];
                        string mac = CommonUtils.AgentIdToMac(agentid);

                        lock (lockNumFailure)
                        {
                            numFailure++;
                        }
                        modifyUI(this.labFailure, numFailure);
                    }
                }
            }
        }

        private void sendPush(DeviceVO device) 
        {
            // Draw Image
            JObject data = new JObject();
            data.Add("agentid", CommonUtils.MacToAgentId(device.mac));
            data.Add("refresh", 1);
            data.Add("page", 0);
            JObject res = req(configVO.url + "/esl/v1/tags/setImage", "POST", configVO.user, configVO.password, data);
            if (res != null && (int)res["statusCode"] == 200)
            {
                JObject obj = (JObject)res["result"];
                string status = (string)obj["status"];
                if (status == "setting image") 
                { 
                    string transId = (string) obj["transaction_id"];
                    jobs.Add(transId, device.mac);
                    lock (lockNumJobs) 
                    {
                        numJobs++;
                    }
                    modifyUI(this.labStart, numJobs);
                    utility.Logger.Instance.writeLog("[Draw Image] Transaction_ID: " + transId + " MAC: " + device.mac, LogType.DEBUG);
                    EventLogger.Instance.writeLog(device.mac, transId, EventType.SENT, "Command Sent");
                }
                else
                {
                    lock (lockNumFailure)
                    {
                        numFailure++;
                    }
                    modifyUI(this.labFailure, numFailure);
                }
            } else
            {
                lock (lockNumFailure)
                {
                    numFailure++;
                }
                modifyUI(this.labFailure, numFailure);
            }
        }

        // API method: HttpWebRequest timeout 100 seconds (Default)
        private JObject req(string url, string method, string account, string password, JObject data)
        {
            JObject jsonObject = null;
            HttpWebResponse resp;
            try
            {
                HttpWebRequest req = WebRequest.Create(url) as HttpWebRequest;
                string privilege = string.Format("{0}:{1}", account, password);
                byte[] bytes = System.Text.Encoding.GetEncoding("utf-8").GetBytes(privilege);
                string auth = "Basic " + Convert.ToBase64String(bytes);
                req.Headers.Add("Authorization", auth);
                req.Accept = "application/json";
                req.ContentType = "application/json";  // Content-Type: application/json
                req.Method = method;

                if (data.Properties().Count() > 0)
                {
                    StringBuilder paramz = new StringBuilder();
                    paramz.Append(data);
                    byte[] formData = UTF8Encoding.UTF8.GetBytes(paramz.ToString());
                    req.ContentLength = formData.Length;
                    using (Stream post = req.GetRequestStream())
                    {
                        post.Write(formData, 0, formData.Length);
                    }
                }

                // Response:
                resp = (HttpWebResponse)req.GetResponse();
                if (resp != null)
                {
                    JObject obj = new JObject();
                    switch (resp.StatusCode)
                    {
                        case HttpStatusCode.OK:
                            StreamReader reader = new StreamReader(resp.GetResponseStream());
                            string result = reader.ReadToEnd(); // Response-body (Success)
                            obj = new JObject();
                            obj.Add("statusCode", (int)resp.StatusCode);
                            obj.Add("result", JObject.Parse(result));
                            jsonObject = obj;
                            break;
                        default:
                            reader = new StreamReader(resp.GetResponseStream());
                            result = reader.ReadToEnd(); // Response-body (Error)
                            obj = new JObject();
                            obj.Add("statusCode", (int)resp.StatusCode);
                            obj.Add("result", JObject.Parse(result));
                            jsonObject = obj;
                            utility.Logger.Instance.writeLog(result, LogType.ERROR);
                            break;
                    }
                    resp.Close();
                }
            }
            catch (WebException ex)
            {
                resp = ex.Response as HttpWebResponse;
                if (resp != null)
                {
                    JObject obj = new JObject();
                    switch (resp.StatusCode)
                    {
                        case HttpStatusCode.OK:
                            StreamReader reader = new StreamReader(resp.GetResponseStream());
                            string result = reader.ReadToEnd(); // Response-body (Success)
                            obj.Add("statusCode", (int)resp.StatusCode);
                            obj.Add("result", JObject.Parse(result));
                            jsonObject = obj;
                            break;
                        default:
                            reader = new StreamReader(resp.GetResponseStream());
                            result = reader.ReadToEnd(); // Response-body (Error)
                            JObject tmp = new JObject();
                            try
                            { // Method 405時，可能會發生無法解析
                                tmp = JObject.Parse(result);
                            }
                            catch (Exception e)
                            {
                            }
                            obj.Add("statusCode", (int)resp.StatusCode);
                            obj.Add("result", tmp);
                            jsonObject = obj;
                            utility.Logger.Instance.writeLog(result, LogType.ERROR);
                            break;
                    }
                    resp.Close();
                }
            }
            catch (Exception ex)
            {
                utility.Logger.Instance.writeLog(ex.Message, LogType.ERROR);
            }

            return jsonObject;
        }

        private static readonly HttpClient httpClient = new HttpClient();
        private async Task<JObject> ReqAsync(string url, string method, string account, string password, JObject data)
        {
            JObject result = new JObject();
            try
            {
                string privilege = $"{account}:{password}";
                string auth = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(privilege));
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                httpClient.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                HttpRequestMessage request = new HttpRequestMessage(new HttpMethod(method), url);
                if (data != null && data.Properties().Any())
                {
                    request.Content = new StringContent(data.ToString(), Encoding.UTF8, "application/json");
                }

                HttpResponseMessage response = await httpClient.SendAsync(request);
                string content = await response.Content.ReadAsStringAsync();

                result["statusCode"] = (int)response.StatusCode;
                try
                {
                    result["result"] = JObject.Parse(content);
                }
                catch
                {
                    result["result"] = content;
                }
            }
            catch (Exception ex)
            {
                utility.Logger.Instance.writeLog(ex.Message, LogType.ERROR);
            }

            return result;
        }

        private void modifyUI(Label label, Int64 number)
        {
            label.InvokeIfRequired(() => {
                label.Text = string.Format("{0:n0}", number);
            });
        }


        private void tbDevStart_KeyPress(object sender, KeyPressEventArgs e)
        {
            // e.KeyChar == (Char)48 ~ 57 -----> 0~9
            // e.KeyChar == (Char)8 -----------> Backpace
            // e.KeyChar == (Char)13-----------> Enter
            if (e.KeyChar == (Char)48 || e.KeyChar == (Char)49 ||
               e.KeyChar == (Char)50 || e.KeyChar == (Char)51 ||
               e.KeyChar == (Char)52 || e.KeyChar == (Char)53 ||
               e.KeyChar == (Char)54 || e.KeyChar == (Char)55 ||
               e.KeyChar == (Char)56 || e.KeyChar == (Char)57 ||
               e.KeyChar == (Char)13 || e.KeyChar == (Char)8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void tbDevEnd_KeyPress(object sender, KeyPressEventArgs e)
        {
            // e.KeyChar == (Char)48 ~ 57 -----> 0~9
            // e.KeyChar == (Char)8 -----------> Backpace
            // e.KeyChar == (Char)13-----------> Enter
            if (e.KeyChar == (Char)48 || e.KeyChar == (Char)49 ||
               e.KeyChar == (Char)50 || e.KeyChar == (Char)51 ||
               e.KeyChar == (Char)52 || e.KeyChar == (Char)53 ||
               e.KeyChar == (Char)54 || e.KeyChar == (Char)55 ||
               e.KeyChar == (Char)56 || e.KeyChar == (Char)57 ||
               e.KeyChar == (Char)13 || e.KeyChar == (Char)8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void tbRegisterInterval_KeyPress(object sender, KeyPressEventArgs e)
        {
            // e.KeyChar == (Char)48 ~ 57 -----> 0~9
            // e.KeyChar == (Char)8 -----------> Backpace
            // e.KeyChar == (Char)13-----------> Enter
            if (e.KeyChar == (Char)48 || e.KeyChar == (Char)49 ||
               e.KeyChar == (Char)50 || e.KeyChar == (Char)51 ||
               e.KeyChar == (Char)52 || e.KeyChar == (Char)53 ||
               e.KeyChar == (Char)54 || e.KeyChar == (Char)55 ||
               e.KeyChar == (Char)56 || e.KeyChar == (Char)57 ||
               e.KeyChar == (Char)13 || e.KeyChar == (Char)8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void tbTranInterval_KeyPress(object sender, KeyPressEventArgs e)
        {
            // e.KeyChar == (Char)48 ~ 57 -----> 0~9
            // e.KeyChar == (Char)8 -----------> Backpace
            // e.KeyChar == (Char)13-----------> Enter
            if (e.KeyChar == (Char)48 || e.KeyChar == (Char)49 ||
               e.KeyChar == (Char)50 || e.KeyChar == (Char)51 ||
               e.KeyChar == (Char)52 || e.KeyChar == (Char)53 ||
               e.KeyChar == (Char)54 || e.KeyChar == (Char)55 ||
               e.KeyChar == (Char)56 || e.KeyChar == (Char)57 ||
               e.KeyChar == (Char)13 || e.KeyChar == (Char)8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }


        private void btnTranStart_Click(object sender, EventArgs e)
        {
            this.btnTranStart.Enabled = false;
            this.btnTranStop.Enabled = true;

            sendImageAsync();

            // Check at startup
            int interval = Int32.Parse(this.tbTranInterval.Text);
            scheduleTransmitTimer = new System.Timers.Timer(1000 * 60 * interval);
            scheduleTransmitTimerStop();
            scheduleTransmitTimerStart();
        }

        private void btnTranStop_Click(object sender, EventArgs e)
        {
            this.btnTranStart.Enabled = true;
            this.btnTranStop.Enabled = false;
            scheduleTransmitTimerStop();
        }

        private void btnTranTest_Click(object sender, EventArgs e)
        {
            sendImageAsync();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string text = "";
            ICollection key = jobs.Keys;
            foreach (string k in key)
            {
                text += (k + ",");
            }
            MessageBox.Show(text, "Transaction ID", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cbModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.EPD_MODEL = this.cbModel.SelectedItem.ToString();
            this.btnBind.Enabled = false;
            getData();
        }

        private void cbTemplate_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.btnBind.Enabled = false;
            string template = this.cbTemplate.SelectedItem.ToString();
            string itemgroup = null;
            templateMap.TryGetValue(template, out itemgroup);
            if (itemgroup != null) 
            {
                this.cbItem.Items.Clear();
                bool check = false;
                JObject res = req(configVO.url + "/esl/v1/items/name/" + itemgroup + "?pageSize=99999&no=1&_=" + DateTime.Now.Millisecond, "GET", configVO.user, configVO.password, new JObject());
                if (res != null && (int)res["statusCode"] == 200)
                {
                    JObject result = (JObject)res["result"];
                    JArray items = (JArray)result["items"];
                    for (int i = 0; i < items.Count; i++)
                    {
                        this.cbItem.Items.Add((string)items[i]["code"]);
                        check = true;
                    }
                    if (check) 
                    {
                        this.cbItem.SelectedIndex = 0;
                        this.btnBind.Enabled = true;
                    }
                }
            }
        }

        private void btnBind_Click(object sender, EventArgs e)
        {
            int startNo = Int32.Parse(this.tbDevStart.Text);
            int endNo = Int32.Parse(this.tbDevEnd.Text);
            JArray bindings = new JArray();
            for (int i = startNo; i <= endNo; i++)
            {
                string mac = CommonUtils.generateMac(i);
                string agentid = CommonUtils.MacToAgentId(mac);
                JObject d = new JObject();
                d.Add("agentid", agentid);
                d.Add("itemcode", this.cbItem.SelectedItem.ToString());
                d.Add("templatename", this.cbTemplate.SelectedItem.ToString());
                bindings.Add(d);
            }
            JObject data = new JObject();
            data.Add("bindings", bindings);
            JObject res = req(configVO.url + "/esl/v1/tags/setBindings", "POST", configVO.user, configVO.password, data);
            if (res != null && (int)res["statusCode"] == 200)
            {
                Console.WriteLine(res);  
            }
        }
    }

    //擴充方法
    public static class Extension
    {
        //非同步委派更新UI
        public static void InvokeIfRequired(this Control control, MethodInvoker action)
        {
            if (control == null) return;
            else if (control.InvokeRequired)//在非當前執行緒內 使用委派
            {
                control.Invoke(action);
            }
            else
            {
                action();
            }
        }
    }
}