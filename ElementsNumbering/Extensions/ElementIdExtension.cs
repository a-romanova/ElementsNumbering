using Autodesk.Revit.DB;
using ElementsNumbering.Models;
using System;

namespace ElementsNumbering.Extensions
{
    public static class ElementIdExtension
    {
        public static int GetIntValue(this ElementId id)
        {
#if R2024
            return (int)id?.Value;
#else
            return (int)id?.IntegerValue;

#endif
        }
    }
}