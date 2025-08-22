using RM = Lab11_01_ResourceManagement;

class Program
{
    static void Main(string[] args)
    {
        //RM.FileStream fileStream = new RM.FileStream();

        //try
        //{
        //    fileStream.Open();
        //    //doing something with stream
        //    throw new Exception("Invalid FileStream operation");
        //}
        //finally
        //{
        //if (fileStream != null)
        //{
        //    fileStream.Close();
        //}
        //if (fileStream != null)
        //{
        //    ((IDisposable)fileStream).Dispose();
        //}
        //}

        //using (RM.FileStream fileStream = new RM.FileStream())
        //    {
        //        fileStream.Open();
        //        //doing something with stream
        //        throw new Exception("Invalid FileStream operation");
        //    }


        //Ex116
        RM.FileStream fileStream = new RM.FileStream();
        fileStream.Open();
        //doing something with stream
        fileStream.Close();
    }
}