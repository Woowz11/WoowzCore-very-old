using UnityEditor;

[InitializeOnLoad]
public static class CompileHook{
    static CompileHook(){
        AssemblyReloadEvents.afterAssemblyReload += WL.__InitGame;
    }
}