namespace HASCore.Models;

/// Description
/// <summary>
///		Represents the data for editing a sound hotkey.
/// </summary>
///	
/// Parameters
/// <param name="Keys">The key combination as a string (e.g., "Ctrl+A").</param>
/// <param name="SoundLocation">The file path to the sound.</param>
/// <param name="WindowTitle">The window restriction (or empty for no restriction).</param>
public record SoundHotkeyEditData(String Keys, String SoundLocation, String? WindowTitle = null);
