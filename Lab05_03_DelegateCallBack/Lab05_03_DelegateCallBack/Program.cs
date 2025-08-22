namespace Lab05_02_DelegateCallBack
{

    public delegate void WorkCompletedCallBack(string result);
    class Program
    {

        static void CallBackFunction(string result)
        {
            Console.WriteLine(result);
        }

        static void CallBackFunction2(string result)
        {
            Console.WriteLine("CallBackFunction2:" + result);
        }

        static void Main(string[] args)
        {
            //Helper.CallBack = CallBackFunction;
            //Helper.CallBack = CallBackFunction2;
            Helper.CallBack += CallBackFunction;
            Helper.CallBack += CallBackFunction2;
            Helper.DoWork();
            Helper.DoWork();
            Helper.DoWork();
        }
    }
}
