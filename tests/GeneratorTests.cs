using QuestGen.Core.Data;
using QuestGen.Core.Runtime;
using Xunit;

public class GeneratorTests
{
    [Fact]
    public void Deterministic_WithSameSeed()
    {
        var theme = new ThemeProfile("t","Test",
            new(){ new("A") }, new(){ new("B") }, new(){ new("F") },
            new(){ {"default", new(){ new("Hi {npc}") } } },
            new(){ {"currency","G"} });

        var tpl = new QuestTemplate("id","{verb} {target} in {location}",
            new(){ new("recover") },
            new(){ new("fetch", new(){ new("item") }, new(){ new("place") }, 1, 1) },
            new(){ new("1 {currency}") }, "default", 1);

        var tpls = new[]{ tpl };

        var q1 = new QuestGenerator(new RandomSource(42), theme, tpls).Generate();
        var q2 = new QuestGenerator(new RandomSource(42), theme, tpls).Generate();
        Assert.Equal(q1.Title, q2.Title);
    }
}
