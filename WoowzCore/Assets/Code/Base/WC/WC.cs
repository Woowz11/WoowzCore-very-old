// Water Closet)))) not WoowzCore - i delete this comment later..., just for joke

using UnityEngine;
using UnityEngine.Rendering;

namespace Code.Base.WC{
	public static class WC{
		/// <summary>
		/// Вызывается после компиляции C# кода (если build, то перед запуском игры)
		/// </summary>
		public static void __InitGame(){
			if(__Initialized){ return; } __Initialized = true;
			
			Debug.Log("C# Compiled!");
		}
		private static bool __Initialized;
		
		/// <summary>
		/// Запускается при запуске игры
		/// </summary>
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void __StartGame(){
			if(__Started){ return; } __Started = true;
			if(!__Initialized){ __InitGame(); }

			// ONLY RUNS ONCE, when c# code recompiled and game launched
			
			Debug.Log("--- WoowzCore Dev Test ---");
			Debug.Log("?");

			// Init my own services
			
			Logger = new WCLogger();

			Application.quitting += __StopGame;
			
			Debug.Log("--------------------------");
		}
		private static bool __Started;

		/// <summary>
		/// Запускается при закрытии игры
		/// </summary>
		private static void __StopGame(){
			if(!__Started){ return; } __Started = false;

			Debug.Log("Stopping...");
			Application.quitting -= __StopGame;
		}
		
		/// <summary>
		/// Используется для отправки сообщений
		/// </summary>
		public static WCLogger Logger{ get; private set; }
	}
}