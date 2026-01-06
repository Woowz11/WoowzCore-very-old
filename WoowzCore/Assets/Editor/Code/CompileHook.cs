using Code.Base.WC;
using UnityEditor;

[InitializeOnLoad]
public static class CompileHook{
    static CompileHook(){
        AssemblyReloadEvents.afterAssemblyReload += WC.__InitGame;
    }
}