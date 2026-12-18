using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Xunit;

public class CrudTests
{
    public static IEnumerable<object[]> Resources()
    {
        yield return new object[] { "amenities", """{"ownerId":1,"userId":1,"name":"Test","status":true,"type":1,"level":1,"agroup":"Test","sortOrder":1,"icon":"Test","frName":"Test","website":false,"sellSheet":false,"email":false,"filterable":false,"editOrder":1,"deprecated":false,"options":"Test"}""" };
        yield return new object[] { "inventory", """{"ownerId":1,"userId":1,"name":"Test","status":true,"basePrice":1,"qboItemId":1,"productType":1,"regionId":1,"propertyId":1,"suiteId":1,"startDate":"2026-12-17T12:00:00","endDate":"2026-12-18T12:00:00","taxable":false,"description":"Test","cityId":1}""" };
        yield return new object[] { "suites", """{"ownerId":1,"userId":1,"name":"Test","bedrooms":1,"bathrooms":1,"sqft":1,"superintendentId":1,"phone":"Test","wifi":"Test","accessCode":"Test","mailbox":"Test","parkingNotes":"Test","storageNotes":"Test","guestRegistration":false,"guestLink":"Test","code":"TEST","status":true,"statusId":1,"accountingNotes":"Test","alliance":false}""" };
        yield return new object[] { "assignments", """{"ownerId":1,"userId":1,"status":true,"name":"Test","activityStatus":"Pending","dueDate":"2026-12-17T12:00:00","comments":"Test","housekeepingType":1,"suiteId":1,"reservationId":null,"housekeeperId":null}""" };
        yield return new object[] { "properties", """{"ownerId":1,"userId":1,"name":"Test","status":true,"regionId":1,"cityId":1,"street":"Test","postalCode":"K1A 0B1","latitude":1,"longitude":1,"propertyCode":"TEST","webpublished":false,"webindexed":false,"weburl":"Test","assignedGsm":1,"assignedHousekeeper":1,"propertyManager":1,"assignedGem":1,"has0bed":false,"has1bed":false,"has2bed":false,"has3bed":false,"has4bed":false,"has5bed":false,"has6bed":false,"rate0bed":1,"rate1bed":1,"rate2bed":1,"rate3bed":1,"rate4bed":1,"rate5bed":1,"rate6bed":1,"bathcount":1,"minStayLength":1,"alliance":false,"contractrateexclude":false}""" };
        yield return new object[] { "cases", """{"ownerId":1,"userId":1,"name":"Test","status":true,"regionId":1,"verifier":1,"caseStatusId":1,"casePriorityId":1,"subjectId":1,"caseDescription":"Test","blocking":false,"startBlock":"2026-12-17T12:00:00","endBlock":"2026-12-18T12:00:00","propertyId":1,"suiteId":1,"caseSourceId":1}""" };
        yield return new object[] { "lookups", """{"type":"Test","name":"Test","sortOrder":1,"active":"true"}""" };
    }

    [Theory]
    [MemberData(nameof(Resources))]
    public async Task CrudLifecycle(string resource, string json)
    {
        Assert.True(Environment.GetEnvironmentVariable("CRUD_TEST_DEV") == "1",
            "Set CRUD_TEST_DEV=1 only when targeting a disposable development database.");
        using var client = new HttpClient
        {
            BaseAddress = new Uri((Environment.GetEnvironmentVariable("BASE")
                ?? "http://localhost:5209/api").TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(30)
        };
        var name = $"CRUD-{Guid.NewGuid():N}";
        var updated = name + "-updated";
        var payload = JsonNode.Parse(json)!.AsObject();
        payload["name"] = name;
        int? id = null;
        bool deleted = false;
        try
        {
            using var list = await client.GetAsync(resource);
            await Expect(list, HttpStatusCode.OK);
            using var create = await client.PostAsJsonAsync(resource, payload);
            await Expect(create, HttpStatusCode.Created);
            var created = JsonNode.Parse(await create.Content.ReadAsStringAsync());
            id = created?["id"]?.GetValue<int>();
            Assert.True(id is > 0, $"Missing generated ID for {resource}: {name}");
            var path = $"{resource}/{id}";
            using var read = await client.GetAsync(path);
            await Expect(read, HttpStatusCode.OK);
            AssertIdentity(JsonNode.Parse(await read.Content.ReadAsStringAsync()), id.Value, name);
            payload["name"] = updated;
            using var update = await client.PutAsJsonAsync(path, payload);
            await Expect(update, HttpStatusCode.NoContent);
            using var reread = await client.GetAsync(path);
            await Expect(reread, HttpStatusCode.OK);
            AssertIdentity(JsonNode.Parse(await reread.Content.ReadAsStringAsync()), id.Value, updated);
            using var delete = await client.DeleteAsync(path);
            await Expect(delete, HttpStatusCode.NoContent);
            deleted = true;
            using var missing = await client.GetAsync(path);
            await Expect(missing, HttpStatusCode.NotFound);
        }
        finally
        {
            // Best-effort cleanup, only if the record belongs to this test.
            if (id is > 0 && !deleted)
            {
                try
                {
                    var path = $"{resource}/{id}";
                    using var response = await client.GetAsync(path);
                    if (response.IsSuccessStatusCode)
                    {
                        var record = JsonNode.Parse(await response.Content.ReadAsStringAsync());
                        var actualName = record?["name"]?.GetValue<string>();
                        if (record?["id"]?.GetValue<int>() == id &&
                            (actualName == name || actualName == updated))
                        {
                            using var cleanup = await client.DeleteAsync(path);
                        }
                    }
                }
                catch (Exception) { /* Preserve the original test failure. */ }
            }
        }
    }

    private static async Task Expect(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.True(response.StatusCode == expected,
            $"Expected {(int)expected}, got {(int)response.StatusCode}: " +
            await response.Content.ReadAsStringAsync());
    }

    private static void AssertIdentity(JsonNode? record, int id, string name)
    {
        Assert.Equal(id, record?["id"]?.GetValue<int>() ?? -1);
        Assert.Equal(name, record?["name"]?.GetValue<string>());
    }
}
