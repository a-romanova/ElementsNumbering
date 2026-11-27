using ElementsNumbering.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ElementsNumbering.Templates
{
    public static class TemplateParser
    {
        public const string DefaultNoLevelText = Defaults.DefaultNoLevelText;
        public const string DefaultTemplate = Defaults.DefaultNumberTemplate;

        public static TemplateParseResult Parse(string template)
        {
            var result = new TemplateParseResult();

            if (string.IsNullOrWhiteSpace(template))
            {
                result.Errors.Add("Шаблон не может быть пустым.");
                result.IsValid = false;
                return result;
            }

            var tokens = new List<TemplateToken>();
            var currentText = new StringBuilder();
            int i = 0;

            while (i < template.Length)
            {
                char c = template[i];

                if (c == '{')
                {
                    // Сохраняем накопленный текст
                    if (currentText.Length > 0)
                    {
                        tokens.Add(new TextToken(currentText.ToString()));
                        currentText.Clear();
                    }

                    // Ищем закрывающую скобку
                    int closeIndex = template.IndexOf('}', i + 1);
                    if (closeIndex == -1)
                    {
                        result.Errors.Add($"Незакрытая фигурная скобка в позиции {i + 1}.");
                        result.IsValid = false;
                        return result;
                    }

                    string placeholder = template.Substring(i + 1, closeIndex - i - 1);
                    var token = ParsePlaceholder(placeholder, i + 1, result);
                    if (token != null)
                        tokens.Add(token);

                    i = closeIndex + 1;
                }
                else if (c == '}')
                {
                    result.Errors.Add($"Неожиданная закрывающая скобка в позиции {i + 1}.");
                    result.IsValid = false;
                    return result;
                }
                else
                {
                    currentText.Append(c);
                    i++;
                }
            }

            // Добавляем оставшийся текст
            if (currentText.Length > 0)
                tokens.Add(new TextToken(currentText.ToString()));

            result.Tokens = tokens;

            // Проверки после разбора
            if (!result.HasNumberToken)
                result.Warnings.Add("В шаблоне отсутствует подстановка номера {N}. Все элементы получат одинаковый номер.");

            if (!result.HasLevelToken)
                result.Warnings.Add("В шаблоне отсутствует подстановка уровня {Уровень}. Номера могут повторяться на разных уровнях.");

            result.IsValid = result.Errors.Count == 0;
            return result;
        }

        private static TemplateToken ParsePlaceholder(string placeholder, int position, TemplateParseResult result)
        {
            if (string.IsNullOrWhiteSpace(placeholder))
            {
                result.Errors.Add($"Пустая подстановка в позиции {position}.");
                return null;
            }

            // {Уровень}
            if (placeholder == "Уровень")
                return new LevelToken(DefaultNoLevelText);

            // {N} или {N:000}
            if (placeholder.StartsWith("N"))
            {
                if (placeholder == "N")
                    return new NumberToken(0);

                if (placeholder.StartsWith("N:"))
                {
                    string paddingStr = placeholder.Substring(2);
                    if (string.IsNullOrEmpty(paddingStr))
                    {
                        result.Errors.Add($"Подстановка {placeholder} в позиции {position}: после ':' ожидается разрядность (нули).");
                        return null;
                    }

                    // Проверяем, что разрядность — только нули
                    if (!paddingStr.All(ch => ch == '0'))
                    {
                        result.Errors.Add($"Подстановка {placeholder} в позиции {position}: разрядность должна состоять только из нулей (например, {{N:000}}).");
                        return null;
                    }

                    int padding = paddingStr.Length;
                    if (padding == 0)
                    {
                        result.Errors.Add($"Подстановка {placeholder} в позиции {position}: разрядность не может быть нулевой.");
                        return null;
                    }

                    return new NumberToken(padding);
                }

                result.Errors.Add($"Неизвестная подстановка '{placeholder}' в позиции {position}. Допустимы: {{Уровень}}, {{N}}, {{N:000}}.");
                return null;
            }

            result.Errors.Add($"Неизвестная подстановка '{placeholder}' в позиции {position}. Допустимы: {{Уровень}}, {{N}}, {{N:000}}.");
            return null;
        }

        public static string Format(TemplateParseResult parseResult, ElementData data, int number)
        {
            if (!parseResult.IsValid)
                throw new InvalidOperationException("Нельзя форматировать невалидный шаблон.");

            var sb = new StringBuilder();
            foreach (var token in parseResult.Tokens)
                sb.Append(token.Format(data, number));

            return sb.ToString();
        }
    }
}