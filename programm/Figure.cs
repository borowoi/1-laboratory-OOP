using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace programm
{
    public abstract class Figure
    {
        public Point[] points;

        public Figure(Point[] points)
        {
            this.points = points;
        }
    }
}
