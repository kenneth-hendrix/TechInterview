using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Data;
using StargateAPI.Business.Queries;
using Xunit;

namespace StargateAPI.StargateAPI.Tests;

public class AstronautDutyApiTests
{
    [Fact]
    public async Task GetAstronautDutiesByName_ReturnsOrderedDuties()
    {
        using var db = new TestDbFactory().Db;
        
        var person = new Person { Name = "person", NameNormalized = "PERSON" };
        db.People.Add(person);
        await db.SaveChangesAsync();

        db.AstronautDuties.AddRange(
            new AstronautDuty
            {
                PersonId      = person.Id,
                DutyTitle     = "Pilot",
                Rank          = "LT",
                DutyStartDate = new DateTime(2020, 1, 1),
                DutyEndDate   = new DateTime(2021, 1, 1)
            },
            new AstronautDuty
            {
                PersonId      = person.Id,
                DutyTitle     = "Commander",
                Rank          = "CDR",
                DutyStartDate = new DateTime(2022, 1, 1),
                DutyEndDate   = null
            },
            new AstronautDuty
            {
                PersonId      = person.Id,
                DutyTitle     = "Engineer",
                Rank          = "ENG",
                DutyStartDate = new DateTime(2021, 2, 1),
                DutyEndDate   = new DateTime(2021, 12, 31)
            }
        );
        await db.SaveChangesAsync();

        var handler = new GetAstronautDutiesByNameHandler(db);
        var result  = await handler.Handle(new GetAstronautDutiesByName { Name = "person" }, CancellationToken.None);

        Assert.Equal(3, result.AstronautDuties.Count);
        Assert.True(result.AstronautDuties[0].DutyStartDate >= result.AstronautDuties[1].DutyStartDate);
        Assert.True(result.AstronautDuties[1].DutyStartDate >= result.AstronautDuties[2].DutyStartDate);
    }
    
    [Fact]
    public async Task New_Duty_StartDate_Must_Be_After_Current_StartDate()
    {
        using var f = new TestDbFactory();

        var person = new Person { Name = "Jack", NameNormalized =  "JACK" };
        f.Db.People.Add(person);
        await f.Db.SaveChangesAsync();

        f.Db.AstronautDuties.Add(new AstronautDuty
        {
            PersonId = person.Id,
            Rank = "LT",
            DutyTitle = "PILOT",
            DutyStartDate = new DateTime(2020, 1, 10),
            DutyEndDate = null
        });
        await f.Db.SaveChangesAsync();

        var handler = new CreateAstronautDutyHandler(f.Db);

        var cmd = new CreateAstronautDuty
        {
            Name = "Jack",
            Rank = "LT",
            DutyTitle = "COMMANDER",
            DutyStartDate = new DateTime(2020, 1, 10)
        };

        await Assert.ThrowsAsync<InvalidStartDateException>(() =>
            handler.Handle(cmd, CancellationToken.None));
    }
    
    [Fact]
    public async Task New_Duty_Closes_Previous_Duty_To_Day_Before()
    {
        using var f = new TestDbFactory();

        var person = new Person { Name = "Jack", NameNormalized =  "JACK" };
        f.Db.People.Add(person);
        await f.Db.SaveChangesAsync();

        f.Db.AstronautDuties.Add(new AstronautDuty
        {
            PersonId = person.Id,
            Rank = "LT",
            DutyTitle = "PILOT",
            DutyStartDate = new DateTime(2020, 1, 1),
            DutyEndDate = null
        });
        await f.Db.SaveChangesAsync();

        var handler = new CreateAstronautDutyHandler(f.Db);

        var cmd = new CreateAstronautDuty
        {
            Name = "Jack",
            Rank = "LT",
            DutyTitle = "COMMANDER",
            DutyStartDate = new DateTime(2020, 2, 1)
        };

        await handler.Handle(cmd, CancellationToken.None);

        var prev = await f.Db.AstronautDuties
            .SingleAsync(d => d.DutyTitle == "PILOT");

        Assert.Equal(new DateTime(2020, 1, 31), prev.DutyEndDate);
    }
    
    [Fact]
    public async Task GetAstronautDutiesByName_ReturnsEmptyWhenNoDuties()
    {
        using var f = new TestDbFactory();
        var person = new Person { Name = "NoDuties", NameNormalized = "NODUTIES" };
        f.Db.People.Add(person);
        await f.Db.SaveChangesAsync();

        var handler = new GetAstronautDutiesByNameHandler(f.Db);
        var result  = await handler.Handle(new GetAstronautDutiesByName { Name = "NoDuties" }, CancellationToken.None);

        Assert.NotNull(result.Person);
        Assert.Empty(result.AstronautDuties);
    }
    
    [Fact]
    public async Task CreateAstronautDuty_SetsCareerEndDateOnRetirement()
    {
        using var db = new TestDbFactory().Db;
        var person = new Person { Name = "Retiree", NameNormalized = "RETIREE" };
        db.People.Add(person);
        await db.SaveChangesAsync();

        var handler = new CreateAstronautDutyHandler(db);
        var cmd     = new CreateAstronautDuty
        {
            Name         = "Retiree",
            Rank         = "CAPT",
            DutyTitle    = "RETIRED",
            DutyStartDate = new DateTime(2022, 1, 1)
        };

        var result = await handler.Handle(cmd, CancellationToken.None);

        var detail = await db.AstronautDetails.SingleAsync(d => d.PersonId == person.Id);
        var testDate = new DateTime(2021, 12, 31);
        Assert.Equal(testDate, detail.CareerEndDate);
    }

    [Fact]
    public async Task CreateAstronautDuty_ThrowsWhenPersonDoesNotExist()
    {
        using var f = new TestDbFactory();
        var handler = new CreateAstronautDutyHandler(f.Db);
        var cmd     = new CreateAstronautDuty
        {
            Name         = "Unknown",
            Rank         = "LT",
            DutyTitle    = "Pilot",
            DutyStartDate = new DateTime(2020, 1, 1)
        };

        await Assert.ThrowsAsync<PersonNotFoundException>(async () =>
            await handler.Handle(cmd, CancellationToken.None));
    }
}