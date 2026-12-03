namespace HubSpot.Api.Models.Crm;

/// <summary>
/// One associated object, with every association type that links it.
/// </summary>
public class AssociationBatchReadTo
{
	/// <summary>
	/// The associated object id.
	/// </summary>
	public required long ToObjectId { get; set; }

	/// <summary>
	/// The association types linking the two objects.
	/// </summary>
	public List<AssociationTypeDetail> AssociationTypes { get; set; } = [];
}
