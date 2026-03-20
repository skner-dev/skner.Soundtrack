using System;
using System.ComponentModel;
using System.Reflection;

namespace skner.Soundtrack.Editor.Extensions
{
    public static class EnumExtensions
    {

        public static string GetDescription(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            var descriptionAttribute = field.GetCustomAttribute<DescriptionAttribute>();
            return descriptionAttribute != null ? descriptionAttribute.Description : value.ToString();
        }

    }
}
