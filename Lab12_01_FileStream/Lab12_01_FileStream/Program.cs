using System.IO;

class Program
{
    static void Main(string[] args)
    {
        //string myDocPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        //string filePathAndName = System.IO.Path.Combine(myDocPath, "data.bin");
        ////FileStream fs = new FileStream("C:\\data.bin", FileMode.Create, FileAccess.Write);
        //FileStream fs = new FileStream(filePathAndName, FileMode.Create, FileAccess.Write);
        //try
        //{
        //    Console.WriteLine("CanRead: {0}, CanWrite: {1}, CanSeek: {2}, CanTimeout: {3}",
        //        fs.CanRead, fs.CanWrite, fs.CanSeek, fs.CanTimeout);
        //}
        //finally
        //{
        //    fs.Close();
        //}


        //using (FileStream fs = new FileStream(filePathAndName, FileMode.Create, FileAccess.Write)) 
        //{
        //    BinaryWriter bw = new BinaryWriter(fs);
        //    bw.Write(10);
        //    bw.Write("Hello");
        //    bw.Write(true);
        //    fs.Flush();
        //};

        //using (FileStream fs = new FileStream(filePathAndName, FileMode.Open, FileAccess.Read))
        //{
        //    BinaryReader br = new BinaryReader(fs);
        //    Console.WriteLine(br.ReadInt32());
        //    Console.WriteLine(br.ReadString());
        //    Console.WriteLine(br.ReadBoolean());
        //};

        //using (MemoryStream fs = new MemoryStream())
        //{
        //    BinaryWriter bw = new BinaryWriter(fs);
        //    bw.Write(10);
        //    bw.Write("Hello");
        //    bw.Write(true);

        //    fs.Flush();
        //    fs.Position = 0;

        //    BinaryReader br = new BinaryReader(fs);
        //    Console.WriteLine(br.ReadInt32());
        //    Console.WriteLine(br.ReadString());
        //    Console.WriteLine(br.ReadBoolean());
        //};

        //Ex 1222
        //string myDocPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        //string filePathAndName = Path.ChangeExtension(myDocPath, "txt");

        //using(StreamWriter sw = new StreamWriter(filePathAndName))
        //{
        //    sw.Write(true);
        //    sw.Write(";");
        //    sw.Write(1234);
        //    sw.Write(";");
        //    sw.Write("Hi");
        //    sw.Write(";");
        //}

        //using (StreamReader sr = new StreamReader(filePathAndName))
        //{
        //    Console.WriteLine(sr.ReadLine());
        //}

        //Ex123
        string myDocPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string filePathAndName = System.IO.Path.Combine(myDocPath, "dataUTF8.txt");
        using (FileStream fs = new FileStream(filePathAndName, FileMode.Create, FileAccess.Write))
        {
            //System.Text.Encoding encoding = System.Text.Encoding.GetEncoding("Windows-1250");//.Net Framework
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance); //.Net Core
            System.Text.Encoding encoding = System.Text.Encoding.GetEncoding("Windows-1250"); //.Net Core
            using (StreamWriter sw = new StreamWriter(fs, encoding))
            {
                Console.WriteLine("The too-yellow horse whinnied devilish odes.");
            }
            BinaryReader br = new BinaryReader(fs);
        };
    }
}