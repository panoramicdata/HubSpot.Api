namespace HubSpot.Api.Models.Crm;

/// <summary>
/// The associations of one object.
/// </summary>
public class AssociationBatchReadResult
{
	/// <summary>
	/// The object the associations are from.
	/// </summary>
	public required ObjectId From { get; set; }

	/// <summary>
	/// The associated objects.
	/// </summary>
	public List<AssociationBatchReadTo> To { get; set; } = [];

	/// <summary>
	/// Present when there are more associations to read for this object.
	/// </summary>
	public Paging? Paging { get; set; }
}
