using UnityEngine;

public static class WL{
	/// <summary>
	/// Вызывается после компиляции C# кода (если build, то перед запуском игры)
	/// </summary>
	public static void __InitGame(){
		if(__Initialized){ return; } __Initialized = true;
		
		Debug.Log("C# Скомпилирован!");
		
		// Init my own services
		Logger = new WLLogger();
		
		Debug.Log("Сервисы Запущены!");
	}
	private static bool __Initialized;
	
	/// <summary>
	/// Запускается при запуске игры
	/// </summary>
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void __StartGame(){
		if( __Started    ){ return;       } __Started = true;
		if(!__Initialized){ __InitGame(); }
		
		Debug.Log("--- WoowzCore Dev Test ---");
		Debug.Log("any debug info");

		Application.quitting += __StopGame;
		
		Debug.Log("--------------------------");
	}
	private static bool __Started;

	/// <summary>
	/// Запускается при закрытии игры
	/// </summary>
	private static void __StopGame(){
		if(!__Started){ return; } __Started = false;

		Debug.Log("Остановка...");
		Application.quitting -= __StopGame;
	}
	
	/// <summary>
	/// Используется для отправки сообщений
	/// </summary>
	public static WLLogger Logger{ get; private set; }
}