using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace TryCatchEsercizio
{
    public class Calcolatrice
    {
        private double a, b;
        public Calcolatrice()
        {
            a = 0; b = 0;
        }
        public double A
        {
            get { return a; }
            set { a = value; }  
        }
        public double B
        {
            get { return b; }
            set { b = value; }
        }
        public double Dividi()
        {
            try
            {
                double ris = a / b;
                if (ris < 0)
                {
                    return -2;
                }
                if (b==0)
                {
                    return -1;
                }
                return ris;
            }
            catch
            {
                return -3;
            }
            
        }
    }
}
