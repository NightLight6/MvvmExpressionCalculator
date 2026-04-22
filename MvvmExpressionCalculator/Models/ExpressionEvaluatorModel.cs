using System;
using System.Data;
using System.Text.RegularExpressions;

namespace MvvmExpressionCalculator.Models
{
    public class ExpressionEvaluatorModel
    {
        private static readonly Regex AllowedChars = new Regex(@"^[0-9\+\-\*\/\(\)\.\s\,\^]+$");

        public string Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression))
                return "Введите выражение";

            expression = expression.Replace(',', '.').Trim();

            if (!AllowedChars.IsMatch(expression))
                return "Ошибка: недопустимые символы";

            try
            {
                var table = new DataTable();
                table.Columns.Add("expr", typeof(string), expression);
                var row = table.NewRow();
                table.Rows.Add(row);
                var result = row["expr"];
                return result?.ToString() ?? "Вычисление завершено без результата";
            }
            catch (DivideByZeroException)
            {
                return "Ошибка: деление на ноль";
            }
            catch (SyntaxErrorException)
            {
                return "Ошибка: некорректный синтаксис выражения";
            }
            catch (Exception ex)
            {
                return $"Ошибка вычисления: {ex.Message}";
            }
        }
    }
}