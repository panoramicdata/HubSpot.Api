using System.Text.Json;

namespace HubSpot.Api.Models.Crm;

/// <summary>
/// The response of <see cref="Interfaces.Crm.IAssociationsV4.BatchReadAsync"/>.
/// </summary>
public class AssociationBatchReadResponse
{
	/// <summary>
	/// The batch status, for example <c>COMPLETE</c>.
	/// </summary>
	public string Status { get; set; } = string.Empty;

	/// <summary>
	/// One result per input that has associations.
	/// </summary>
	public List<AssociationBatchReadResult> Results { get; set; } = [];

	/// <summary>
	/// The number of inputs that returned an error, including inputs with no associations.
	/// </summary>
	public int? NumErrors { get; set; }

	/// <summary>
	/// The errors, as HubSpot returned them.
	/// </summary>
	public List<JsonElement> Errors { get; set; } = [];
}
