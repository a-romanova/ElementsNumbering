using Autodesk.Revit.DB;
using ElementsNumbering.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElementsNumbering.Extensions
{
    public static class ElementsExtensions
    {
        public static bool TryGetNumber(this Element e, out string NumberValue, out string ErrorReport)
        {
            ErrorReport = "";
            NumberValue = "";
            if (e.TryGetNumberParameter(out var error, out var parameter))
            {
                NumberValue = parameter.AsString();
                return true;
            }
            else
            {
                ErrorReport = error;
                return false;
            }
        }

        public static bool TrySetNumber(this Element e, string NumberValue, out string ErrorReport)
        {
            ErrorReport = "";

            if (e.TryGetNumberParameter(out var error, out var parameter))
            {
                try
                {
                    parameter.Set(NumberValue);
                    return true;
                }
                catch (Exception ex)
                {
                    ErrorReport = ex.Message;
                    return false;
                }
            }
            else
            {
                ErrorReport = error;
                return false;
            }
        }

        public static bool TryGetNumberParameter(this Element e, out string errorReport, out Parameter targetParameter)
        {
            targetParameter = null;
            errorReport = "";
            // string parameterName;
            BuiltInParameter parameterId;

#if R2024
            var category = (BuiltInCategory)e.Category?.Id.Value;
#else

            var category = (BuiltInCategory)e.Category?.Id.IntegerValue;
#endif

            if (!CategoriesDictionary.ParametersMapping.TryGetValue(category, out var value))
            {
                errorReport = $"Список параметров не содержит значения для категории {category}";
                return false;
            }
            else
            {
                //parameterName = CategoriesDictionary.ParametersMapping[category];
                parameterId = value;
            }

            try
            {
                targetParameter = e.get_Parameter(parameterId);
                //targetParameter = e.GetParameters(parameterName).FirstOrDefault();

                if (targetParameter == null)
                {
                    // errorReport = $"Параметр {parameterName} не найден";
                    errorReport = $"Параметр {parameterId} не найден";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                errorReport = ex.Message;
                return false;
            }
        }

        public static bool HasLevel(this Element e, out string LevelName, out double LevelElevation)
        {
            Level lvl = null;
            if (e.LevelId != null)
                lvl = e.Document.GetElement(e.LevelId) as Level;

            if (lvl == null)
            {
                var lvlId = e.get_Parameter(BuiltInParameter.INSTANCE_SCHEDULE_ONLY_LEVEL_PARAM)?.AsElementId();
                if (lvlId != null)
                    lvl = e.Document.GetElement(lvlId) as Level;
            }

            if (lvl == null)
            {
                lvl = e.Document.GetClosestLvl(e.get_BoundingBox(null).Min.Z);
                LevelName = Defaults.DefaultNoLevelText;
                LevelElevation = lvl.Elevation;
                return false;
            }
            else
            {
                LevelName = lvl.Name;
                LevelElevation = lvl.Elevation;
                return true;
            }
        }
    }
}