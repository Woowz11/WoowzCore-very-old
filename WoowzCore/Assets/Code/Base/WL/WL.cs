using System;
using Mono.Cecil.Cil;
using UnityEngine;

public static class WL{
	/// <summary>
	/// Вызывается после компиляции C# кода (если build, то перед запуском игры)
	/// </summary>
	public static void __InitGame(){
		if(__Initialized){ return; } __Initialized = true;
		
		Debug.Log("C# Скомпилирован!");
		
		// Init my own services
		  String = new WLString();
		__Logger = new WLLogger();

		try{
			Logger.Info("Сервисы Запущены!");
		}catch(Exception e){
			Logger.Fatal("Произошла ошибка при инициализации игры!", e);
		}
	}
	private static bool __Initialized;
	
	/// <summary>
	/// Запускается при запуске игры
	/// </summary>
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void __StartGame(){
		if( __Started    ){ return;       } __Started = true;
		if(!__Initialized){ __InitGame(); }

		try{
			Logger.Info("--- WoowzCore Dev Test ---");
			Logger.Info("any debug info");

			Application.quitting += __StopGame;
		
			Logger.Info("--------------------------");
		}catch(Exception e){
			Logger.Fatal("Произошла ошибка при запуске игры!", e);
		}
	}
	private static bool __Started;

	/// <summary>
	/// Запускается при закрытии игры
	/// </summary>
	private static void __StopGame(){
		if(!__Started){ return; } __Started = false;

		Application.quitting -= __StopGame;
		
		try{
			Logger.Info("Остановка...");
		}catch(Exception e){
			Logger.Fatal("Произошла ошибка при остановке игры!", e);
		}
	}
	
	/// <summary>
	/// Используется для отправки сообщений
	/// </summary>
	public static WLLogger __Logger{ get; private set; }
	
	/// <summary>
	/// Используется для работы со строками
	/// </summary>
	public static WLString String{ get; private set; }
}