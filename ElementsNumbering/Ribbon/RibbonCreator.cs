using Autodesk.Revit.UI;
using System.Linq;

namespace ElementsNumbering
{
    internal class RibbonCreator
    {
        public static void FindOrCreateTab(UIControlledApplication application, string tabName)
        {
            try
            {
                application.GetRibbonPanels(tabName).First();
            }
            catch
            {
                application.CreateRibbonTab(tabName);
            }
        }

        public static RibbonPanel FindOrCreateRibbonPanel(UIControlledApplication application, string TabName, string RibName)
        {
            FindOrCreateTab(application, TabName);

            var TargetRib = application.GetRibbonPanels(TabName).FirstOrDefault(x => x.Name == RibName)
                ??
                application.CreateRibbonPanel(TabName, RibName);

            return TargetRib;
        }
    }
}