namespace HubSpot.Api.Models.Crm;

/// <summary>
/// The property definitions of a CRM object type.
/// </summary>
public class PropertyDefinitionPage
{
	/// <summary>
	/// The property definitions.
	/// </summary>
	public List<PropertyDefinition> Results { get; set; } = [];
}
