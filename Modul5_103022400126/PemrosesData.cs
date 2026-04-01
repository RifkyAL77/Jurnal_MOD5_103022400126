using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Modul5_103022400126
{
    internal class PemrosesData
    {
        public T DapatkanNilaiTerbesar<T>(T a, T b, T c)
        {
            dynamic temp1 = a;
            if (temp1 < b)
            {
                temp1 = b;
            }
            
            if (temp1 < c)
            {
                temp1 = c;
            }

            return temp1;
        }
    }
}
