namespace HubSpot.Api.Models.Crm;

/// <summary>
/// One object to read associations for.
/// </summary>
public class AssociationBatchReadInput
{
	/// <summary>
	/// The object id.
	/// </summary>
	public required string Id { get; set; }

	/// <summary>
	/// The paging cursor from a previous result for this object, or null for the first page.
	/// </summary>
	public string? After { get; set; }
}
