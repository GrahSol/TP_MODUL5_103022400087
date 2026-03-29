using System;

namespace TP_MODUL5_103022400087
{
    class Program
    {
        static void Main(string[] args)
        {
            HaloGeneric halo = new HaloGeneric();
            halo.SapaUser("Anugrah");

            DataGeneric<string> dataObj = new DataGeneric<string>("103022400087");
            dataObj.PrintData();
        }
    }
}