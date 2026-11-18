using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using HASCore.Helpers;
using HASCore.Models;

namespace HASCore.Soundboard;

///	Description
///	<summary>
///		Provides the XML read and write helpers for the application's settings files.
///	</summary>
///	
///	Additional information
///	<remarks>
///		Only XML-specific serialization lives here; the settings data itself is defined in
///		<see cref="HASCore.Models"/> so that other storage formats (such as JSON) can reuse it.
///		Hotkey files written by older versions are normalized through <see cref="HotkeyFormatMigrator"/>
///		before they are deserialized.
///	</remarks>
public static class XMLSettings
{
	/// Description
	/// <summary>
	///		Serializes the specified object to an XML file, overwriting the file if it already exists.
	///	</summary>
	///	
	/// Parameters
	/// <param name="kl">The object to serialize.</param>
	/// <param name="xmlLoc">The full path of the XML file to write.</param>
	internal static void WriteXML(Object kl, String xmlLoc)
	{
		XmlSerializer serializer = new (kl.GetType());

		// Serializing into a memory buffer first lets the exact bytes be written to the file in one go.
		using MemoryStream memStream = new ();
		using (StreamWriter stream = new (memStream, Encoding.Unicode))
		{
			XmlWriterSettings settings = new ()
			{
				Indent = true,
				OmitXmlDeclaration = true
			};

			using XmlWriter writer = XmlWriter.Create(stream, settings);
			XmlSerializerNamespaces emptyNamepsaces = new ([XmlQualifiedName.Empty]);
			serializer.Serialize(writer, kl, emptyNamepsaces);
		}

		// The writer and stream are disposed by now, so the buffered XML is fully flushed.
		Int32 count = (Int32)memStream.Length;

		Byte[] arr = new Byte[count];
		memStream.Seek(0, SeekOrigin.Begin);

		memStream.Read(arr, 0, count);

		using BinaryWriter binWriter = new (File.Open(xmlLoc, FileMode.Create));
		binWriter.Write(arr);
	}

	/// Description
	/// <summary>
	///		Deserializes the XML content exposed by the specified reader into an object of the given type.
	///	</summary>
	///	
	/// Parameters
	/// <param name="type">The type to deserialize the XML into.</param>
	/// <param name="reader">The reader positioned at the XML content to deserialize.</param>
	///	
	/// Return value
	/// <returns>The deserialized object, or <c>null</c> if the content cannot be deserialized.</returns>
	private static Object? DeserializeXML(Type type, XmlReader reader)
	{
		XmlSerializer serializer = new (type);

		// Content that does not match the expected structure cannot be deserialized.
		if (serializer.CanDeserialize(reader))
			return serializer.Deserialize(reader)!;
		else return null;
	}

	/// Description
	/// <summary>
	///		Deserializes an XML file into an object of the specified type.
	///	</summary>
	///	
	/// Parameters
	/// <param name="type">The type to deserialize the XML file into.</param>
	/// <param name="xmlLoc">The full path of the XML file to read.</param>
	///	
	/// Return value
	/// <returns>The deserialized object, or <c>null</c> if the file cannot be deserialized.</returns>
	internal static Object? ReadXML(Type type, String xmlLoc)
	{
		// Open the reader from the file path and delegate the actual deserialization.
		using XmlReader reader = XmlReader.Create(xmlLoc);
		return DeserializeXML(type, reader);
	}

	/// Description
	/// <summary>
	///		Deserializes an in-memory XML document into an object of the specified type.
	///	</summary>
	///	
	/// Parameters
	/// <param name="type">The type to deserialize the document into.</param>
	/// <param name="document">The XML document to read from.</param>
	///	
	/// Return value
	/// <returns>The deserialized object, or <c>null</c> if the document cannot be deserialized.</returns>
	internal static Object? ReadXML(Type type, XDocument document)
	{
		// Reading from the in-memory document avoids touching the file on disk again.
		using XmlReader reader = document.CreateReader();
		return DeserializeXML(type, reader);
	}

