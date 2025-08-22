using Lab11_02_WeakReferenceAndGenerations;

class Program
{
    static void Main(string[] args)
    {
        //Helper helper = new Helper();
        //helper.UseObject();
        //helper.UseObject();
        //helper.UseObject();
        //GC.Collect();
        //helper.UseObject();

        ////helper.AllowObjectToBeGarbage();
        ////helper.UseObject();
        ////helper.UseObject();

        //helper.AllowObjectToBeGarbage();
        //GC.Collect();
        //helper.UseObject();
        //helper.UseObject();

        Helper helper = new Helper();
        helper.UseObject();
        helper.ShowGenInfo();
        GC.Collect();
        helper.ShowGenInfo();
        GC.Collect();
        helper.ShowGenInfo();
        GC.Collect();
        helper.ShowGenInfo();
        helper.AllowObjectToBeGarbage();
        GC.Collect(0);
        helper.ShowGenInfo();
        GC.Collect(1);
        helper.ShowGenInfo();
        GC.Collect(2);
        helper.ShowGenInfo();
    }
}