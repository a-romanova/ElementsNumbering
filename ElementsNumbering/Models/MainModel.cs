using Autodesk.Revit.DB;
using ElementsNumbering.Revit;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ElementsNumbering.Templates;
using ElementsNumbering.Extensions;
using ElementsNumbering.View;
using ElementsNumbering.EventHandlers;
using Autodesk.Revit.UI;
using ElementsNumbering.Logs;
using System.Diagnostics;

namespace ElementsNumbering.Models
{
    internal class MainModel
    {
        private ExternalEvent _applyEvent;
        private ParametersChangeHandler _applyHandler;

        private SortedElementsSet _elementsOfCategory;
        private TemplateParseResult _templateParseResult;

        public ObservableCollection<ElementInRow> ElementsToDisplay { get; }
        public Action OnElementsToDisplayChanged { get; set; }

        public string SearchText { get; set; }

        public NumirationSettings Settings { get; }

        public bool IsTemplateValid => _templateParseResult != null && _templateParseResult.IsValid;

        public MainModel()
        {
            ElementsToDisplay = new ObservableCollection<ElementInRow>();
            SearchText = string.Empty;

            if (NumirationSettings.TryLoad(out var settings))
                Settings = settings;
            else
                Settings = new NumirationSettings();

            _templateParseResult = TemplateParser.Parse(Settings.NumberTemplate);

            UpdateElementsData(Settings.SelectedCategory);

            _applyHandler = new ParametersChangeHandler();
            _applyEvent = ExternalEvent.Create(_applyHandler);
        }

        #region МЕТОДЫ

        public void UpdateElementsData(BuiltInCategory category)
        {
            //var sw = Stopwatch.StartNew();

            Settings.SelectedCategory = category;
            ElementsToDisplay.Clear();
            if (!RevitDataReader.TargetParameterExists(category, out var error))
            {
                MainWindow.ShowReport("Параметр отсутствует", error);
                OnElementsToDisplayChanged?.Invoke();
                return;
            }
            // var loadTime = sw.ElapsedMilliseconds;

            //sw.Restart();

            _elementsOfCategory = SortedElementsSet.Create(category, Settings.RowMaxOffset, out var logger);
            //var sortTime = sw.ElapsedMilliseconds;

            if (logger.Count > 0)
                MainWindow.ShowReport("Отчёт о пропущенных элементах", logger.GetReport());

            Search(SearchText);
            UpdateNewValues();
            //var validateTime = sw.ElapsedMilliseconds;

            //sw.Stop();
            //MainWindow.ShowReport("timer", $"Загрузка: {loadTime} мс, Сортировка: {sortTime} мс, Валидация: {validateTime} мс");
        }

        public void SetNumberTemplate(string template)
        {
            Settings.NumberTemplate = template;
            _templateParseResult = TemplateParser.Parse(Settings.NumberTemplate);
            UpdateNewValues();
            OnElementsToDisplayChanged?.Invoke();
        }

        public void UpdateNewValues()
        {
            //var sw = Stopwatch.StartNew();

            if (_elementsOfCategory?.Elements == null || !_elementsOfCategory.Elements.Any())
                return;

            if (!IsTemplateValid)
            {
                foreach (var e in _elementsOfCategory.Elements)
                    e.NewValue = "Некорректный шаблон номера";
                return;
            }

            int counter = 1;
            string currentLevel = null;

            foreach (var e in _elementsOfCategory.Elements)
            {
                if (currentLevel != e.LevelName)
                {
                    currentLevel = e.LevelName;
                    counter = 1;
                }

                var elementData = new ElementData
                {
                    HasLevel = e.HasLevel,
                    LevelName = e.LevelName
                };

                e.NewValue = TemplateParser.Format(_templateParseResult, elementData, counter);

                counter++;
            }

            ValidateNewValues();
            //var resultTime = sw.ElapsedMilliseconds;
            //MainWindow.ShowReport("timer", $"Обновление значений при изменении шаблона: {resultTime} мс");
        }

