namespace Mto.Domain.Model;

internal static class Guard
{
    public static string Text(string value, int maxLength, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, name);
        value = value.Trim();
        if (value.Length > maxLength)
            throw new ArgumentOutOfRangeException(name, $"Maximum length: {maxLength}.");
        return value;
    }

    public static Guid Id(Guid value, string name)
    {
        if (value == Guid.Empty) throw new ArgumentException("Id must not be empty.", name);
        return value;
    }

    public static Guid? OptionalId(Guid? value, string name) => value is null ? null : Id(value.Value, name);

    public static DateTime Date(DateTime value, string name)
    {
        if (value == default) throw new ArgumentException("Date must be specified.", name);
        return value;
    }
}
