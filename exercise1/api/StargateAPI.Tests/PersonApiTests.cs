using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Data;
using StargateAPI.Business.Queries;
using Xunit;

namespace StargateAPI.StargateAPI.Tests;

public class PersonApiTests
{
    [Fact]
    public async Task GetPerson_ReturnsAllPeopleWithDetails()
    {
        var db = new TestDbFactory().Db;
        var p1 = new Person { Name = "Jack", NameNormalized = "JACK"};
        var p2 = new Person { Name = "Sam", NameNormalized = "SAM" };
        db.People.AddRange(p1, p2);
        await db.SaveChangesAsync();
        db.AstronautDetails.Add(new AstronautDetail
        {
            PersonId       = p1.Id,
            CurrentRank    = "Commander",
            CurrentDutyTitle = "LT1",
            CareerStartDate  = new DateTime(2020,1,1)
        });
        await db.SaveChangesAsync();

        var handler = new GetPeopleHandler(db);
        var result  = await handler.Handle(new GetPeople(), CancellationToken.None);

        Assert.Equal(2, result.People.Count);
        var jack = result.People.Single(x => x.Name == "Jack");
        Assert.Equal(p1.Id, jack.PersonId);
        Assert.Equal("Commander", jack.CurrentRank);
        Assert.Equal("LT1", jack.CurrentDutyTitle);

        var sam = result.People.Single(x => x.Name == "Sam");
        Assert.Equal(string.Empty, sam.CurrentRank);
        Assert.Equal(string.Empty, sam.CurrentDutyTitle);
    }
    
    [Fact]
    public async Task GetPersonByName_ReturnsNullForUnknownPerson()
    {
        var db = new TestDbFactory().Db;
        var handler = new GetPersonByNameHandler(db);
        var result  = await handler.Handle(new GetPersonByName { Name = "NonExistent" }, CancellationToken.None);

        Assert.Null(result.Person);
    }

    [Fact]
    public async Task CreatePerson_CreatesPersonAndReturnsId()
    {
        var db = new TestDbFactory().Db;
        var handler = new CreatePersonHandler(db);
        var cmd = new CreatePerson { Name = "NewPerson" };

        var result = await handler.Handle(cmd, CancellationToken.None);

        Assert.True(result.Id > 0);
        var stored = await db.People.SingleOrDefaultAsync(p => p.Name == "NewPerson");
        Assert.NotNull(stored);
        Assert.Equal(result.Id, stored!.Id);
    }
    
    [Fact]
    public async Task Person_Name_Must_Be_Unique()
    {
        using var f = new TestDbFactory();

        f.Db.People.Add(new Person { Name = "Jack" });
        await f.Db.SaveChangesAsync();

        f.Db.People.Add(new Person { Name = "Jack" });

        await Assert.ThrowsAsync<DbUpdateException>(() => f.Db.SaveChangesAsync());
    }
    
    [Fact]
    public async Task GetPersonByName_ReturnsPersonWithNormalizedCase()
    {
        using var f = new TestDbFactory();
        var person = new Person { Name = "CaseTest", NameNormalized = "CASETEST" };
        f.Db.People.Add(person);
        await f.Db.SaveChangesAsync();

        var handler = new GetPersonByNameHandler(f.Db);
        var result  = await handler.Handle(new GetPersonByName { Name = "casetest" }, CancellationToken.None);

        Assert.NotNull(result.Person);
        Assert.Equal(person.Id, result.Person!.PersonId);
    }
}