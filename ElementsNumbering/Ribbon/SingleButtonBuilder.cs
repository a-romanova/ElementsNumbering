using Autodesk.Revit;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ElementsNumbering
{
    internal class SingleButtonBuilder
    {
        private UIControlledApplication app;
        private string TabName = "Тест";
        private string RibName = "Общие";
        public PushButtonData ButtonData { get; private set; }

        public SingleButtonBuilder(string buttonName, string buttonText, string className, UIControlledApplication App)
        {
            ButtonData = new PushButtonData(buttonName, buttonText, Assembly.GetExecutingAssembly().Location, className);
            app = App;
        }

        public SingleButtonBuilder setTabAndRibbonName(string tabName, string ribbonName)
        {
            TabName = tabName;
            RibName = ribbonName;
            return this;
        }

        public SingleButtonBuilder setTooltip(string tooltip)
        {
            ButtonData.ToolTip = tooltip;
            return this;
        }

        public SingleButtonBuilder setDescription(string description)
        {
            ButtonData.LongDescription = description;
            return this;
        }

        public SingleButtonBuilder setButtonLargeImage(Bitmap img)
        {
            BitmapSource Ico = null;
            if (img != null)
            {
                Ico = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap
                                  (img.GetHbitmap(), IntPtr.Zero, System.Windows.Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(img.Width, img.Height));
            }

            if (Ico != null)
                ButtonData.LargeImage = Ico;

            return this;
        }

        public SingleButtonBuilder setToolTipImage(Bitmap img)
        {
            BitmapSource Ico = null;
            if (img != null)
            {
                Ico = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap
                                  (img.GetHbitmap(), IntPtr.Zero, System.Windows.Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(img.Width, img.Height));
            }

            if (Ico != null)
                ButtonData.ToolTipImage = Ico;

            return this;
        }

        public SingleButtonBuilder setHelpURL(string helpURL)
        {
            ContextualHelp contextHelp = new ContextualHelp(ContextualHelpType.Url, helpURL);
            ButtonData.SetContextualHelp(contextHelp);
            return this;
        }

        public SingleButtonBuilder setAvailabilityClassName(string className)
        {
            ButtonData.AvailabilityClassName = className;
            return this;
        }

        public void CreateButton()
        {
            RibbonPanel ribPanel = RibbonCreator.FindOrCreateRibbonPanel(app, TabName, RibName);

            ribPanel.AddItem(ButtonData);
        }
    }
}