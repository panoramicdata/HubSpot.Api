namespace HubSpot.Api.Models.Crm;

/// <summary>
/// The definition of one property of a CRM object type.
/// </summary>
public class PropertyDefinition
{
	/// <summary>
	/// The internal name, used when requesting the property.
	/// </summary>
	public required string Name { get; set; }

	/// <summary>
	/// The display label.
	/// </summary>
	public string? Label { get; set; }

	/// <summary>
	/// The data type, for example <c>string</c>, <c>number</c> or <c>datetime</c>.
	/// </summary>
	public string? Type { get; set; }

	/// <summary>
	/// The form field type, for example <c>text</c> or <c>select</c>.
	/// </summary>
	public string? FieldType { get; set; }

	/// <summary>
	/// Whether HubSpot calculates the value, so it cannot be written.
	/// </summary>
	public bool? Calculated { get; set; }

	/// <summary>
	/// Whether the property is archived.
	/// </summary>
	public bool? Archived { get; set; }
}
