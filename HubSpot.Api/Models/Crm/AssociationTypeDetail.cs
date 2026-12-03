namespace HubSpot.Api.Models.Crm;

/// <summary>
/// One association type, as the version 4 API reports it.
/// </summary>
public class AssociationTypeDetail
{
	/// <summary>
	/// The category as HubSpot sends it, for example <c>HUBSPOT_DEFINED</c> or <c>USER_DEFINED</c>.
	/// </summary>
	public string Category { get; set; } = string.Empty;

	/// <summary>
	/// The association type id.
	/// </summary>
	public int TypeId { get; set; }

	/// <summary>
	/// The label, or null when the association type has none.
	/// </summary>
	public string? Label { get; set; }
}
