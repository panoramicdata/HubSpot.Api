namespace HubSpot.Api.Models.Crm;

/// <summary>
/// The request body of <see cref="Interfaces.Crm.IObjects.BatchReadAsync"/>.
/// </summary>
public class ObjectBatchReadRequest
{
	/// <summary>
	/// The objects to read, at most 100.
	/// </summary>
	public required List<ObjectId> Inputs { get; set; }

	/// <summary>
	/// The properties to return.
	/// </summary>
	public List<string> Properties { get; set; } = [];

	/// <summary>
	/// The properties to return with their history of previous values, or null for none.
	/// </summary>
	public List<string>? PropertiesWithHistory { get; set; }
}
