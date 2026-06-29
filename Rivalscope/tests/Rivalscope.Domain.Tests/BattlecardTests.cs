using Rivalscope.Domain.Entities;

namespace Rivalscope.Domain.Tests;

public class BattlecardTests
{
    [Fact]
    public void Constructor_SetsVersionOne()
    {
        var b = new Battlecard(Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(1, b.Version);
    }

    [Fact]
    public void Update_IncrementsVersionAndSetsPrevious()
    {
        var b = new Battlecard(Guid.NewGuid(), Guid.NewGuid());
        var prevId = b.Id;

        b.Update("{\"pricing\": {\"plan\": \"Enterprise\", \"price\": 149}}");

        Assert.Equal(2, b.Version);
        Assert.Equal(prevId, b.PreviousVersionId);
    }

    [Fact]
    public void RevertTo_SetsPreviousVersion()
    {
        var b = new Battlecard(Guid.NewGuid(), Guid.NewGuid());
        b.Update("{\"pricing\": {}}");
        var v1Id = b.Id;

        b.RevertTo(v1Id);

        Assert.Equal(v1Id, b.PreviousVersionId);
    }
}
