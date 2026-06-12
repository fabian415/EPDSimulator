using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace EPDDispatcherTestTool.utility
{
    sealed class FileUtil
    {
        private string rootPath = null;
        private string picPath = null;
        private static volatile FileUtil instance = null;
        private static object syncObj = new Object();

        public static FileUtil Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncObj)
                    {
                        if (instance == null)
                        {
                            instance = new FileUtil();
                        }
                    }
                }
                return instance;
            }
        }

        private FileUtil()
        {
            rootPath = Directory.GetCurrentDirectory(); // Get the current directory
            picPath = rootPath + "/pictures/";
        }

        public bool copyFile(string source)
        {
            bool bResult = false;
            try
            {
                if (!Directory.Exists(picPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(picPath);
                }
                string dest = Path.Combine(picPath, Path.GetFileName(source));
                File.Copy(source, dest);
                bResult = true;
            }
            catch (Exception e)
            {
                Logger.Instance.writeLog("copy file error: " + e.Message, LogType.ERROR);
                bResult = false;
            }
            return bResult;
        }

        public Bitmap loadFile(string fileName)
        {
            Bitmap bitmap = null;
            try
            {
                if (!Directory.Exists(picPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(picPath);
                }
                string dest = Path.Combine(picPath, fileName);
                // bitmap = (Bitmap) CreateNonIndexedImage(dest);
                bitmap = (Bitmap)Image.FromFile(dest);
            }
            catch (Exception e)
            {
                Logger.Instance.writeLog("load file error: " + e.Message, LogType.ERROR);
            }

            return bitmap;
        }

        private Image CreateNonIndexedImage(string path)
        {
            using (var sourceImage = Image.FromFile(path))
            {
                var targetImage = new Bitmap(sourceImage.Width, sourceImage.Height, PixelFormat.Format32bppArgb);
                using (var canvas = Graphics.FromImage(targetImage))
                {
                    canvas.DrawImageUnscaled(sourceImage, 0, 0);
                }
                return targetImage;
            }
        }

        public bool deleteFile(string fileName)
        {
            bool bResult = false;
            try
            {
                if (!Directory.Exists(picPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(picPath);
                }
                string dest = Path.Combine(picPath, fileName);

                if (File.Exists(dest))
                {
                    File.Delete(dest);
                    bResult = true;
                }
            }
            catch (Exception e)
            {
                Logger.Instance.writeLog("delete file error: " + e.Message, LogType.ERROR);
                bResult = false;
            }

            return bResult;
        }

        public List<string> getFiles()
        {
            List<string> results = new List<string>();
            try
            {
                if (!Directory.Exists(picPath))
                {
                    DirectoryInfo di = Directory.CreateDirectory(picPath);
                }
                string[] fileEntries = Directory.GetFiles(picPath);
                foreach (string filePath in fileEntries)
                {
                    results.Add(filePath);
                }
            }
            catch (Exception e)
            {
                Logger.Instance.writeLog("list file error: " + e.Message, LogType.ERROR);
            }
            return results;
        }

    }
}
