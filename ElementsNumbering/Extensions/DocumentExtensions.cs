using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ElementsNumbering.Extensions
{
    internal static class DocumentExtensions
    {
        public static IEnumerable<T> GetElements<T>(this Document doc) where T : Element =>
            new FilteredElementCollector(doc)
            .WhereElementIsNotElementType()
            .OfClass(typeof(T))
            .ToElements()
            .Cast<T>();

        public static FilteredElementCollector GetCollector(this Document doc, BuiltInCategory category) =>
           new FilteredElementCollector(doc)
            .WhereElementIsNotElementType()
            .OfCategory(category);

        public static Level GetClosestLvl(this Document doc, double targetElevation)
        {
            var lvls = doc.GetElements<Level>();
            var targetLvl = lvls.FirstOrDefault();
            var minDist = Math.Abs(targetLvl.Elevation - targetElevation);
            foreach (var lvl in lvls)
            {
                var currentDist = Math.Abs(lvl.Elevation - targetElevation);
                if (currentDist < minDist)
                {
                    minDist = currentDist;
                    targetLvl = lvl;
                }
            }
            return targetLvl;
        }
    }
}