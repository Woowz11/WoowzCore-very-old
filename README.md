# HELLO MISINSPIRED, I SEE YOU))))))))))

## Rules
* Do not use TextMeshPro (only legacy)
* Folders system
	* Code - scripts, monobehaviours, etc. (only .cs)
	* Editor - for unity editor (not game)
	* Libs - for .dll files, libs (for example steamapi, discordapi)
	* Other - other
	* Render - render objects, pbr settings and etc.
	* Resources - game resources, gameobjects, scenes, scriptobjects, textures, models, etc.
* If you want to change something global, you need to discuss it
* Publish frequently on GitHub and saying what you're touching so we don't cross paths

## Unity Version
* Unity 6.2 (6000.2.10f1)

## Warning
* Scripts are updated only when the script content is updated, static variables will be saved between play test's

## Code Style
* We write comments in our own language; one code may have a comment in both English and Russian
* I always write variables and functions with a capital letter
	```
	public static int VersionMain = -1;
	public static string FullVersion{ ... }
	public static readonly bool Dev = ...
	public static readonly GameClient Client = new GameClient();
	public static void Quit(bool Error = false){ ... }
	```
* Variables that are unimportant, or that are best left alone, begin with ``__``
	```
	private static string __ChangeLog;
	public void __GetMessage(string Sender, string Message){ ... }
	```
* Also, if this variable is associated with a function, I specify it immediately after or before the function
	```
	private float __Timer = 100;
	public void Tick(){
		try{
			__Timer += WL.Thread.DTUR();
			if(__Timer >= 1){
				__Timer = 0;
				if(__Discord != null){
					__Discord.RunCallbacks();
				}
			}
		}catch(Exception e){
			Logger.Warn("Не получилось обновить Discord!", e);
		}
	}
	
	
	public void Start(){
		try{
			if(__Discord != null){ return; }
			
			__Discord = new Discord.Discord(..., (ulong)CreateFlags.NoRequireDiscord);
		 
			Logger.Info("Discord подключён!");
			
			// снизу временное
			ApplyActivity(new Activity{
				State = Application.isEditor ? "Я СОЗДАЛ ЭТО ГОВНО!!!!" : "ПОМОГИТЕ МНЕ(((",
				Details = "ВЕРСИЯ: " + Game.FullVersion
			});
		}catch(Exception e){
			Logger.Warn("Не получилось подключить Discord!", e);
		}
	}
	private Discord.Discord __Discord;
	
	
	/// <summary>
	/// Загрузка сцены по SceneID
	/// </summary>
	public void Go(int SceneID, long Seed){
		__Seed = Seed;
		Game.UI.GameOverlay.LoadingScreenLoad(SceneID);
	}
	public void Go(int SceneID){ Go(SceneID, WL.Math.Random.FastLong_Min_Max()); }
	
	public long __Seed = WL.Math.Random.FastLong_Min_Max();
	```
* An additional variable inside the function can be added to the end of the name ``__``
* Use a lot try-catch
* I use caching a lot

## Other
* I use rider to code
* Don't listen to other people....
* My UI location ![](Trash/UnityUI.png)
* Folder ``/Ideas``, for ideas, roadmap, references, bugs