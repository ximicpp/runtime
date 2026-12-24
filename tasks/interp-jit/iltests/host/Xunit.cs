using System;
namespace Xunit
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class FactAttribute : Attribute { public string Skip { get; set; } }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class TheoryAttribute : FactAttribute { }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class InlineDataAttribute : Attribute { public InlineDataAttribute(params object[] d) { } }
}
