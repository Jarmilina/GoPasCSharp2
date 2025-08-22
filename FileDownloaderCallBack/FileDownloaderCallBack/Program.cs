using FileDownloaderCallBack;

void OnDownloadCompleted(int fileSize)
{
    Console.WriteLine($"File downloaded in {fileSize} seconds");
}

var fileDownloader = new FileDownloader();
fileDownloader.DownloadFile("www", OnDownloadCompleted);