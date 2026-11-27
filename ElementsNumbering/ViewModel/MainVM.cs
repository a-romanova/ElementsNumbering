using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVM;
using System.Windows;
using Autodesk.Revit.DB;
using ElementsNumbering.Models;
using System.Collections.ObjectModel;
using ElementsNumbering.Revit;
using System.Collections.Specialized;
using Autodesk.Revit.UI.Events;
using System.Threading;
using System.Windows.Controls;
using System;
using System.Windows.Threading;

namespace ElementsNumbering.ViewModel
{
    internal class MainVM : ViewModelBase
    {
        #region ПОЛЯ

        private MainModel _model;
        private DispatcherTimer _searchTimer;
        private DispatcherTimer _templateTimer;
        private string _pendingSearchText;
        private string _pendingTemplateText;

        #endregion ПОЛЯ

        #region СВОЙСТВА

        public BuiltInCategory[] CategoriesList { get; }
        public ObservableCollection<ElementInRow> ElementsToDisplay => _model.ElementsToDisplay;

        public string SearchText
        {
            get => _model.SearchText;
            set
            {
                if (_model.SearchText == value) return;

                _model.SearchText = value;
                OnPropertyChanged(nameof(SearchText));

                DebounceSearch(value);
            }
        }

        #region Settings

        public BuiltInCategory SelectedCategory
        {
            get => _model.Settings.SelectedCategory;
            set
            {
                _model.UpdateElementsData(value);

                OnPropertyChanged(nameof(SelectedCategory));
                OnPropertyChanged(nameof(ElementsToDisplay));
            }
        }

        public string NumberTemplate
        {
            get => _model.Settings.NumberTemplate;
            set
            {
                if (_model.Settings.NumberTemplate == value)
                    return;

                _model.Settings.NumberTemplate = value;
                OnPropertyChanged(nameof(NumberTemplate));

                DebounceTemplate(value);
            }
        }

        public string RowMaxOffset_mm
        {
            get => _model.Settings.RowMaxOffset_mm.ToString();
            set
            {
                if (double.TryParse(value, out var parsed))
                {
                    _model.Settings.RowMaxOffset_mm = parsed;
                }
                else
                {
                    MessageBox.Show("Недопустимое значение");
                    OnPropertyChanged(nameof(RowMaxOffset_mm));
                }
            }
        }

        public bool BySelected
        {
            get => _model.Settings.BySelected;
            set
            {
                _model.Settings.BySelected = value;
                _model.ValidateNewValues();
                OnPropertyChanged(nameof(BySelected));
            }
        }

        #endregion Settings

        public string ElementsCount => ElementsToDisplay == null ? "" : $"Элементов в таблице:{ElementsToDisplay.Count}";
        public bool IsBlocked { get; private set; } = false;
        public string BlockingMessage => $"Работает с документом {RevitData.Document?.Title}.\nДля работы с плагином перейдите на вид этого документа.";

        #endregion СВОЙСТВА

        public MainVM(MainModel model)
        {
            _model = model;

            _model.OnElementsToDisplayChanged = () =>
            {
                OnPropertyChanged(nameof(ElementsToDisplay));
                OnPropertyChanged(nameof(ElementsCount));
            };

            CategoriesList = CategoriesDictionary.Categories.Keys.ToArray();

            _searchTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(300)
            };
            _searchTimer.Tick += SearchTimer_Tick;

            _templateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };
            _templateTimer.Tick += TemplateTimer_Tick;

            ApplyCommand = new RelayCommand(_ => _model.Apply());
            UpdateCommand = new RelayCommand(_ => _model.UpdateElementsData(SelectedCategory));
        }

        #region КОМАНДЫ

        public RelayCommand UpdateCommand { get; set; }
        public RelayCommand ApplyCommand { get; set; }

        #endregion КОМАНДЫ

        public void SaveSettings()
        {
            _model?.Settings?.Save();
        }

        public void UpdateBlocingCondition(object sender, ViewActivatedEventArgs e)
        {
            IsBlocked = !e.CurrentActiveView.Document.Equals(RevitData.Document);

            OnPropertyChanged(nameof(IsBlocked));
        }

        #region Debounce Methods

        private void DebounceSearch(string value)
        {
            _pendingSearchText = value;
            _searchTimer.Stop();
            _searchTimer.Start();
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            _searchTimer.Stop();

            _model.Search(_pendingSearchText);
            OnPropertyChanged(nameof(ElementsToDisplay));
        }

        private void DebounceTemplate(string value)
        {
            _pendingTemplateText = value;
            _templateTimer.Stop();
            _templateTimer.Start();
        }

        private void TemplateTimer_Tick(object sender, EventArgs e)
        {
            _templateTimer.Stop();
            _model.SetNumberTemplate(_pendingTemplateText);
            OnPropertyChanged(nameof(ElementsToDisplay));
        }

        public void Cleanup()
        {
            _searchTimer.Stop();
            _templateTimer.Stop();
        }

        #endregion Debounce Methods
    }
}