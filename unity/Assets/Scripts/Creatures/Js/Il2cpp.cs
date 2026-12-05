// What the compiled rig asks of IL2CPP (the phone's build): the attributes it reads, by their full names, and a cast
// without a check. Plain C# elsewhere (the Editor, the tests), where they change nothing.
// 2026-11-30 (a disassembly of the A15 build): each inlined `ToNum` was ~12 instructions (the method's metadata flag,
// the class-init checks of Rt and Tag, three loads to reach Tag.Num) where two do. So the hot paths here name no type,
// no static field and no string: a value says what it is in a number (V.B), and Rt and its friends have no static
// constructor in an IL2CPP build (Rt.Boot sets them up: App/RigBoot).
using System;

[assembly: Unity.IL2CPP.CompilerServices.Il2CppSetOption(Unity.IL2CPP.CompilerServices.Option.NullChecks, false)]
[assembly: Unity.IL2CPP.CompilerServices.Il2CppSetOption(Unity.IL2CPP.CompilerServices.Option.ArrayBoundsChecks, false)]

namespace Unity.IL2CPP.CompilerServices
{
    enum Option { NullChecks = 1, ArrayBoundsChecks = 2, DivideByZeroChecks = 3 }

    [AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Struct | AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Delegate, Inherited = false, AllowMultiple = true)]
    sealed class Il2CppSetOptionAttribute : Attribute
    {
        public Option Option { get; }
        public object Value { get; }
        public Il2CppSetOptionAttribute(Option option, object value) { Option = option; Value = value; }
    }
}

namespace System.Runtime.CompilerServices
{
    /// <summary>IL2CPP does these by their full names (its own il2cpp_unsafe_as): no code at all. Elsewhere, the checked
    /// cast.</summary>
    static class Unsafe
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T As<T>(object o) where T : class => (T)o;
#if ENABLE_IL2CPP && !UNITY_EDITOR
        public static ref TTo As<TFrom, TTo>(ref TFrom source) => throw new NotSupportedException();
#endif
    }
}
