using System;
namespace Xunit
{
    [Flags] public enum TestPlatforms { None = 0, Windows = 1, Linux = 2, OSX = 4, Any = ~0 }
    [Flags] public enum TestRuntimes { None = 0, CoreCLR = 1, Mono = 2, Any = ~0 }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class ConditionalFactAttribute : FactAttribute { public ConditionalFactAttribute(Type t, params string[] n) { } }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class ConditionalClassAttribute : Attribute { public ConditionalClassAttribute(Type t, params string[] n) { } }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class ActiveIssueAttribute : Attribute { public ActiveIssueAttribute(string s) { } public ActiveIssueAttribute(string s, Type t, params string[] n) { } public ActiveIssueAttribute(string s, TestRuntimes r) { } public ActiveIssueAttribute(string s, TestPlatforms r) { } }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class PlatformSpecificAttribute : Attribute { public PlatformSpecificAttribute(TestPlatforms p) { } }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class SkipOnCoreClrAttribute : Attribute { public SkipOnCoreClrAttribute(string s) { } public SkipOnCoreClrAttribute(string s, TestPlatforms p) { } public SkipOnCoreClrAttribute(string s, RuntimeTestModes m) { } }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] public class SkipOnMonoAttribute : Attribute { public SkipOnMonoAttribute(string s) { } public SkipOnMonoAttribute(string s, TestPlatforms p) { } }
    [Flags] public enum RuntimeTestModes { Any = ~0, RegularRun = 1 }
    [Flags] public enum TargetFrameworkMonikers { None = 0, Netcoreapp = 1, NetFramework = 2, Any = ~0 }
}
