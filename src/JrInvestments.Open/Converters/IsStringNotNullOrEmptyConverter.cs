namespace JrInvestments.Open.Converters;

using System.Globalization;

/// <summary>
/// Converter que retorna true se a string não for nula ou vazia
/// </summary>
public class IsStringNotNullOrEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return !string.IsNullOrEmpty(value as string);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

