using System;
using System.IO;
using System.Linq;

using BepInEx.Configuration;

using DvergrWorkers.Core;

using Newtonsoft.Json.Linq;

using Xunit;

namespace DvergrWorkers.Tests;

public class WorkerRoleTests
{
    [Fact]
    public void RolesAreInAlphabeticalOrderWithTheirOwnNames()
    {
        string[] names = [.. WorkerRoles.All.Select(role => role.Name)];

        Assert.Equal(names.Order(StringComparer.Ordinal), names);
        Assert.Equal(names.Distinct(), names);
        Assert.All(WorkerRoles.All, role => Assert.Same(role, WorkerRoles.Get(role.Name)));
        Assert.Null(WorkerRoles.Get("Jester"));
    }

    [Fact]
    public void EveryRoleHasABrainAndEnglishText()
    {
        using StreamReader reader = new(typeof(WorkerRole).Assembly.GetManifestResourceStream("DvergrWorkers.Translations.English.json"));
        JObject english = JObject.Parse(reader.ReadToEnd());

        Assert.All(WorkerRoles.All, role =>
        {
            Assert.True(role.BrainType.IsSubclassOf(typeof(WorkerBrain)));
            Assert.False(role.BrainType.IsAbstract);
            Assert.All([role.BedName, role.BedDescription, role.WorkerName], token => Assert.Contains(token.TrimStart('$'), english));
        });
    }

    [Fact]
    public void EveryRoleHasItsOwnConfigSection()
    {
        ConfigFile config = TestEnvironment.NewConfig();

        Assert.All(WorkerRoles.All, role =>
        {
            role.BindConfig(config);
            Assert.Equal(role.DefaultInterval, role.Interval.Value);
            Assert.Equal(role.DefaultReach, role.Reach.Value);
        });

        Assert.Equal(WorkerRoles.All.Select(role => role.Name), config.Keys.Select(key => key.Section).Distinct());
    }
}
