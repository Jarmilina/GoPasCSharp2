using Lab05_05_EventAccesors;

static void worker_WorkDone(object sender, EventArgs e)
{
    Console.WriteLine("Done");
}

//Worker worker = new Worker();
//worker.WorkDone += worker_WorkDone;
////worker.WorkDone += worker_WorkDone;
////worker.WorkDone += worker_WorkDone;
//worker.WorkDone -= worker_WorkDone;
//worker.WorkDone += worker_WorkDone;
//worker.WorkDone -= worker_WorkDone;
//worker.WorkDone += worker_WorkDone;
//worker.DoWork();

ExtendedWorker worker = new ExtendedWorker();
worker.WorkDone += worker_WorkDone;
worker.DoWork();