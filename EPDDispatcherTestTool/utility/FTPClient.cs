using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;

namespace EPDDispatcherTestTool.utility
{
    class FTPClient
    {
        private string address;
        private string user;
        private string password;
        public static int MAX_RETRY_UPLOAD = 3;
        public static int MAX_RETRY_DOWNLOAD = 3;

        public FTPClient(string address, string user, string password)
        {
            this.address = address;
            this.user = user;
            this.password = password;
        }

        public bool testConnection()
        {
            bool isConnected = false;
            FtpWebResponse response = null;
            try
            {
                WebRequest request = WebRequest.Create(this.address);
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(user, password);
                response = (FtpWebResponse)request.GetResponse();
                isConnected = true;
            }
            catch (Exception ex)
            {
                Logger.Instance.writeLog("Test FTP Connection Error! " + ex.Message, LogType.ERROR);
            }
            finally
            {
                if (response != null)
                    response.Close();
            }

            return isConnected;
        }


        // image-related methods -- START
        public void uploadImageFile(string filePath, string fileName)
        {
            string From = filePath;
            string To = this.address + fileName;

            using (WebClient client = new WebClient())
            {
                client.Credentials = new NetworkCredential(user, password);
                client.UploadFile(To, WebRequestMethods.Ftp.UploadFile, From);
            }
        }
        public void uploadImageFile(byte[] fileData, string fileName)
        {
            Stream requestStream = null;
            FtpWebResponse response = null;

            string filePath = this.address + fileName;
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(filePath);
                request.Method = WebRequestMethods.Ftp.UploadFile;
                request.Credentials = new System.Net.NetworkCredential(user, password);
                requestStream = request.GetRequestStream();
                requestStream.Write(fileData, 0, fileData.Length);
                requestStream.Flush();
                //response = (FtpWebResponse) request.GetResponse();
                //Console.WriteLine(response.StatusDescription);
            }
            catch (Exception ex)
            {
                Logger.Instance.writeLog("Upload Image File Error! " + ex.Message, LogType.ERROR);
            }
            finally
            {
                if (requestStream != null)
                    requestStream.Close();
                if (response != null)
                    response.Close();
            }
        }

        //public void uploadImageFile(Bitmap image, string fileName, ImageFormat format) 
        //{
        //    MemoryStream sourceStream = null;
        //    Stream requestStream = null;
        //    FtpWebResponse response = null;
        //    try
        //    {
        //        FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(this.host + FTP_DIRECTORY_IMAGES + fileName);
        //        ftpRequest.Method = WebRequestMethods.Ftp.UploadFile;
        //        ftpRequest.Credentials = new NetworkCredential(user, password);

        //        byte[] fileContents;
        //        sourceStream = new MemoryStream();
        //        Graphics graphics = Graphics.FromImage(image as Image);
        //        graphics.CopyFromScreen(0, 0, 0, 0, image.Size);
        //        image.Save(sourceStream, format);
        //        fileContents = sourceStream.ToArray();

        //        ftpRequest.ContentLength = fileContents.Length;

        //        requestStream = ftpRequest.GetRequestStream();
        //        requestStream.Write(fileContents, 0, fileContents.Length);

        //        response = (FtpWebResponse)ftpRequest.GetResponse();
        //        Console.WriteLine($"Upload File Complete, status {response.StatusDescription}");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }
        //    finally {
        //        if (sourceStream != null)
        //            sourceStream.Close();
        //        if (requestStream != null)
        //            requestStream.Close();
        //        if (response != null)
        //            response.Close();
        //    }
        //}

        public List<string> listImageFiles()
        {
            FtpWebResponse response = null;
            StreamReader streamReader = null;
            List<string> directories = new List<string>();

            try
            {
                FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(this.address);
                ftpRequest.Credentials = new NetworkCredential(user, password);
                ftpRequest.Method = WebRequestMethods.Ftp.ListDirectory;
                response = (FtpWebResponse)ftpRequest.GetResponse();
                streamReader = new StreamReader(response.GetResponseStream());

                string line = streamReader.ReadLine();
                while (!string.IsNullOrEmpty(line))
                {
                    var lineArr = line.Split('/');
                    line = lineArr[lineArr.Count() - 1];
                    directories.Add(line);
                    line = streamReader.ReadLine();
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.writeLog("List Image Files Error! " + ex.Message, LogType.ERROR);
            }
            finally
            {
                if (streamReader != null)
                    streamReader.Close();
                if (response != null)
                    response.Close();
            }
            return directories;
        }

        public bool deleteImageFile(string fileName)
        {
            bool result = false;
            if (fileName == null) return result;

            FtpWebResponse response = null;
            string filePath = this.address + fileName;
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(filePath);
                request.Method = WebRequestMethods.Ftp.DeleteFile;
                request.Credentials = new System.Net.NetworkCredential(user, password);
                response = (FtpWebResponse)request.GetResponse();
                result = true;
            }
            catch (Exception ex)
            {
                Logger.Instance.writeLog("Delete Image File Error! " + ex.Message, LogType.ERROR);
            }
            finally
            {
                if (response != null)
                    response.Close();
            }

            return result;
        }

        public Bitmap downloadImageFile(string fileName)
        {
            if (fileName == null) return null;
            FtpWebResponse response = null;
            Stream responseStream = null;
            Bitmap bm = null;

            string filePath = this.address + fileName;
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(filePath);
                request.Method = WebRequestMethods.Ftp.DownloadFile;
                request.Credentials = new System.Net.NetworkCredential(user, password);
                response = (FtpWebResponse)request.GetResponse();
                responseStream = response.GetResponseStream();
                bm = new Bitmap(responseStream, false);
            }
            catch (Exception ex)
            {
                Logger.Instance.writeLog("Download Image File Error! " + ex.Message, LogType.ERROR);
            }
            finally
            {
                if (responseStream != null)
                    responseStream.Dispose();
                if (response != null)
                    response.Close();
            }
            return bm;
        }
        // image-related methods -- END

        // task-related methods -- START


        public string calculateCRCforTaskFile(string fileName)
        {
            var hash = String.Empty;
            if (fileName == null) return hash;

            int retry = 0;
            bool bResult = false;
            string error = "";
            FtpWebResponse response = null;
            Stream responseStream = null;
            string filePath = this.address + fileName;
            while (!bResult && retry < MAX_RETRY_DOWNLOAD)
            {
                try
                {
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(filePath);
                    request.Method = WebRequestMethods.Ftp.DownloadFile;
                    request.Credentials = new System.Net.NetworkCredential(user, password);
                    response = (FtpWebResponse)request.GetResponse();
                    responseStream = response.GetResponseStream();
                    bResult = true;
                    var crc32 = new Crc32();
                    foreach (byte b in crc32.ComputeHash(responseStream))
                        hash += b.ToString("x2").ToLower();
                }
                catch (Exception ex)
                {
                    retry++;
                    error = ex.Message;
                    
                }
                finally
                {
                    if (responseStream != null)
                        responseStream.Dispose();
                    if (response != null)
                        response.Close();
                }
            }
            if (!bResult) 
            {
                Logger.Instance.writeLog(error, LogType.ERROR);
            }

            return hash;
        }
        // task-related methods -- END
    }
}
