using Autodesk.Revit.DB;
using ElementsNumbering.Logs;
using ElementsNumbering.Revit;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ElementsNumbering.Models
{
    internal class SortedElementsSet
    {
        public IEnumerable<ElementInRow> Elements { get; private set; }
        public int Count => Elements == null ? 0 : Elements.Count();
        public double RowOffset { get; private set; }

        private SortedElementsSet(IEnumerable<ElementInRow> elements, double rowOffset)
        {
            RowOffset = rowOffset;
            Elements = SortElements(elements, rowOffset).ToList();
        }

        public static SortedElementsSet Create(
        BuiltInCategory category,
        double rowOffset,
        out Logger logger)
        {
            logger = new Logger();
            var elements = RevitDataReader.GetElementsByCategory(category, logger);
            return new SortedElementsSet(elements, rowOffset);
        }

        public static SortedElementsSet Create(IEnumerable<ElementInRow> elements, double rowOffset)
        {
            return new SortedElementsSet(elements, rowOffset);
        }

        private IEnumerable<ElementInRow> SortElements(IEnumerable<ElementInRow> elements, double rowOffset)
        {
            var list = elements as IList<ElementInRow> ?? elements.ToList();

            var withLevel = list
                .Where(e => e.HasLevel)
                .GroupBy(e => e.LevelName)
                .OrderBy(g => g.Min(e => e.LevelElevation))
                .ThenBy(g => g.Key, StringComparer.Ordinal);

            foreach (var levelGroup in withLevel)
            {
                foreach (var row in SortByRows(levelGroup.ToList(), rowOffset))
                    yield return row;
            }

            var withoutLevel = list.Where(e => !e.HasLevel).ToList();
            if (withoutLevel.Count == 0)
                yield break;

            var byComputedElevation = withoutLevel
                .GroupBy(e => e.LevelElevation)
                .OrderBy(g => g.Key);

            foreach (var group in byComputedElevation)
            {
                foreach (var row in SortByRows(group.ToList(), rowOffset))
                    yield return row;
            }
        }

        private IEnumerable<ElementInRow> SortByRows(List<ElementInRow> elements, double rowOffset)
        {
            if (elements.Count == 0)
                return Enumerable.Empty<ElementInRow>();

            var sortedByY = elements
                .OrderByDescending(e => e.Y)
                .ThenBy(e => e.X)
                .ThenBy(e => e.ElementId)
                .ToList();

            var rows = new List<List<ElementInRow>>();
            List<ElementInRow> currentRow = null;
            double rowAnchorY = double.NaN;

            foreach (var element in sortedByY)
            {
                if (currentRow == null || Math.Abs(element.Y - rowAnchorY) > rowOffset)
                {
                    currentRow = new List<ElementInRow> { element };
                    rowAnchorY = element.Y;
                    rows.Add(currentRow);
                }
                else
                {
                    currentRow.Add(element);
                }
            }

            foreach (var row in rows)
            {
                row.Sort((a, b) =>
                {
                    int xCompare = a.X.CompareTo(b.X);
                    if (xCompare != 0) return xCompare;
                    return a.ElementId.CompareTo(b.ElementId);
                });
            }

            return rows.SelectMany(row => row);
        }
    }
}