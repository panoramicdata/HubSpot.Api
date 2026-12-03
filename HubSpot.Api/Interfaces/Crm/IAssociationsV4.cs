using HubSpot.Api.Models.Crm;
using Refit;

namespace HubSpot.Api.Interfaces.Crm;

/// <summary>
/// The version 4 associations API, which reads associations between any two object types.
/// </summary>
public interface IAssociationsV4
{
	/// <summary>
	/// Reads the associations of up to 1,000 objects of one type to objects of another type.
	/// </summary>
	/// <remarks>
	/// An input with no associations comes back in <see cref="AssociationBatchReadResponse.Errors"/>
	/// rather than <see cref="AssociationBatchReadResponse.Results"/>, with HTTP 207.
	/// A result with more associations than one page holds carries <see cref="AssociationBatchReadResult.Paging"/>:
	/// read the rest by sending its <c>after</c> on that input.
	/// </remarks>
	/// <param name="fromObjectType">The object type to read from, for example <c>contacts</c>.</param>
	/// <param name="toObjectType">The associated object type, for example <c>companies</c>.</param>
	/// <param name="request">The ids to read.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	[Post("/crm/v4/associations/{fromObjectType}/{toObjectType}/batch/read")]
	Task<AssociationBatchReadResponse> BatchReadAsync(
		string fromObjectType,
		string toObjectType,
		[Body] AssociationBatchReadRequest request,
		CancellationToken cancellationToken);
}
