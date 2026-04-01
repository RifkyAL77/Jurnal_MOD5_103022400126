using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Modul5_103022400126
{
    public class SimpleDataBase<T>
    {
        private List<T> storedData;

        private List<DateTime> dateTimes;

        public SimpleDataBase()
        {
            storedData = new List<T>();
            dateTimes = new List<DateTime>();
        }

        public void addNewData(T data)
        {
            storedData.Add(data);
            dateTimes.Add(DateTime.Now);
        }

        public void printAllData()
        {
            for (int i = 0; i < storedData.Count; i++)
            {
              
                Console.WriteLine("Data " + (i+1) +  " berisi: " + storedData[i] + ", yang disimpan pada waktu UTC: " + dateTimes[i]);
            }
        }
    }
}
