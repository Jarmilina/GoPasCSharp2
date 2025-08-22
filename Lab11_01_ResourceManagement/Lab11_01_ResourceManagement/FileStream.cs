using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab11_01_ResourceManagement
{
    class FileStream : IDisposable
    {

        //multiple call checking
        private bool disposed = false;
        public void Open()
        {
            Console.WriteLine("Opening file.");
        }

        public void Close()
        {
            this.Dispose();
        }

        public void Dispose()
        {
            //Console.WriteLine("Closing file.");
            //GC.SuppressFinalize(this);
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                //If we explicitely call the Dispose() method,
                //we can also release the resources of objects that implement the
                //IDisposable interface whose reference was held
                if (disposing)
                {
                    //We release the so-called managed resources
                    //component.Dispose();
                    Console.WriteLine("Releasing managed resourses");
                }

                //In all cases we have to release unmanaged resources
                //Example: CloseHandle(handle);
                //  handle = IntPtr.Zero;
                Console.WriteLine("Releasing unmanaged resourses");
                this.disposed = true;
            }
        }

        ~FileStream()
        {
            //this.Dispose();
            Dispose(false);
        }
    }
}
