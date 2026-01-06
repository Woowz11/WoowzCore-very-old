using System;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using Debug = UnityEngine.Debug;

public enum LogType : ushort {
    Info  = 'I',
    Warn  = 'W',
    Error = 'E',
    Fatal = 'F',
    Debug = 'D'
}

public class WLOutputStream : ILogHandler{
    public ILogHandler DefaultUnityLogger;
        
    public void LogFormat(UnityEngine.LogType Type, UnityEngine.Object Context, string Format, params object[] Args){
        string Message = string.Format(Format, Args);
        switch (Type){
            case UnityEngine.LogType.Error:
            case UnityEngine.LogType.Assert:
            case UnityEngine.LogType.Exception:
                WL.__Logger.Print(LogType.Error, Message);
                break;
                
            case UnityEngine.LogType.Warning:
                WL.__Logger.Print(LogType.Warn, Message);
                break;
                
            default:
                WL.__Logger.Print(LogType.Info, Message);
                break;
        }
    }
        
    public void LogException(Exception E, UnityEngine.Object Context){
        WL.__Logger.Print(LogType.Fatal, E);
    }
}

public class WLLogger{
     private readonly ILogHandler __DefaultLogHandler;

    public const bool UseUnityLogger = false;
    
    /// <summary>
    /// Ивент на приходящие сообщение
    /// </summary>
    public event Action<LogType, string> OnLogMessage;

    public WLLogger(){
        if(Debug.unityLogger.logHandler is WLOutputStream){
            __DefaultLogHandler = ((WLOutputStream)Debug.unityLogger.logHandler).DefaultUnityLogger;
        }else{
            __DefaultLogHandler = Debug.unityLogger.logHandler;
        }

        if(!UseUnityLogger){
            WLOutputStream MyLogger = new WLOutputStream{ DefaultUnityLogger = __DefaultLogHandler };
            Debug.unityLogger.logHandler = MyLogger;
        }
    }
    
    public string __PrefixTime(){
        return "[" + DateTime.Now.ToString("HH:mm:ss:fff") + "]";
    }
    
    public string __PrefixLocation(){
        StackFrame F = new StackTrace(true).GetFrame(4);

        string FileName   = "?";
        string LineNumber = "?";

        bool HasFile = true;

        if(F != null){
            LineNumber = F.GetFileLineNumber().ToString();
            
            string FilePath = F.GetFileName();
            if(!string.IsNullOrEmpty(FilePath)){
                FileName = System.IO.Path.GetFileName(FilePath);
                FileName = FileName.EndsWith(".cs") ? FileName[..^3] : FileName;
            }else{
                HasFile = false;
            }
        }
        
        string Location = (F == null || !HasFile) ? "?" : FileName + ":" + LineNumber;
        if(__PrefixLocationMax < Location.Length){ __PrefixLocationMax = Location.Length; }
        return "[" + WL.String.Pad(Location, __PrefixLocationMax, '.', Direction.Center) + "]";
    }
    private int __PrefixLocationMax = 1;

    public string __PrefixInfo(){
        return __PrefixTime() + __PrefixLocation();
    }

    public string __Prefix(LogType Type, bool NewLine, string Info){
        try{
            return (NewLine ? "~" : (char)Type) + ":" + Info;
        }
        catch(Exception e){
            throw new Exception("Произошла ошибка при создании префикса!\nПараметры: ", e);
        }
    }
    
    // ReSharper disable Unity.PerformanceAnalysis
    public void Print(LogType Type, params object[] Message){
        for(int i = 0; i < Message.Length; i++){
            if(Message[i] is Exception e){
                Message[i] = (Message.Length == 1 ? "" : "\n") + WL.String.Exception(e);
            }
        }
        
        string Message_ = string.Join(" ", Message.Select(x => x?.ToString() ?? "null"));
        
        try{
            if(Message_.EndsWith("\n")){ Message_ = Message_.Substring(0, Message_.Length - 1); }

            string PrefixInfo = __PrefixInfo();
            
            bool First = true;
            foreach(string Line in Message_.Split(new[]{ '\n' }, StringSplitOptions.None)){
                string Result = __Prefix(Type, !First, PrefixInfo) + ": " + Line;

                if(!__IsHandleLogEvent){
                    try{
                        __IsHandleLogEvent = true;
                        OnLogMessage?.Invoke(Type, Result);
                    }
                    catch(Exception e){
                        Logger.Error("Произошла ошибка при вызове ивента на Logger!", e);
                    }
                    finally{
                        __IsHandleLogEvent = false;
                    }
                }

                switch(Type){
                    case LogType.Info : __DefaultLogHandler.LogFormat(UnityEngine.LogType.Log    , null, "{0}"                       , Result); break;
                    case LogType.Warn : __DefaultLogHandler.LogFormat(UnityEngine.LogType.Warning, null, "<color=#FFFF00>{0}</color>", Result); break;
                    case LogType.Error: __DefaultLogHandler.LogFormat(UnityEngine.LogType.Error  , null, "<color=#FF0000>{0}</color>", Result); break;
                    case LogType.Fatal: __DefaultLogHandler.LogFormat(UnityEngine.LogType.Error  , null, "<color=#FF00FF>{0}</color>", Result); break;
                    case LogType.Debug: __DefaultLogHandler.LogFormat(UnityEngine.LogType.Log    , null, "<color=#00FFFF>{0}</color>", Result); break;
                }

                First = false;
            }
        }catch (Exception e){
            throw new Exception("Произошла ошибка при отправке сообщения типа [" + Type + "]!\nСообщение: " + Message_, e);
        }
    }
    private bool __IsHandleLogEvent;
}