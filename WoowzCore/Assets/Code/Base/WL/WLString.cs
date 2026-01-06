using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;

public class WLString{
    /// <summary>
    /// Заполняет строку указанными символами на указанную длину
    /// </summary>
    /// <param name="S">Строка</param>
    /// <param name="TargetLength">Длина</param>
    /// <param name="C">Символ</param>
    /// <param name="Direction">С какой стороны добавлять? Если Center, то с обоих</param>
    public string Pad(string S, int TargetLength, char C = '·', Direction Direction = Direction.Right){
        try{
            if(TargetLength <= 0){ throw new Exception("Указанная длина <= 0!"); }
            if(string.IsNullOrEmpty(S)){ return new string(C, TargetLength); }

            int Needed = TargetLength - S.Length;
            if(Needed <= 0){ return S; }

            switch(Direction){
                case Direction.Right: 
                    return S + new string(C, Needed);
                case Direction.Left: 
                    return new string(C, Needed) + S;
                default: 
                    int L = Needed / 2;
                    int R = Needed - L;
                    return new string(C, L) + S + new string(C, R);
            }
        }
        catch(Exception e){
            throw new Exception("Произошла ошибка при выполнении Pad!\nПеременные: " + TargetLength + ", '" + C + "', " + Direction + "\nСтрока: \"" + S + "\"", e);
        }
    }

    public string Array<T>(T[] A){
        if(A == null){ return "null"; }
        if(A.Length == 0){ return "[]"; }

        string[] Strings = new string[A.Length];
        for(int i = 0; i < A.Length; i++){
            Strings[i] = A[i]?.ToString() ?? "null";
        }
        
        return "[" + string.Join(", ", Strings) + "]";
    }
    
    public string Exception(Exception E){
        if(E == null){ return "null"; }

        List<Exception> Errors = new List<Exception>();
        Exception Current = E;
        while(Current != null){
            Errors.Add(Current);
            Current = Current.InnerException;
        }
        Errors.Reverse();

        int Count = Errors.Count;
        StringBuilder SB = new StringBuilder();

        SB.AppendLine(":" + Pad(": Ошибок x" + Count + " :", 8 + 13 + 8, '=', Direction.Center) + ":");
        foreach(Exception e in Errors){
            SB.AppendLine(SingleException(e));
        }
        
        return SB.ToString().TrimEnd();
    }

    public string SingleException(Exception E){
        if(E == null){ return "null"; }

        string Message = E.Message;
        if(string.IsNullOrWhiteSpace(Message)){ Message = E.GetType().Name; }

        StackFrame F  = new StackTrace(E, true).GetFrame(0);
        
        string FileName   = "?";
        string LineNumber = "?";
        string Method     = "?";

        if(F != null){
            LineNumber = F.GetFileLineNumber().ToString();
            
            string FilePath = F.GetFileName();
            if(!string.IsNullOrEmpty(FilePath)){
                FileName = System.IO.Path.GetFileName(FilePath);
                FileName = FileName.EndsWith(".cs") ? FileName[..^3] : FileName;
            }

            MethodBase M = F.GetMethod();
            if(M != null){
                Method = M.DeclaringType?.FullName + "." + M.Name;
            }
        }

        return Pad(Message, 75, ' ') + " [" + FileName + ":" + LineNumber + "] " + Method;
    }

    /// <summary>
    /// Сокращает строку на указанную длину
    /// </summary>
    public string Max(string S, int Max){
        if(string.IsNullOrEmpty(S) || Max <= 0){ return string.Empty; }

        StringInfo Info = new StringInfo(S);
        return Info.LengthInTextElements <= Max ? S : Info.SubstringByTextElements(0, Max);
    }
}