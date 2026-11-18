namespace HASCore.Models;

/// Description
/// <summary>
///		Represents the contents of a sound hotkey settings file.
/// </summary>
[Serializable]
public class Settings
{
	/// Description
	/// <summary>
	///		Initializes a new instance of the <see cref="Settings"/> class.
	/// </summary>
	public Settings() { }

	/// Description
	/// <summary>
	///		Initializes a new instance of the <see cref="Settings"/> class with the specified hotkeys.
	/// </summary>
	///	
	/// Parameters
	/// <param name="sh">The sound hotkeys to store.</param>
	public Settings(List<SoundHotkey> sh)
	{
		SoundHotkeys = sh;
	}

	/// Description
	/// <summary>
	///		The sound hotkeys stored in the file.
	/// </summary>
	public List<SoundHotkey>? SoundHotkeys;
}