	/// Description
	/// <summary>
	///		Writes <see cref="SoundboardSettingsStore.CurrentSettings"/> to the default <c>settings.xml</c>
	///		file next to the executable.
	///	</summary>
	///	
	/// Parameters
	/// <param name="force">
	///		When <c>true</c>, the file is written even if automatic saving is disabled, and
	///		automatic saving is re-enabled afterwards.
	///	</param>
	internal static void SaveSoundboardSettingsXML(Boolean force = false)
	{
		// The user may have declined to convert the legacy settings file, which must not be
		// replaced by the in-memory defaults until the settings are explicitly saved.
		if (!force && !SoundboardSettingsStore.AllowAutomaticSave) return;

		WriteXML(SoundboardSettingsStore.CurrentSettings, $"{Path.GetDirectoryName(Application.ExecutablePath)}\\settings.xml");

		// An explicit save means the file on disk is current again, so automatic saving resumes.
		SoundboardSettingsStore.AllowAutomaticSave = true;
	}

	/// Description
	/// <summary>
	///		Loads the default <c>settings.xml</c> file next to the executable into
	///		<see cref="SoundboardSettingsStore.CurrentSettings"/>.
	///	</summary>
	///	
	/// Additional information
	/// <remarks>
	///		If the file does not exist, the default settings are written instead. If the file is in the
	///		legacy JNSoundboard format, the user is asked to convert it. Declining cancels loading it,
	///		falls back to the defaults, and stops automatic saving so the original file is left untouched.
	/// </remarks>
	internal static void LoadSoundboardSettingsXML()
	{
		// File path for default settings loaded on startup.
		String filePath = $"{Path.GetDirectoryName(Application.ExecutablePath)}\\settings.xml";

		// Trying to get the settings XML file if it exists.
		if (File.Exists(filePath))
		{
			SoundboardSettings? settings;

			try
			{
				// Legacy files are migrated in memory first; current files are deserialized directly.
				if (HotkeyFormatMigrator.FileContainsLegacyGenericModifiers(filePath))
				{
					XDocument? document = HotkeyFormatMigrator.LoadAndMigrateXml(filePath);

					// The user declined to convert the legacy file. Continue with the defaults, but
					// block automatic saving so the declined file is not overwritten by them.
					if (document is null)
					{
						SoundboardSettingsStore.CurrentSettings = SoundboardSettingsStore.DefaultSettings;
						SoundboardSettingsStore.AllowAutomaticSave = false;
						return;
					}

					// Reading the migrated document and casting it as SoundboardSettings object.
					settings = ReadXML(typeof(SoundboardSettings), document) as SoundboardSettings;
				}
				else
				{
					// Reading the file and casting it as SoundboardSettings object.
					settings = ReadXML(typeof(SoundboardSettings), filePath) as SoundboardSettings;
				}
			}
			catch
			{
				// A malformed or unreadable settings file falls back to the defaults.
				SoundboardSettingsStore.CurrentSettings = SoundboardSettingsStore.DefaultSettings;
				return;
			}

			if (settings == null)
			{
				// Content that could not be deserialized also falls back to the defaults.
				SoundboardSettingsStore.CurrentSettings = SoundboardSettingsStore.DefaultSettings;
				return;
			}

			// Older settings files may lack some values, so fill in safe defaults.
			settings.StopSoundKeys ??= [];
			settings.LoadXMLFiles ??= [];
			settings.LastPlaybackDevice ??= String.Empty;
			settings.LastLoopbackDevice ??= String.Empty;
			settings.DelayInMs ??= SoundboardSettingsStore.DefaultHoldDelayInMs;

			// Load the new settings as CurrentSettings.
			SoundboardSettingsStore.CurrentSettings = settings;
		}
		else
		{
			// No settings file exists yet, so create one from the defaults.
			WriteXML(SoundboardSettingsStore.DefaultSettings, filePath);
			SoundboardSettingsStore.CurrentSettings = SoundboardSettingsStore.DefaultSettings;
		}
	}
}
