namespace HASCore.Models;

/// Description
/// <summary>
///		Represents a single hotkey entry that maps a key combination to one or more sound files.
/// </summary>
public class SoundHotkey
{
	/// Description
	/// <summary>
	///		Initializes a new instance of the <see cref="SoundHotkey"/> class.
	/// </summary>
	public SoundHotkey() { }

	/// Description
	/// <summary>
	///		Initializes a new instance of the <see cref="SoundHotkey"/> class with the specified values.
	/// </summary>
	///	
	/// Parameters
	/// <param name="keys">The key combination that triggers the sound.</param>
	/// <param name="windowTitle">The window title the hotkey is restricted to, or an empty string for no restriction.</param>
	/// <param name="soundLocs">The locations of the sound files that can be played.</param>
	public SoundHotkey(List<Keys> keys, String windowTitle, List<String> soundLocs)
	{
		Keys = keys;
		WindowTitle = windowTitle;
		SoundLocations = soundLocs;
	}

	/// Description
	/// <summary>
	///		The key combination that triggers the sound.
	/// </summary>
	public List<Keys>? Keys { get; set; } = null;

	/// Description
	/// <summary>
	///		The window title the hotkey is restricted to, or <c>null</c> for no restriction.
	/// </summary>
	public String? WindowTitle { get; set; } = null;

	/// Description
	/// <summary>
	///		The locations of the sound files associated with the hotkey.
	/// </summary>
	public List<String> SoundLocations { get; set; } = [];
}
