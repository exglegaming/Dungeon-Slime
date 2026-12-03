using DungeonSlime.Scenes;
using Microsoft.Xna.Framework.Media;
using MonoGameLibrary;

namespace DungeonSlime;

public class Game1() : Core("Dungeon Slime", 1280, 720, false)
{
	// The background theme song.
	private Song _themeSong;

	protected override void Initialize()
	{
		base.Initialize();

		// Start playing the background music.
		Audio.PlaySong(_themeSong);

		// Start the game with the title scene.
		ChangeScene(new TitleScene());
	}

	protected override void LoadContent()
	{
		// Load the background theme music.
		_themeSong = Content.Load<Song>("audio/theme");
	}
}
