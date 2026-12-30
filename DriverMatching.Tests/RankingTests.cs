namespace DriverMatching.Tests;

public class RankingTests
{
    [Test]
    public void EqualDistancesAreOrderedByIdAcrossTheFifthPlaceCutoff()
    {
        var map = new DriverMap(10, 10);
        map.AddOrUpdateDriver(6, 6, 7);
        map.AddOrUpdateDriver(3, 4, 3);
        map.AddOrUpdateDriver(5, 7, 6);
        map.AddOrUpdateDriver(2, 3, 4);
        map.AddOrUpdateDriver(4, 4, 7);
        map.AddOrUpdateDriver(1, 7, 4);

        AssertRanking(map, 1, 2, 3, 4, 5);
    }

    [Test]
    public void MovingAnExistingDriverChangesTheRankingWithoutADuplicate()
    {
        var map = new DriverMap(10, 10);
        map.AddOrUpdateDriver(1, 0, 0);
        map.AddOrUpdateDriver(2, 4, 5);
        AssertRanking(map, 2, 1);

        map.AddOrUpdateDriver(1, 5, 5);
        AssertRanking(map, 1, 2);
    }

    private static void AssertRanking(DriverMap map, params int[] expected)
    {
        var results = new[]
        {
            DriverSearch.FindNearestBySorting(map, 5, 5),
            DriverSearch.FindNearestBySearch(map, 5, 5),
            DriverSearch.FindNearestByQueue(map, 5, 5)
        };

        foreach (var drivers in results)
        {
            Assert.That(drivers.Select(driver => driver.Id), Is.EqualTo(expected));
        }
    }
}
