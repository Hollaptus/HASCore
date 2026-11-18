namespace HASCore.Models;

/// Description
/// <summary>
///		Represents a hotkey that loads a hotkey settings file when pressed.
/// </summary>
public class LoadXMLFile
{
	/// Description
	/// <summary>
	///		Initializes a new instance of the <see cref="LoadXMLFile"/> class.
	/// </summary>
	public LoadXMLFile() { }

	/// Description
	/// <summary>
	///		Initializes a new instance of the <see cref="LoadXMLFile"/> class with the specified values.
	/// </summary>
	///	
	/// Parameters
	/// <param name="keys">The key combination that loads the settings file.</param>
	/// <param name="xmlLocation">The full path of the settings file to load.</param>
	public LoadXMLFile(List<Keys> keys, String xmlLocation)
	{
		Keys = keys;
		XMLLocation = xmlLocation;
	}

	/// Description
	/// <summary>
	///		The key combination that loads the settings file.
	/// </summary>
	public List<Keys>? Keys;

	/// Description
	/// <summary>
	///		The full path of the settings file to load.
	/// </summary>
	public String? XMLLocation;
}
