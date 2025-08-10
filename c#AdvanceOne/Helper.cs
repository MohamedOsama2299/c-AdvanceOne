using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_AdvanceOne
{
    internal class Helper    //<T>
    {
        #region Generic BubbleSort
        public static void BubbleSort<T>(T[] arr) where T : IComparable
        {
            if (arr?.Length > 0)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    for (int j = 0; j < arr.Length - 1; j++)
                    {
                        if (arr[j].CompareTo(arr[j + 1]) > 0)
                        {
                            SWAP(ref arr[j], ref arr[j + 1]);
                        }
                    }
                }
            }


        }

        #endregion

        #region Non Genatic BubbleSort
        //public static void BubbleSort( int[] arr)
        //{
        //    if (arr?.Length >0)
        //    {
        //        for (int i = 0; i < arr.Length; i++)
        //        {
        //            for (int j = 0; j < arr.Length-1; j++)
        //            {
        //                if (arr[j] > arr[j + 1])
        //                {
        //                   SWAP (ref arr[j], ref arr[j + 1]);
        //                }
        //            }
        //        }
        //    }


        //}
        #endregion

        #region Generic LinerSearch
        public static int LinerSearch<T>(T[] arr, T value)
        {
            if (arr?.Length == 0)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i].Equals(value))
                        return i;
                }
            }
            return -1;
        }
        #endregion


        #region non-generic LinerSearch
        //public static int LinerSearch(int[] arr, int value) 
        //{
        //    if (arr?.Length == 0)
        //    {
        //        for (int i = 0; i < arr.Length; i++)
        //        {
        //             if(arr[i] == value)
        //                return i;
        //        }

        //    } 
        //    return -1;
        //}
        #endregion


        #region Generic SWAP
        //Generic SWAP method
        public static void SWAP<T>(ref T x, ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }
        #endregion
        #region non-generic SWAP 
        //public static void SWAP(ref int x ,ref int y)
        //  {  int temp = x;
        //      x = y;
        //      y = temp;
        //  }
        //public static void SWAP(ref double x ,ref double y)
        //  { 
        //      double temp = x;
        //      x = y;
        //      y = temp;
        //  }
        //  public static void SWAP(ref Point x, ref Point y)
        //      {
        //          Point temp = x;
        //          x = y;
        //          y = temp;
        //  }
        #endregion


        public static void PrinArray<T>(T[] arr)
        {
            foreach (T item in arr)
            {
                Console.Write(item);
            }
        }
    }
}