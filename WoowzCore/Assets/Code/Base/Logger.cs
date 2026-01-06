public static class Logger{
    public static void Info (params object[] M){ WL.__Logger.Print(LogType.Info , M); }
    public static void Warn (params object[] M){ WL.__Logger.Print(LogType.Warn , M); }
    public static void Error(params object[] M){ WL.__Logger.Print(LogType.Error, M); }
    public static void Fatal(params object[] M){ WL.__Logger.Print(LogType.Fatal, M); }
    public static void Debug(params object[] M){ WL.__Logger.Print(LogType.Debug, M); }
}