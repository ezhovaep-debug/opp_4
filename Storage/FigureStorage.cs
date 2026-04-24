using oop_4.Models;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace oop_4.Storage
{
    public class FigureStorage
    {
        private List<FigureBase> figures = new List<FigureBase>();

        public void Add(FigureBase figure)
        {
            figures.Add(figure);
        }

        public List<FigureBase> GetAll()
        {
            return figures;
        }

        public List<FigureBase> GetSelected()
        {
            return figures.Where(figure => figure.IsSelected).ToList();
        }

        public void ClearSelection()
        {
            foreach (FigureBase figure in figures)
            {
                figure.IsSelected = false;
            }
        }

        public void RemoveSelected()
        {
            figures.RemoveAll(figure => figure.IsSelected);
        }

        public void Clear()
        {
            figures.Clear();
        }

        public int Count()
        {
            return figures.Count;
        }

        public int SelectedCount()
        {
            return figures.Count(figure => figure.IsSelected);
        }

        public List<FigureBase> FindFiguresAt(Point point)
        {
            List<FigureBase> foundFigures = new List<FigureBase>();

            foreach (FigureBase figure in figures)
            {
                if (figure.ContainsPoint(point))
                {
                    foundFigures.Add(figure);
                }
            }

            return foundFigures;
        }
    }
}