using Autodesk.Revit.DB;
using ElementsNumbering.Extensions;
using ElementsNumbering.Logs;
using ElementsNumbering.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ElementsNumbering.Revit
{
    internal static class RevitDataReader
    {
        public static IEnumerable<ElementInRow> GetElementsByCategory(BuiltInCategory category, Logger logger)
        {
            if (category == BuiltInCategory.INVALID)
                yield break;

            using (var elements = RevitData.Document.GetCollector(category))
            {
                foreach (Element e in elements)
                {
                    ElementInRow row = null;
                    try
                    {
                        if (!CheckElementsAvailability(e, out string errors))
                        {
                            logger?.Add(e.Id.GetIntValue(), errors);
                            continue;
                        }

                        row = new ElementInRow(e);
                    }
                    catch (Exception ex)
                    {
                        logger?.Add(e.Id.GetIntValue(), ex.Message);
                        continue;
                    }

                    yield return row;
                }
            }
        }

        public static bool CheckElementsAvailability(Element e, out string errorsReport)
        {
            var errors = new StringBuilder();

            if (e == null)
            {
                errorsReport = "Элемент недоступен";
                return false;
            }

            Document doc = e.Document;

            if (!e.TryGetNumberParameter(out string paramError, out Parameter param))
            {
                errors.AppendLine(paramError);
            }
            else if (param.IsReadOnly)
            {
                errors.AppendLine("Параметр только для чтения");
            }

            if (e.GroupId != ElementId.InvalidElementId)
                errors.AppendLine("Элемент входит в группу");

            if (e.Location == null && e.get_BoundingBox(null) == null)
                errors.AppendLine("Не удалось получить положение в модели");

            if (doc.IsWorkshared)
            {
                if (WorksharingUtils.GetCheckoutStatus(doc, e.Id) == CheckoutStatus.OwnedByOtherUser)
                    errors.AppendLine("Элемент занят другим пользователем");

                if (WorksharingUtils.GetModelUpdatesStatus(doc, e.Id) == ModelUpdatesStatus.DeletedInCentral)
                    errors.AppendLine("Элемент удалён в центральной модели");

                WorksetId wsId = e.WorksetId;
                if (wsId != WorksetId.InvalidWorksetId)
                {
                    Workset ws = doc.GetWorksetTable().GetWorkset(wsId);
                    string currentUser = RevitData.UIApplication?.Application?.Username ?? string.Empty;

                    if (ws != null
                        && ws.Kind == WorksetKind.UserWorkset
                        && !string.IsNullOrEmpty(ws.Owner)
                        && !string.Equals(ws.Owner, currentUser, StringComparison.OrdinalIgnoreCase))
                    {
                        errors.AppendLine($"Рабочий набор «{ws.Name}» занят пользователем {ws.Owner}");
                    }
                }
            }

            errorsReport = errors.ToString().TrimEnd();
            return errors.Length == 0;
        }

        public static bool TargetParameterExists(BuiltInCategory category, out string errorReport)
        {
            if (category == BuiltInCategory.INVALID)
            {
                errorReport = "Не выбрана категория для нумерации.";
                return false;
            }

            var doc = RevitData.Document;
            if (doc == null)
            {
                errorReport = "Активный документ Revit не найден или недоступен.";
                return false;
            }

            var firstElement = doc.GetCollector(category).FirstOrDefault();
            if (firstElement == null)
            {
                string categoryName = CategoriesDictionary.Categories.TryGetValue(category, out var name)
                    ? name
                    : category.ToString();

                errorReport = $"В документе отсутствуют элементы категории '{categoryName}'.";
                return false;
            }

            return firstElement.TryGetNumberParameter(out errorReport, out var _);
        }

        public static HashSet<int> GetSelectedIds() =>
            RevitData.UIDocument?
            .Selection.GetElementIds()
            .Select(x => x.GetIntValue())
            .ToHashSet();

        public static HashSet<string> GetExistingValuesOutside(HashSet<int> excludedIds, BuiltInCategory cat)
        {
            var existingValuesOutside = new HashSet<string>(StringComparer.Ordinal);

            if (RevitData.Document == null)
                return existingValuesOutside;
            using (var collector = RevitData.Document.GetCollector(cat))
            {
                foreach (Element el in collector)
                {
                    if (excludedIds.Contains(el.Id.GetIntValue()))
                        continue;

                    if (el.TryGetNumberParameter(out _, out Parameter param))
                    {
                        string v = param.AsString();
                        if (!string.IsNullOrEmpty(v))
                            existingValuesOutside.Add(v);
                    }
                }
            }
            return existingValuesOutside;
        }
    }
}