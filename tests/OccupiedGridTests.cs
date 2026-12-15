using System;

using DvergrWorkers.Roles.Farmer;

using UnityEngine;

using Xunit;

namespace DvergrWorkers.Tests;

public class OccupiedGridTests
{
    [Fact]
    public void APlantCrowdsWhateverIsWithinTheLargerOfTheTwoRooms()
    {
        OccupiedGrid grid = new();
        grid.Add(new Occupied { Position = new Vector3(0f, 30f, 0f), Radius = 1f });

        Assert.True(grid.Crowds(new Vector3(0.9f, 0f, 0f), room: 0.5f, margin: 0f));
        Assert.False(grid.Crowds(new Vector3(1.1f, 0f, 0f), room: 0.5f, margin: 0f));
        Assert.True(grid.Crowds(new Vector3(1.1f, 0f, 0f), room: 0.5f, margin: 0.2f));
        Assert.True(grid.Crowds(new Vector3(2.9f, 0f, 0f), room: 3f, margin: 0f));

        grid.Clear();
        Assert.False(grid.Crowds(Vector3.zero, room: 3f, margin: 0f));
    }

    [Fact]
    public void TheGridAgreesWithCheckingEveryPlant()
    {
        System.Random random = new(1);
        OccupiedGrid grid = new();
        Occupied[] plants = new Occupied[200];
        for (int i = 0; i < plants.Length; i++)
        {
            plants[i] = new Occupied { Position = Point(random), Radius = (float)random.NextDouble() * 6f };
            grid.Add(plants[i]);
        }

        for (int i = 0; i < 2000; i++)
        {
            Vector3 spot = Point(random);
            float room = (float)random.NextDouble() * 5f;
            bool crowded = Array.Exists(plants, plant => Utils.DistanceXZ(plant.Position, spot) < Mathf.Max(room, plant.Radius) + 0.25f);

            Assert.Equal(crowded, grid.Crowds(spot, room, 0.25f));
        }
    }

    /// <summary>Somewhere in a 200 m square around the middle of the world, so both sides of zero are covered.</summary>
    private static Vector3 Point(System.Random random)
    {
        return new Vector3(((float)random.NextDouble() * 200f) - 100f, 0f, ((float)random.NextDouble() * 200f) - 100f);
    }
}
