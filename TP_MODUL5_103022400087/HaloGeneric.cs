using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL5_103022400087
{
    public class HaloGeneric
    {
        public void SapaUser<T>(T user)
        {
            Console.WriteLine("Halo user " + user);
        }
    }
}
