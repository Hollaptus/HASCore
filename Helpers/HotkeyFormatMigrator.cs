using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace HASCore.Helpers;

///	Description
///	<summary>
///		Provides migration of legacy JNSoundboard XML settings files to the current HAS Core hotkey format.
///	</summary>
///	
///	Additional information
///	<remarks>
///		Old JNSoundboard XML files sometimes contained generic modifier key names (ControlKey, Menu, ShiftKey)
///		alongside specific left/right variants (LControlKey, RControlKey, etc.). These generics are redundant
///		and cause incorrect hotkey detection because the user does not actually press the generic modifier.
///		This class detects such legacy modifiers, prompts the user for conversion, and normalizes
///		the key lists in memory. The original file is never overwritten; it is up to the user,
///		through the application's save actions, to persist the converted document. Declining the
///		conversion cancels loading the file altogether.
///	</remarks>
///	
///	Usage
///	<example>
///		<code>
///			// Deserialize document using XmlSerializer; null means the user cancelled loading.
///			XDocument? document = HotkeyFormatMigrator.LoadAndMigrateXml("settings.xml");
///			if (document is null) return;
///		</code>
///	</example>
public static class HotkeyFormatMigrator
{
	///	Description
	///	<summary>
	///		Maps each legacy generic modifier to its left- and right-specific variants.
	///		The left variant is also the replacement used when a generic token remains alone.
	///	</summary>
	private static readonly Dictionary<String, (String Left, String Right)> GenericModifierVariants = new (StringComparer.Ordinal)
	{
		{ "ControlKey", ("LControlKey", "RControlKey") },
		{ "Menu", ("LMenu", "RMenu") },
		{ "ShiftKey", ("LShiftKey", "RShiftKey") }
	};

	///	Description
	///	<summary>
	///		Matches a leaf <c>Keys</c> element whose value is a legacy generic modifier token.
	///	</summary>
	///	
	///	Additional information
	///	<remarks>
	///		Leaf elements are written as a single text token, so a raw text scan can detect them
	///		without building an XML document. The pattern is derived from <see cref="GenericModifierVariants"/>
	///		so the modifier names are defined in one place.
	/// </remarks>
	private static readonly Regex LegacyKeyTokenRegex = new (
		$@"<Keys>\s*({String.Join("|", GenericModifierVariants.Keys)})\s*</Keys>",
		RegexOptions.Compiled | RegexOptions.CultureInvariant);

	///	Description
	///	<summary>
	///		Determines whether the specified XML document contains any legacy generic modifier key tokens
	///		(<c>ControlKey</c>, <c>Menu</c>, <c>ShiftKey</c>) in leaf <c>Keys</c> elements.
	///	</summary>
	/// 
	/// Parameters
	///	<param name="document">The XML document to inspect.</param>
	///	
	/// Return value
	/// <returns>
	/// 	<c>true</c> if a legacy generic modifier is found; otherwise, <c>false</c>.
	/// </returns>
	internal static Boolean ContainsLegacyGenericModifiers(XDocument document)
	{
		if (document is null)
			return false;

		// Only leaf <Keys> elements hold a single key token; containers must be skipped.
		return document.Descendants("Keys")
			.Where(element => !element.Elements("Keys").Any())
			.Select(element => (element.Value ?? String.Empty).Trim())
			.Any(GenericModifierVariants.ContainsKey);
	}

	///	Description
	///	<summary>
	///		Scans the raw text of an XML file for legacy generic modifier key tokens without
	///		building an XML document.
	///	</summary>
	///	
	/// Parameters
	/// <param name="path">Full path to the XML file to scan.</param>
	///	
	/// Return value
	/// <returns>
	///		<c>true</c> if a legacy generic modifier is found; otherwise, <c>false</c>.
	///	</returns>
	///	
	/// Additional information
	/// <remarks>
	///		This is the cheap pre-check used to decide whether a file has to go through the
	///		document-based migration at all.
	/// </remarks>
	internal static Boolean FileContainsLegacyGenericModifiers(String path)
	{
		if (String.IsNullOrEmpty(path) || !File.Exists(path))
			return false;

		return LegacyKeyTokenRegex.IsMatch(File.ReadAllText(path));
	}

