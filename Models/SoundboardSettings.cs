namespace HASCore.Models;

/// Description
/// <summary>
///		Represents the contents of the main application settings file.
/// </summary>
[Serializable]
public class SoundboardSettings
{
	/// Description
	/// <summary>
	///		Initializes a new instance of the <see cref="SoundboardSettings"/> class.
	/// </summary>
	public SoundboardSettings() { }

	/// Description
	/// <summary>
	///		Initializes a new instance of the <see cref="SoundboardSettings"/> class with the specified values.
	/// </summary>
	///	
	/// Parameters
	/// <param name="enableSoundboardKeys">The key combination that toggles the soundboard's enabled state.</param>
	/// <param name="stopSoundKeys">The key combination that stops all currently playing sounds.</param>
	/// <param name="loadXMLFiles">The hotkeys that load sound hotkey settings files.</param>
	/// <param name="minimizeToTray">Whether minimizing the window hides it to the system tray.</param>
	/// <param name="playOverEachother">Whether new sounds play over the ones already playing.</param>
	/// <param name="repeatOnHold">Whether a hotkey repeats its sound while held down.</param>
	/// <param name="delayInMs">The delay in milliseconds between repeated sound plays.</param>
	/// <param name="lastPlaybackDevice">The name of the playback device used last.</param>
	/// <param name="lastLoopbackDevice">The name of the loopback device used last.</param>
	public SoundboardSettings(
		List<Keys> enableSoundboardKeys,
		List<Keys> stopSoundKeys,
		List<LoadXMLFile> loadXMLFiles,
		Boolean minimizeToTray,
		Boolean playOverEachother,
		Boolean repeatOnHold,
		Int32 delayInMs,
		String lastPlaybackDevice,
		String lastLoopbackDevice)
	{
		EnableSoundboardKeys = enableSoundboardKeys;
		StopSoundKeys = stopSoundKeys;
		LoadXMLFiles = loadXMLFiles;
		MinimizeToTray = minimizeToTray;
		PlayOverEachother = playOverEachother;
		RepeatOnHold = repeatOnHold;
		DelayInMs = delayInMs;
		LastPlaybackDevice = lastPlaybackDevice;
		LastLoopbackDevice = lastLoopbackDevice;
	}

	/// Description
	/// <summary>
	///		The key combination that toggles the soundboard's enabled state.
	/// </summary>
	public List<Keys>? EnableSoundboardKeys;

	/// Description
	/// <summary>
	///		The key combination that stops all currently playing sounds.
	/// </summary>
	public List<Keys>? StopSoundKeys;

	/// Description
	/// <summary>
	///		The hotkeys that load sound hotkey settings files.
	/// </summary>
	public List<LoadXMLFile>? LoadXMLFiles;

	/// Description
	/// <summary>
	///		Whether minimizing the window hides it to the system tray.
	/// </summary>
	public Boolean? MinimizeToTray;

	/// Description
	/// <summary>
	///		Whether new sounds play over the ones that are already playing.
	/// </summary>
	public Boolean? PlayOverEachother;

	/// Description
	/// <summary>
	///		Whether a hotkey repeats its sound while it is held down.
	/// </summary>
	public Boolean? RepeatOnHold;

	/// Description
	/// <summary>
	///		The delay in milliseconds between repeated sound plays.
	/// </summary>
	public Int32? DelayInMs;

	/// Description
	/// <summary>
	///		The name of the playback device that was used last.
	/// </summary>
	public String? LastPlaybackDevice;

	/// Description
	/// <summary>
	///		The name of the loopback device that was used last.
	/// </summary>
	public String? LastLoopbackDevice;
}
