using EPDDispatcherTestTool.model;
using Newtonsoft.Json;
using System;
using System.IO;

namespace EPDDispatcherTestTool.utility
{
    sealed class Config
    {
        private static volatile Config instance = null; // 加上了 volatile 修飾詞來避免編譯器最佳化導致真正初始化 instance 前就被其他執行緒取用。
        private static object syncObj = new Object();
        public static string ROOT_PATH = Environment.GetEnvironmentVariable("EPD_DISPATCHER_PATH");
        private string rootPath = null;

        public static Config Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncObj)
                    {
                        if (instance == null)
                        {
                            instance = new Config();
                        }
                    }
                }
                return instance;
            }
        }

        private Config()
        {
            rootPath = Directory.GetCurrentDirectory(); // Get the current directory
        }

        public ConfigVO read()
        {
            ConfigVO configVO = null;
            string configPath = rootPath + Path.DirectorySeparatorChar + "config";
            try
            {
                if (!Directory.Exists(configPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(configPath);
                }
                // Read the Config file
                using (StreamReader r = new StreamReader(configPath + Path.DirectorySeparatorChar + "config.json"))
                {
                    var json = r.ReadToEnd();
                    configVO = JsonConvert.DeserializeObject<ConfigVO>(json);
                    Logger.Instance.writeLog("Read Config Success.", LogType.INFO);
                }
            }
            catch (Exception e)
            {
                Logger.Instance.writeLog("Read Config Failure. Error: " + e.Message, LogType.ERROR);
            }
            return configVO;
        }

        public string readSystemVersion()
        {
            string str = "";
            string configPath = ROOT_PATH;
            try
            {
                if (!Directory.Exists(configPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(configPath);
                }
                // Read the Config file
                using (StreamReader r = new StreamReader(configPath + Path.DirectorySeparatorChar + "VERSION.txt"))
                {
                    str = r.ReadToEnd();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return str;
        }
    }
}
