class Program
{
    static void Main(string[] arg)
    {
        //int index = 0;
        //Console.WriteLine("Hello" + index);
        List<MyDelegate> funcList = new List<MyDelegate>();
        //List<Action> list = new List<Action>();

        for (int i = 0; i < 100; i++)
        {
            int index = i;
            funcList.Add(new MyDelegate(() => { Console.WriteLine("Hello" + (index + 1)); }));  
        }
        //MyDelegate d = delegate ()
        //{
        //    Console.WriteLine("Hello" + index);
        //    index++;
        //};
        funcList[23]();
        funcList[0]();

    }
}

delegate void MyDelegate();
