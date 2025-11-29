using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memoire_Yousra_Ikram
{
    internal class DxfText
    {
        public string Value { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Height { get; set; } 

        public DxfText (string value, float x, float y, float height)
        {
            Value = value;
            X = x;
            Y = y;
            Height = height;
        }
        public string ToDxf()
        {
            return "0\nTEXT\n" +
                $"10\n{X}\n20\n{Y}\n" +
                 $"40\n{Height}\n" +
                 $"1\n{Value}\n";

        }

    }
}
