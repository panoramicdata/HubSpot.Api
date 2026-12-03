using System.Text.Json;

namespace HubSpot.Api.Models.Crm;

/// <summary>
/// The response of <see cref="Interfaces.Crm.IObjects.BatchReadAsync"/>.
/// </summary>
public class ObjectBatchReadResponse
{
	/// <summary>
	/// The batch status, for example <c>COMPLETE</c>.
	/// </summary>
	public string Status { get; set; } = string.Empty;

	/// <summary>
	/// The objects read.
	/// </summary>
	public List<HubSpotCrmObject> Results { get; set; } = [];

	/// <summary>
	/// The number of inputs that returned an error, for example an id that no longer exists.
	/// </summary>
	public int? NumErrors { get; set; }

	/// <summary>
	/// The errors, as HubSpot returned them.
	/// </summary>
	public List<JsonElement> Errors { get; set; } = [];
}
