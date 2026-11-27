using Autodesk.Revit.DB;
using ElementsNumbering.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementsNumbering.FailuresPreprocessor
{
    internal class ApplyFailuresPreprocessor : IFailuresPreprocessor
    {
        private readonly Logger _logger;

        public ApplyFailuresPreprocessor(Logger logger)
        {
            _logger = logger;
        }

        public FailureProcessingResult PreprocessFailures(FailuresAccessor failuresAccessor)
        {
            var failures = failuresAccessor.GetFailureMessages();

            foreach (var failure in failures)
            {
                var severity = failure.GetSeverity();

                if (severity == FailureSeverity.Warning)
                {
                    var elementIds = failure.GetFailingElementIds();
                    var message = failure.GetDescriptionText();

                    foreach (var elementId in elementIds)
                    {
#if R2024
                        _logger.Add((int)elementId.Value, $"Предупреждение: {message}");
#else
                        _logger.Add(elementId.IntegerValue, $"Предупреждение: {message}");

#endif
                    }

                    failuresAccessor.DeleteWarning(failure);
                }
            }

            return FailureProcessingResult.Continue;
        }
    }
}