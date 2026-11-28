using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using ElementsNumbering.Models;

namespace ElementsNumbering.Converters
{
    [ValueConversion(typeof(BuiltInCategory), typeof(string))]
    public class CategoryToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is BuiltInCategory category)
            {
                if (CategoriesDictionary.Categories.TryGetValue(category, out var readableName))
                    return readableName;

                return category.ToString();
            }

            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("Конвертация из строки в BuiltInCategory не поддерживается.");
        }
    }
}