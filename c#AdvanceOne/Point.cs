using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_AdvanceOne
{
    internal class Point : IComparable<Point>
    {

        public int x { get; set; }
        public int y { get; set; }
        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
        public override string ToString()
        {
            return $"({x},{y})";
        }

        public int CompareTo(object? obj)
        {
            Point P = (Point)obj;
            if (x == P.x)

                return y.CompareTo(P.y);
            else
                return x.CompareTo(P.x);
        }

        public int CompareTo(Point? other)
        {
            throw new NotImplementedException();
        }

        //public int CompareTo(object? obj)
        //{
        //  Point p = (Point)obj;
        //    if (x == p.x)
        //        return y.CompareTo(p.y);
        //        return x.CompareTo(p.x);


        //}



        //public int CompareTo(object? obj)
        //{
        //    if (obj is not null)
        //    {
        //        Point p = (Point)obj;
        //        if (x == p.x)
        //            return y.CompareTo(p.y);
        //        return x.CompareTo(p.x);
        //    }
        //    return 1;

        //}



        #region conditional Operator
        //public int CompareTo(object? obj)
        //{


        //    //1. is conditional Operator
        //    if (obj is not null)
        //    {
        //        if (obj is not Point)
        //        {
        //            Point p = (Point)obj;
        //            if (x == p.x)
        //                return y.CompareTo(p.y);
        //            return x.CompareTo(p.x);
        //        }
        //    }
        //    return 1;

        #endregion

        #region casting Operator
        //public int CompareTo(object? obj)
        //{
        //    //2. as casting Operator

        //       Point p=obj as Point;
        //    if (obj is not null)
        //    {
        //        if (x==p.x) return y.CompareTo(p.y);
        //        return x.CompareTo(p.x);

        //    }

        //    return 1;  
        //}
        #endregion


    }
}