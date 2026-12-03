namespace HubSpot.Api.Models.Crm;

/// <summary>
/// The request body of <see cref="Interfaces.Crm.IAssociationsV4.BatchReadAsync"/>.
/// </summary>
public class AssociationBatchReadRequest
{
	/// <summary>
	/// The objects to read associations for, at most 1,000.
	/// </summary>
	public required List<AssociationBatchReadInput> Inputs { get; set; }
}
