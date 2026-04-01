using Modul5_103022400126;
using System;

public class main
{
    public static void Main(string[] args)
    {
        PemrosesData T1 = new PemrosesData();
        
        Console.WriteLine(T1.DapatkanNilaiTerbesar(30, 20, 15));
        
        SimpleDataBase<int> T2 = new SimpleDataBase<int> ();
        T2.addNewData(12);
        T2.addNewData(34);
        T2.addNewData(56);
        T2.printAllData ();
    }
}

