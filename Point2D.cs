using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260122_CompositionDemo
{
    public class Point2D
    {
        #region Data

        private int _x;    // 0
        private int _y;    // 0

        #endregion

        #region CTORs
        public Point2D(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public Point2D() : this(0, 0)
        {
            //_x = 0;
            //_y = 0;
        }

        #endregion

        #region Methods

        public int GetX()
        { 
            return _x;
        }

        public int GetY()
        {
            return _y;
        }

        public void SetX(int x)
        {
            // validation logic could go here
            if (x < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("X coordinate cannot be negative.");

                return;
            }

            _x = x;
        }

        public void SetY(int y)
        {
            // validation logic could go here
            if (y < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Y coordinate cannot be negative.");

                return;
            }

            _y = y;
        }

        #endregion

        #region Properties

        public int X
        {
            get 
            { 
                return _x; 
            }
            set 
            {
                if (value < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("X coordinate cannot be negative.");

                    return;
                }

                _x = value; 
            }
        }

        public int Y
        {
            get
            {
                return _y;
            }
            set
            {
                if (value < 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Y coordinate cannot be negative.");

                    return;
                }

                _y = value;
            }
        }

        #endregion

        public static bool operator==(Point2D p1, Point2D p2)
        {
            return (p1._x == p2._x) && (p1._y == p2._y);
        }

        public static bool operator !=(Point2D p1, Point2D p2)
        {
            return !(p1 == p2);
            //return (p1._x != p2._x) || (p1._y != p2._y);
        }
    }
}
