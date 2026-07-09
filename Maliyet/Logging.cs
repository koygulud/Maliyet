using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maliyet
{
    public static class Logging
    { 
        private static readonly object locker = new object();

        public static void WriteToLog(string message,string filename="LOG")
        {
            lock (locker)
            {
                StreamWriter SW;
                SW = File.AppendText("Data\\"+ filename + ".txt");

                SW.WriteLine(message + " " + DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToShortTimeString());
                SW.Close();
            }
        }
    }
}
