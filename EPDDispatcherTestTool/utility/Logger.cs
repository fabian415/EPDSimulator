using System;
using System.IO;
using System.Threading;

namespace EPDDispatcherTestTool.utility
{
    public sealed class Logger
    {
        private static volatile Logger instance = null; // 加上了 volatile 修飾詞來避免編譯器最佳化導致真正初始化 instance 前就被其他執行緒取用。
        private static object syncObj = new Object();
        private static string LOG_FOLDER = "log";
        private string rootPath = null;
        public static Logger Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncObj)
                    {
                        if (instance == null)
                        {
                            instance = new Logger();
                        }
                    }
                }
                return instance;
            }
        }

        private Logger()
        {
            rootPath = Directory.GetCurrentDirectory(); // Get the current directory
        }

        // Write logs
        public void writeLog(string text, LogType type)
        {
            string level = "";
            switch (type)
            {
                case LogType.INFO:
                    level = "[INFO] ";
                    break;
                case LogType.WARN:
                    level = "[WARN] ";
                    break;
                case LogType.ERROR:
                    level = "[ERROR] ";
                    break;
                case LogType.DEBUG:
                    level = "[DEBUG] ";
                    break;
                default:
                    level = "[UNKNOWN] ";
                    break;
            }

            string logpath = Path.Combine(rootPath, LOG_FOLDER);
            bool notWrite = true;
            while (notWrite) 
            {
                try
                {
                    if (!Directory.Exists(logpath))
                    {
                        DirectoryInfo di = Directory.CreateDirectory(logpath);
                    }

                    using (StreamWriter w = File.AppendText(Path.Combine(logpath, System.DateTime.Now.ToString("yyyy-MM-dd") + "_EPD_Dispatcher_Test_Tool_Log.txt")))
                    {
                        w.WriteLine(System.DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + " " + level + text);
                        notWrite = false;
                    }
                }
                catch (Exception e)
                {
                    if (e.GetType() == new IOException().GetType())
                    {
                        Thread.Sleep(100);
                    }
                    else {
                        Console.WriteLine(e);
                        notWrite = false;
                    }
                }
            }
        }
    }
    public enum LogType
    {
        INFO = 0,
        WARN = 1,
        ERROR = 2,
        DEBUG = 3
    }
}
