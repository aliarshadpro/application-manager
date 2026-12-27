using System.Reflection;

namespace AliArshadPro.ApplicationManager.Common.Helpers;

public static class EnumHelper
{
    public static string DescriptionAttr<T>(this T source)
    {
        FieldInfo fi = source?.GetType().GetField(source.ToString()!)!;

        DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(
            typeof(DescriptionAttribute), false);

        if (attributes != null && attributes.Length > 0) return attributes[0].Description;
        else return source?.ToString()!;
    }

    public static string GetEnumDescription(Enum value)
    {
        FieldInfo fi = value.GetType().GetField(value.ToString())!;

        DescriptionAttribute[]? attributes = fi?.GetCustomAttributes(typeof(DescriptionAttribute), false) as DescriptionAttribute[];

        if (attributes != null && attributes.Any())
        {
            return attributes.First().Description;
        }

        return value!.ToString();
    }
}