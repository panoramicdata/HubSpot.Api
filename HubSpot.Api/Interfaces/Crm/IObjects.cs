using HubSpot.Api.Models.Crm;
using Refit;

namespace HubSpot.Api.Interfaces.Crm;

/// <summary>
/// Reads any CRM object type by its name, including types with no typed interface of their own,
/// such as <c>notes</c>, <c>emails</c>, <c>calls</c>, <c>meetings</c>, <c>tasks</c> and custom objects.
/// </summary>
public interface IObjects
{
	/// <summary>
	/// Gets one page of objects of the given type.
	/// </summary>
	/// <param name="objectType">The object type name or id, for example <c>notes</c> or <c>2-12345</c>.</param>
	/// <param name="pageRequest">The page size, cursor and properties to return.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	[Get("/crm/v3/objects/{objectType}")]
	Task<CrmPage<HubSpotCrmObject>> GetPageAsync(
		string objectType,
		CrmPageRequest pageRequest,
		CancellationToken cancellationToken);

	/// <summary>
	/// Searches objects of the given type. Unlike <see cref="GetPageAsync"/>, the result carries
	/// <see cref="CrmPage{TObject}.Total"/>.
	/// </summary>
	/// <param name="objectType">The object type name or id.</param>
	/// <param name="searchRequest">The search.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	[Post("/crm/v3/objects/{objectType}/search")]
	Task<CrmPage<HubSpotCrmObject>> SearchAsync(
		string objectType,
		[Body] SearchRequest searchRequest,
		CancellationToken cancellationToken);

	/// <summary>
	/// Reads up to 100 objects of the given type by id, with the properties named in the body.
	/// </summary>
	/// <remarks>
	/// Use this to read every property of an object: naming hundreds of properties on the query
	/// string of <see cref="GetPageAsync"/> exceeds URL length limits, and search stops at 10,000 results.
	/// </remarks>
	/// <param name="objectType">The object type name or id.</param>
	/// <param name="request">The ids and the properties to return.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	[Post("/crm/v3/objects/{objectType}/batch/read")]
	Task<ObjectBatchReadResponse> BatchReadAsync(
		string objectType,
		[Body] ObjectBatchReadRequest request,
		CancellationToken cancellationToken);

	/// <summary>
	/// Gets the definitions of every property of the given object type.
	/// </summary>
	/// <param name="objectType">The object type name or id.</param>
	/// <param name="cancellationToken">The cancellation token.</param>
	[Get("/crm/v3/properties/{objectType}")]
	Task<PropertyDefinitionPage> GetPropertyDefinitionsAsync(
		string objectType,
		CancellationToken cancellationToken);
}
