using Autodesk.Revit.DB;
using ElementsNumbering.Extensions;
using ElementsNumbering.FailuresPreprocessor;
using ElementsNumbering.Models;
using ElementsNumbering.View;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementsNumbering.Revit
{
    internal static class RevitDataWriter
    {
        public static List<ElementInRow> ApplyParameters(ApplyParametersData data, BuiltInCategory category)
        {
            //var sw = Stopwatch.StartNew();

            var written = new List<ElementInRow>();
            var doc = RevitData.Document;

            if (doc == null)
            {
                data.ResultLogger.Add(0, "Документ недоступен");
                return written;
            }

            var candidates = data.WriteConflicts
                ? data.ElementsToApply
                : data.ElementsToApply.Where(e => e.IsNewValueValid).ToList();

            foreach (var skipped in data.ElementsToApply.Where(e => !e.IsNewValueValid && !data.WriteConflicts))
                data.ResultLogger.Add(skipped.ElementId, "Пропущен: конфликт номера");

            if (candidates.Count == 0)
                return written;

            using (var transaction = new Transaction(doc, "Нумерация элементов"))
            {
                var options = transaction.GetFailureHandlingOptions();
                options.SetFailuresPreprocessor(new ApplyFailuresPreprocessor(data.ResultLogger));
                options.SetClearAfterRollback(true);
                transaction.SetFailureHandlingOptions(options);

                transaction.Start();

                try
                {
                    foreach (var e in candidates)
                    {
#if R2024
                        var element = doc.GetElement(new ElementId((Int64)e.ElementId));
#else
                        var element = doc.GetElement(new ElementId(e.ElementId));
#endif
                        if (element == null)
                        {
                            data.ResultLogger.Add(e.ElementId, "Элемент не найден в документе");
                            continue;
                        }

                        if (!RevitDataReader.CheckElementsAvailability(element, out string availabilityError))
                        {
                            data.ResultLogger.Add(e.ElementId, availabilityError);
                            continue;
                        }

                        if (!element.TryGetNumberParameter(out string paramError, out Parameter param))
                        {
                            data.ResultLogger.Add(e.ElementId, paramError);
                            continue;
                        }

                        param.Set(e.NewValue);

                        e.CurrentValue = param.AsString() ?? string.Empty;
                        written.Add(e);
                    }

                    if (transaction.Commit() != TransactionStatus.Committed)
                    {
                        data.ResultLogger.Add(0, "Транзакция не завершена, изменения отменены");
                        written.Clear();
                    }
                }
                catch (Exception ex)
                {
                    if (transaction.HasStarted() && transaction.GetStatus() == TransactionStatus.Started)
                        transaction.RollBack();

                    data.ResultLogger.Add(0, $"Критическая ошибка записи: {ex.Message}");
                    written.Clear();
                }
            }

            //var resultTime = sw.ElapsedMilliseconds;
            //MainWindow.ShowReport("timer", $"Запись параметров: {resultTime} мс");
            return written;
        }
    }
}