using Autodesk.Revit;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using ElementsNumbering.Revit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementsNumbering
{
    internal class StartClass : IExternalApplication
    {
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        public Result OnStartup(UIControlledApplication application)
        {
            new SingleButtonBuilder("TestBttn", "Нумерация элементов", "ElementsNumbering.Command", application)
            .CreateButton();

            return Result.Succeeded;
        }
    }
}