	///	Description
	///	<summary>
	///	Normalizes all key lists in the specified XML document by removing redundant generic modifiers
	///	and mapping remaining generics to their left-specific variants.
	///	</summary>
	///	<param name="document">The XML document to normalize.</param>
	///	<returns><c>true</c> if any key list was changed; otherwise, <c>false</c>.</returns>
	internal static Boolean NormalizeDocument(XDocument document)
	{
		if (document is null)
			return false;

		Boolean changed = false;

		// Group leaf key elements by parent so each key list is normalized as a whole.
		List<IGrouping<XElement?, XElement>> leafGroups = [.. document.Descendants("Keys")
			.Where(element => !element.Elements("Keys").Any())
			.GroupBy(element => element.Parent)
			.Where(group => group.Key is not null)];

		foreach (IGrouping<XElement?, XElement> group in leafGroups)
		{
			XElement? parent = group.Key;
			List<XElement> leaves = [.. group];
			List<String> originalTokens = [.. leaves.Select(element => (element.Value ?? String.Empty).Trim())];
			List<String> normalizedTokens = NormalizeKeyList(originalTokens);

			if (!normalizedTokens.SequenceEqual(originalTokens, StringComparer.Ordinal))
			{
				changed = true;

				foreach (XElement leaf in leaves)
					leaf.Remove();

				foreach (String token in normalizedTokens)
					parent!.Add(new XElement("Keys", token));
			}
		}

		return changed;
	}

	///	Description
	///	<summary>
	///		Loads an XML file, detects legacy generic modifiers, and prompts the user for conversion.
	///		The conversion is applied to the in-memory document only; the file on disk is never modified.
	///	</summary>
	///	<param name="path">Full path to the XML file to load and migrate.</param>
	///	<returns>
	///		The loaded <see cref="XDocument"/>, normalized when the user confirms the conversion,
	///		or <c>null</c> when the user declines, which means the caller should cancel loading the file.
	///	</returns>
	///	<exception cref="ArgumentException">Thrown when <paramref name="path"/> is null or empty.</exception>
	///	<exception cref="FileNotFoundException">Thrown when the specified file does not exist.</exception>
	internal static XDocument? LoadAndMigrateXml(String path)
	{
		if (String.IsNullOrEmpty(path))
			throw new ArgumentException("Path cannot be null or empty.", nameof(path));

		if (!File.Exists(path))
			throw new FileNotFoundException("The settings file was not found.", path);

		XDocument document = XDocument.Load(path);

		if (ContainsLegacyGenericModifiers(document))
		{
			DialogResult result = MessageBox.Show(
				"It seems that the settings file you've tried to load is in the old format. Convert?\r\n\r\n" +
				"The conversion is done in memory only; the file on disk will not be changed. " +
				"If you want to keep the converted settings, save the file yourself afterwards.\r\n\r\n" +
				"Choosing \"No\" cancels loading this file.",
				"Old settings format detected",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question,
				MessageBoxDefaultButton.Button1
			);

			// Declining cancels loading altogether, so the legacy file is not used.
			if (result != DialogResult.Yes)
				return null;

			// Normalizing the in-memory document is enough; only the user saves the result.
			NormalizeDocument(document);
		}

		return document;
	}

	///	Description
	///	<summary>
	///	Normalizes a single list of key tokens by removing redundant generic modifiers,
	///	mapping remaining generics to left-specific variants, and deduplicating while preserving order.
	///	</summary>
	///	<param name="tokens">The original key tokens in order.</param>
	///	<returns>The normalized list of key tokens.</returns>
	private static List<String> NormalizeKeyList(List<String> tokens)
	{
		HashSet<String> tokenSet = new (tokens, StringComparer.Ordinal);

		// Drop a generic modifier when a specific left/right variant of it is also present.
		List<String> filtered = [.. tokens.Where(token => !IsRedundantGenericModifier(token, tokenSet))];

		// Map any remaining generic modifier to its left-specific variant, dropping duplicates.
		List<String> result = [];
		HashSet<String> seen = [with(StringComparer.Ordinal)];

		foreach (String token in filtered)
		{
			String mapped = GenericModifierVariants.TryGetValue(token, out (String Left, String Right) variants)
				? variants.Left
				: token;

			if (seen.Add(mapped))
				result.Add(mapped);
		}

		return result;
	}

	///	Description
	///	<summary>
	///		Determines whether the token is a legacy generic modifier that is redundant because
	///		a specific left or right variant of it is also present in the same key list.
	///	</summary>
	///	
	/// Parameters
	/// <param name="token">The key token to check.</param>
	/// <param name="tokenSet">All tokens of the key list being normalized.</param>
	///	
	/// Return value
	/// <returns><c>true</c> if the token is a redundant generic modifier; otherwise, <c>false</c>.</returns>
	private static Boolean IsRedundantGenericModifier(String token, HashSet<String> tokenSet)
		=> GenericModifierVariants.TryGetValue(token, out (String Left, String Right) variants)
			&& (tokenSet.Contains(variants.Left) || tokenSet.Contains(variants.Right));
}
