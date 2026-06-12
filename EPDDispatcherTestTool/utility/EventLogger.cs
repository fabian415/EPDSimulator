using System;
using System.IO;
using System.Threading;

namespace EPDDispatcherTestTool.utility
{
    public sealed class EventLogger
    {
        private static volatile EventLogger instance = null; // 加上了 volatile 修飾詞來避免編譯器最佳化導致真正初始化 instance 前就被其他執行緒取用。
        private static object syncObj = new Object();
        private static string LOG_FOLDER = "log";
        private string rootPath = null;
        public static EventLogger Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncObj)
                    {
                        if (instance == null)
                        {
                            instance = new EventLogger();
                        }
                    }
                }
                return instance;
            }
        }

        private EventLogger()
        {
            rootPath = Directory.GetCurrentDirectory(); // Get the current directory
        }

        // Write logs
        public void writeLog(string mac, string transId, EventType type, string message)
        {
            string logpath = Path.Combine(rootPath, LOG_FOLDER);
            bool notWrite = true;
            while (notWrite)
            {
                try
                {
                    string level = "";
                    switch (type)
                    {
                        case EventType.SENT:
                            level = "Transmit Image Sent";
                            break;
                        case EventType.ACCEPTED:
                            level = "Transmit Image Accepted";
                            break;
                        case EventType.SUCCESS:
                            level = "Transmit Image Success";
                            break;
                        case EventType.ERROR:
                            level = "Transmit Image Error";
                            break;
                        default:
                            level = "-";
                            break;
                    }

                    if (!Directory.Exists(logpath))
                    {
                        DirectoryInfo di = Directory.CreateDirectory(logpath);
                    }
                    String filePath = Path.Combine(logpath, "EventLogs.csv");
                    if (!File.Exists(filePath)) 
                    {
                        using (StreamWriter w = File.AppendText(filePath))
                        {
                            w.WriteLine("mac,type,transaction_id,time,extended_message");
                        }
                    }

                    using (StreamWriter w = File.AppendText(filePath))
                    {
                        w.WriteLine(String.Format("{0},{1},{2},{3},{4}", mac, level, transId, System.DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), message));
                        notWrite = false;
                    }
                }
                catch (Exception e)
                {
                    if (e.GetType() == new IOException().GetType())
                    {
                        Thread.Sleep(100);
                    }
                    else
                    {
                        Console.WriteLine(e);
                        notWrite = false;
                    }
                }
            }
        }

        public void deleteFile() 
        {
            string logpath = Path.Combine(rootPath, LOG_FOLDER);
            if (!Directory.Exists(logpath))
            {
                DirectoryInfo di = Directory.CreateDirectory(logpath);
            }
            String filePath = Path.Combine(logpath, "EventLogs.csv");
            if (!File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    public enum EventType
    {
        SENT = 0,
        ACCEPTED = 1,
        SUCCESS = 2,
        ERROR = 3
    }
}
