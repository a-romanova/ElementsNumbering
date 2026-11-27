using System.Windows;
using System.Windows.Controls;
using Autodesk.Revit.DB.Events;
using ElementsNumbering.Revit;
using ElementsNumbering.ViewModel;

namespace ElementsNumbering.View
{
    public partial class MainWindow : Window
    {
        private static MainWindow _mainWinIstance;
        private MainVM _mainVM;

        private MainWindow(MainVM mainVM)
        {
            InitializeComponent();
            _mainVM = mainVM;
            Topmost = true;
            DataContext = _mainVM;
        }

        internal static MainWindow ShowWindow(MainVM baseVM)
        {
            if (_mainWinIstance != null)
                return _mainWinIstance;

            _mainWinIstance = new MainWindow(baseVM);
            _mainWinIstance.Closed += _mainWinIstance_Closed;
            _mainWinIstance.Show();
            return _mainWinIstance;
        }

        private static void _mainWinIstance_Closed(object sender, System.EventArgs e)
        {
            _mainWinIstance._mainVM.Cleanup();
            _mainWinIstance._mainVM.SaveSettings();
            _mainWinIstance = null;
        }

        public void CloseOnTargetDocumentClosed(object sender, DocumentClosingEventArgs e)
        {
            if (RevitData.IsTargetDoc(e.Document))
                Close();
        }

        public static void ShowReport(string title, string reportText)
        {
            if (_mainWinIstance == null)
                return;

            var textBox = new TextBox
            {
                Text = reportText,
                IsReadOnly = true,
                IsReadOnlyCaretVisible = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                FontSize = 12,
                Margin = new Thickness(10)
            };

            var window = new Window
            {
                Title = title,
                Width = 600,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Owner = _mainWinIstance,
                Content = textBox
            };

            window.ShowDialog();
        }

        public static ConflictResolution AskConflictResolution(string message)
        {
            if (_mainWinIstance == null)
                return ConflictResolution.Cancel;

            var viewModel = new ConflictResolutionVM(message);
            var window = new ConflictsResolveWindow(viewModel)
            {
                Title = "Конфликты",
                Owner = _mainWinIstance
            };

            window.ShowDialog();

            return viewModel.Resolution;
        }
    }
}