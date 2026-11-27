using System.Collections.Generic;
using Autodesk.Revit.DB;
using ElementsNumbering.Logs;

namespace ElementsNumbering.Models
{
    internal class ApplyParametersData
    {
        public List<ElementInRow> ElementsToApply { get; set; } = new List<ElementInRow>();
        public bool WriteConflicts { get; set; } = false;
        public Logger ResultLogger { get; set; } = new Logger();
    }
}