namespace HASCore.Models;

/// Description
/// <summary>
///		Holds the soundboard settings currently in effect and the defaults used when
///		no settings file can be loaded.
///	</summary>
///	
/// Additional information
/// <remarks>
///		The store is storage-format agnostic so that both the XML settings implementation
///		and the future JSON one can share the same runtime state.
/// </remarks>
public static class SoundboardSettingsStore
{
	/// Description
	/// <summary>
	///		Default delay in milliseconds between repeated sound plays
	///		while a hotkey is held down.
	/// </summary>
	public const Int32 DefaultHoldDelayInMs = 500;

	/// Description
	/// <summary>
	///		The settings used when no valid settings file can be loaded.
	/// </summary>
	internal static readonly SoundboardSettings DefaultSettings = new (
		enableSoundboardKeys: [],
		stopSoundKeys: [],
		loadXMLFiles: [new LoadXMLFile([], String.Empty)],
		minimizeToTray: true,
		playOverEachother: false,
		repeatOnHold: false,
		delayInMs: DefaultHoldDelayInMs,
		lastLoopbackDevice: String.Empty,
		lastPlaybackDevice: String.Empty
	);

	/// Description
	/// <summary>
	///		The soundboard settings currently in effect for the running application.
	/// </summary>
	internal static SoundboardSettings CurrentSettings = new ();

	/// Description
	/// <summary>
	///		Whether the settings file may be written automatically.
	///	</summary>
	///	
	/// Additional information
	/// <remarks>
	///		Disabled when the user declines to convert a legacy settings file, so the original
	///		file is not replaced by the in-memory defaults until the user explicitly saves.
	/// </remarks>
	internal static Boolean AllowAutomaticSave = true;
}
