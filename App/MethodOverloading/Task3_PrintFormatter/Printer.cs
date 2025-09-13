using System;
using System.Collections.Generic;
using System.Globalization;

namespace App.MethodOverloading.Task3_PrintFormatter;

public static class Printer
{
    /// <summary>
    /// Преобразует целое число в строку
    /// </summary>
    public static string Print(int value)
    {
        return value.ToString();
    }

    /// <summary>
    /// Форматирует double с указанным количеством десятичных знаков
    /// Использует инвариантную культуру для гарантии точки в качестве разделителя
    /// </summary>
    public static string Print(double value, int decimals)
    {
        if (decimals < 0)
            throw new ArgumentException("Количество десятичных знаков не может быть отрицательным.", nameof(decimals));

        return value.ToString($"F{decimals}", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Объединяет массив целых чисел через запятую.
    /// Если массив null или пуст — возвращает "<empty>"
    /// </summary>
    public static string Print(params int[] values)
    {
        if (values == null || values.Length == 0)
            return "<empty>";

        return string.Join(", ", values);
    }

    /// <summary>
    /// Универсальный метод для любой последовательности T
    /// Если коллекция null или пуста — возвращает "<empty>"
    /// </summary>
    public static string Print<T>(IEnumerable<T> values)
    {
        if (values == null)
            return "<empty>";

        var list = new List<T>(values);

        if (list.Count == 0)
            return "<empty>";

        return string.Join(", ", list);
    }
}