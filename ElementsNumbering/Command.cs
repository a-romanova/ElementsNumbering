using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using ElementsNumbering.Revit;
using ElementsNumbering.ViewModel;
using ElementsNumbering.View;
using ElementsNumbering.Models;
using Autodesk.Revit.Attributes;

namespace ElementsNumbering
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            RevitData.SetData(commandData);

            var model = new MainModel();
            var mainVM = new MainVM(model);
            var mainWin = MainWindow.ShowWindow(mainVM);

            RevitData.UIApplication.ViewActivated += mainVM.UpdateBlocingCondition;

            RevitData.UIApplication.Application.DocumentClosing += mainWin.CloseOnTargetDocumentClosed;

            mainWin.Closing += (object sender, System.ComponentModel.CancelEventArgs e) =>
            {
                try
                {
                    RevitData.UIApplication.ViewActivated -= mainVM.UpdateBlocingCondition;
                    RevitData.UIApplication.Application.DocumentClosing -= mainWin.CloseOnTargetDocumentClosed;
                }
                catch
                { }
            };

            return Result.Succeeded;
        }
    }
}