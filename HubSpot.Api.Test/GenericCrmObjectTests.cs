using HubSpot.Api.Interfaces.Crm;
using HubSpot.Api.Models.Crm;
using Refit;
using System.Net;

namespace HubSpot.Api.Test;

/// <summary>
/// Offline checks of the generic object and version 4 association reads: the request each sends,
/// and how a response of HubSpot's documented shape is read.
/// </summary>
public class GenericCrmObjectTests
{
	private static RefitSettings RefitSettings => new()
	{
		CollectionFormat = CollectionFormat.Multi,
		ContentSerializer = HubSpotClient.SystemTextJsonContentSerializer
	};

	private sealed class CapturingHandler(string responseJson, HttpStatusCode statusCode) : HttpMessageHandler
	{
		public HttpRequestMessage? Request { get; private set; }

		public string? Body { get; private set; }

		protected override async Task<HttpResponseMessage> SendAsync(
			HttpRequestMessage request,
			CancellationToken cancellationToken)
		{
			Request = request;
			Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
			return new HttpResponseMessage(statusCode)
			{
				Content = new StringContent(responseJson, System.Text.Encoding.UTF8, "application/json")
			};
		}
	}

	private static (T Api, CapturingHandler Handler) Build<T>(string responseJson, HttpStatusCode statusCode = HttpStatusCode.OK)
	{
		var handler = new CapturingHandler(responseJson, statusCode);
		var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.hubapi.com") };
		return (RestService.For<T>(httpClient, RefitSettings), handler);
	}

	private const string OneNotePage = """
		{"results":[{"id":"501","createdAt":"2026-01-02T03:04:05Z","updatedAt":"2026-01-02T03:04:05Z","archived":false,
		"properties":{"hs_note_body":"Called back","hs_timestamp":null}}],
		"paging":{"next":{"after":"502","link":"https://api.hubapi.com/crm/v3/objects/notes?after=502"}}}
		""";

	[Fact]
	public async Task GetPageAsync_UsesTheObjectTypeInThePathAndReadsTheCursor()
	{
		var (objects, handler) = Build<IObjects>(OneNotePage);

		var page = await objects.GetPageAsync(
			objectType: "notes",
			pageRequest: new CrmPageRequest { Limit = 100, After = "500", Properties = ["hs_note_body"] },
			cancellationToken: TestContext.Current.CancellationToken);

		handler.Request!.Method.Should().Be(HttpMethod.Get);
		handler.Request.RequestUri!.AbsolutePath.Should().Be("/crm/v3/objects/notes");
		handler.Request.RequestUri.Query.Should().Contain("limit=100").And.Contain("after=500").And.Contain("properties=hs_note_body");
		page.Results.Should().ContainSingle();
		page.Results.Single().Id.Should().Be("501");
		page.Results.Single().Properties["hs_note_body"].Should().Be("Called back");
		page.Paging!.Next.After.Should().Be("502");
	}

	[Fact]
	public async Task SearchAsync_PostsToTheTypesSearchPathAndReadsTheTotal()
	{
		var (objects, handler) = Build<IObjects>("""{"total":1234,"results":[]}""");

		var page = await objects.SearchAsync(
			objectType: "contacts",
			searchRequest: new SearchRequest { Limit = 1, After = "0", Properties = [], Sorts = [], FilterGroups = [] },
			cancellationToken: TestContext.Current.CancellationToken);

		handler.Request!.Method.Should().Be(HttpMethod.Post);
		handler.Request.RequestUri!.AbsolutePath.Should().Be("/crm/v3/objects/contacts/search");
		page.Total.Should().Be(1234);
	}

	[Fact]
	public async Task BatchReadAsync_SendsIdsAndPropertiesInTheBody()
	{
		var (objects, handler) = Build<IObjects>("""
			{"status":"COMPLETE","results":[{"id":"7","createdAt":"2026-01-02T03:04:05Z","updatedAt":"2026-01-02T03:04:05Z","archived":false,
			"properties":{"email":"a@example.com","firstname":null}}]}
			""");

		var response = await objects.BatchReadAsync(
			objectType: "contacts",
			request: new ObjectBatchReadRequest { Inputs = [new ObjectId { Id = "7" }], Properties = ["email", "firstname"] },
			cancellationToken: TestContext.Current.CancellationToken);

		handler.Request!.Method.Should().Be(HttpMethod.Post);
		handler.Request.RequestUri!.AbsolutePath.Should().Be("/crm/v3/objects/contacts/batch/read");
		handler.Body.Should().Be("""{"inputs":[{"id":"7"}],"properties":["email","firstname"]}""");
		var contact = response.Results.Should().ContainSingle().Subject;
		contact.Properties["email"].Should().Be("a@example.com");
		contact.Properties.Should().ContainKey("firstname");
	}

	[Fact]
	public async Task GetPropertyDefinitionsAsync_UsesThePropertiesApi()
	{
		var (objects, handler) = Build<IObjects>("""
			{"results":[{"name":"email","label":"Email","type":"string","fieldType":"text","calculated":false,"archived":false}]}
			""");

		var definitions = await objects.GetPropertyDefinitionsAsync(
			objectType: "contacts",
			cancellationToken: TestContext.Current.CancellationToken);

		handler.Request!.RequestUri!.AbsolutePath.Should().Be("/crm/v3/properties/contacts");
		definitions.Results.Should().ContainSingle().Which.Name.Should().Be("email");
	}

	[Fact]
	public async Task BatchReadAsync_SendsTheInputsAndReadsResultsPagingAndErrors()
	{
		// HubSpot answers 207 when some inputs have no associations, listing those in errors.
		var (associations, handler) = Build<IAssociationsV4>("""
			{"status":"COMPLETE",
			"results":[{"from":{"id":"11"},
				"to":[{"toObjectId":22,"associationTypes":[
					{"category":"HUBSPOT_DEFINED","typeId":1,"label":null},
					{"category":"USER_DEFINED","typeId":7,"label":"Billing contact"}]}],
				"paging":{"next":{"after":"abc"}}}],
			"numErrors":1,
			"errors":[{"status":"error","category":"OBJECT_NOT_FOUND","message":"No company is associated with contact 12."}]}
			""", HttpStatusCode.MultiStatus);

		var response = await associations.BatchReadAsync(
			fromObjectType: "contacts",
			toObjectType: "companies",
			request: new AssociationBatchReadRequest
			{
				Inputs = [new AssociationBatchReadInput { Id = "11" }, new AssociationBatchReadInput { Id = "12", After = "xyz" }]
			},
			cancellationToken: TestContext.Current.CancellationToken);

		handler.Request!.Method.Should().Be(HttpMethod.Post);
		handler.Request.RequestUri!.AbsolutePath.Should().Be("/crm/v4/associations/contacts/companies/batch/read");
		handler.Body.Should().Be("""{"inputs":[{"id":"11"},{"id":"12","after":"xyz"}]}""");

		response.Status.Should().Be("COMPLETE");
		var result = response.Results.Should().ContainSingle().Subject;
		result.From.Id.Should().Be("11");
		result.Paging!.Next.After.Should().Be("abc");
		var to = result.To.Should().ContainSingle().Subject;
		to.ToObjectId.Should().Be(22);
		to.AssociationTypes.Should().HaveCount(2);
		to.AssociationTypes[0].Category.Should().Be("HUBSPOT_DEFINED");
		to.AssociationTypes[1].Label.Should().Be("Billing contact");
		response.NumErrors.Should().Be(1);
		response.Errors.Should().ContainSingle();
	}
}