        public void ValidateNewValues()
        {
            var excludedIds = GetSelectedIds();

            var existingValuesOutside = RevitDataReader.GetExistingValuesOutside(excludedIds, Settings.SelectedCategory);
            foreach (var e in _elementsOfCategory.Elements)
            {
                if (existingValuesOutside.Contains(e.NewValue))
                {
                    e.IsNewValueValid = false;
                    e.ErrorsReport = $"Совпадение с элементом вне охвата";
                }
                else
                {
                    e.IsNewValueValid = true;
                    e.ErrorsReport = "";
                }
            }
        }

        public void Search(string searchText)
        {
            //var sw = Stopwatch.StartNew();

            SearchText = searchText;
            ElementsToDisplay.Clear();

            if (_elementsOfCategory?.Elements == null || !_elementsOfCategory.Elements.Any())
                return;

            if (string.IsNullOrEmpty(searchText))
            {
                foreach (var e in _elementsOfCategory.Elements)
                    ElementsToDisplay.Add(e);
            }
            else
            {
                var comparison = StringComparison.OrdinalIgnoreCase;
                var filtered = _elementsOfCategory.Elements.Where(e =>
                    e.Name.IndexOf(searchText, comparison) >= 0 ||
                    e.LevelName.IndexOf(searchText, comparison) >= 0 ||
                    (e.CurrentValue != null && e.CurrentValue.IndexOf(searchText, comparison) >= 0) ||
                    (e.NewValue != null && e.NewValue.IndexOf(searchText, comparison) >= 0) ||
                    e.ElementId.ToString().Contains(searchText)
                );

                foreach (var e in filtered)
                    ElementsToDisplay.Add(e);
            }

            ValidateNewValues();
            OnElementsToDisplayChanged?.Invoke();

            //var resultTime = sw.ElapsedMilliseconds;
            //MainWindow.ShowReport("timer", $"Поиск: {resultTime} мс");
        }

        public void Apply()
        {
            if (_applyHandler.IsPending)
                return;

            if (!IsTemplateValid)
                return;

            if (_elementsOfCategory?.Elements == null || _elementsOfCategory.Count == 0)
                return;

            var selectedIds = GetSelectedIds();
            var selectedElements = ElementsToDisplay.Where(x => selectedIds.Contains(x.ElementId)).ToList();

            bool writeConflicts = false;
            if (selectedElements.Any(e => !e.IsNewValueValid))
            {
                var resolution = MainWindow.AskConflictResolution("Некоторые номера дублируют существующие номера элементов вне охвата");
                if (resolution == ViewModel.ConflictResolution.Cancel)
                    return;
                writeConflicts = resolution == ViewModel.ConflictResolution.WriteAll;
            }

            var data = new ApplyParametersData
            {
                ElementsToApply = selectedElements,
                WriteConflicts = writeConflicts,
                ResultLogger = new Logger()
            };

            _applyHandler.SetData(data, Settings.SelectedCategory, written => OnApplyCompleted(written, data));
            _applyEvent.Raise();
        }

        private void OnApplyCompleted(List<ElementInRow> written, ApplyParametersData data)
        {
            ValidateNewValues();
            OnElementsToDisplayChanged?.Invoke();

            var summary = new StringBuilder();
            summary.AppendLine($"Записано: {written.Count}");
            summary.AppendLine($"Пропущено: {data.ElementsToApply.Count - written.Count}");

            if (data.ResultLogger.Count > 0)
            {
                summary.AppendLine();
                summary.AppendLine(data.ResultLogger.GetReport());
            }

            MainWindow.ShowReport("Отчёт", summary.ToString());
        }

        private HashSet<int> GetSelectedIds()
        {
            if (Settings.BySelected)
            {
                var selected = RevitDataReader.GetSelectedIds();
                return new HashSet<int>(ElementsToDisplay.Where(x => selected.Contains(x.ElementId)).Select(x => x.ElementId));
            }
            else
            {
                return new HashSet<int>(ElementsToDisplay.Select(x => x.ElementId));
            }
        }

        #endregion МЕТОДЫ
    }
}