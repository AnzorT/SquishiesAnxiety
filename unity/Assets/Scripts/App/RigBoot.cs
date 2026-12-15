// The compiled rig's runtime set up before anything uses it (Creatures/Js/Rt.Boot): an IL2CPP build gives those classes
// no static constructors (Creatures/Js/Il2cpp.cs says why), so this is the first thing that runs.
using SquishSquad.Creatures.Js;
using UnityEngine;

namespace SquishSquad.App
{
    static class RigBoot
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Boot() => Rt.Boot();
    }
}
