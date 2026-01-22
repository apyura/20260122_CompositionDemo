using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _20260122_CompositionDemo
{
    public class Polyline
    {
        #region Private data

        private List<Point2D> _points = new List<Point2D>();

        #endregion

        public void Add(Point2D p)
        {
            _points.Add(p);
        }

        //public Point2D GetPointByPosition(int index)
        //{
        //    if (index < 0 || index >= _points.Count)
        //    {
        //        return null;
        //    }

        //    return _points[index];
        //}

        public int PointsCount 
        {
            get
            { 
                return _points.Count;
            }
        }

        //public void SetPointByPosition(int index, Point2D p)
        //{
        //    if (index < 0 || index >= _points.Count)
        //    {
        //        return;
        //    }

        //    _points[index] = p;
        //}

        public void Delete(int index)
        {
            if (index < 0 || index >= _points.Count)
            {
                return;
            }

            _points.RemoveAt(index);
        }

        private bool IsValidIndex(int index)
        {
            return index >= 0 && index < _points.Count;
        }

        public Point2D this[int index]
        {
            get 
            {
                if (!IsValidIndex(index))
                {
                    return null;
                }

                return _points[index];
            }
            set 
            {
                if (!IsValidIndex(index))
                {
                    return;
                }

                _points[index] = value;
            }
        }

    }
}
