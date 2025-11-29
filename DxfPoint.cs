using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Memoire_Yousra_Ikram
{
    internal class DxfPoint
    {
        public float X { get; set; }
        public float Y { get; set; }

        public DxfPoint(float x, float y)
        {
            X = x;
            Y = y;
        }

        public string ToDxf()
        {
            return $"0\nPOINT\n10\n{X}\n20\n{Y}\n";
        }


    }
}
