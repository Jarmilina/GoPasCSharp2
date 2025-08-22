using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileDownloaderCallBack
{
    class FileDownloader
    {
        public delegate void DownloadCompletedCallback(int fileSize);
        public void DownloadFile(string fileUrl, DownloadCompletedCallback calllback)
        {
            Console.WriteLine($"Starting download from {fileUrl}...");
            //Simulate file size between 1 KB and 10 KB
            int fileSize = new Random().Next(1_000, 10_000);
            //Simulate download delay
            Thread.Sleep(fileSize);
            calllback.Invoke(fileSize);
        }
    }
}
