using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.ApplicationServices;

namespace ElementsNumbering.Revit
{
    internal static class RevitData
    {
        public static ExternalCommandData CommandData { get; private set; }
        public static UIApplication UIApplication { get; private set; }
        public static Document Document { get; private set; }
        public static UIDocument UIDocument { get; private set; }

        public static bool IsTargetDoc(Document doc) => doc == null || Document == null ?
                                                        false : Document.Equals(doc);

        public static void SetData(ExternalCommandData commandData)
        {
            CommandData = commandData;
            UIApplication = commandData.Application;
            UIDocument = commandData.Application.ActiveUIDocument;
            Document = commandData.Application.ActiveUIDocument.Document;
        }
    }
}