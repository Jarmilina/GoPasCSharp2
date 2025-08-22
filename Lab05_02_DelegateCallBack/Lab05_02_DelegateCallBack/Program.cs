namespace Lab05_02_DelegateCallBack
{

    public delegate void WorkCompletedCallBack(string result);
    class Program
    {

        static void CallBackFunction(string result)
        {
            Console.WriteLine(result);
        }

        static void Main(string[] args)
        {
            Helper.CallBack = CallBackFunction;
            Helper.DoWork();
        }
    }
}
