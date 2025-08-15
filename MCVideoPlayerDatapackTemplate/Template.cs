using MCVideoPlayerDatapackTemplate.Json;
using System.Text;
using System.Text.Json;

namespace MCVideoPlayerDatapackTemplate;

public delegate Stream OutputProvider(string path);
public delegate void InitializationProvider(string name, Facing facing, StreamWriter sw);
public delegate void RemoveProvider(StreamWriter sw);
public static class Template
{
    public static readonly UTF8Encoding UTF8NoBOM = new(false, false);

    public static IEnumerable<(string, Either<Stream, StreamWriter>)> Generate(
        string @namespace,
        string id,
        int frameCount,
        OutputProvider outputProvider,
        InitializationProvider initializationProvider,
        RemoveProvider removeProvider,
        string? displayName = null,
        string? description = null,
        Stream? packImage = null)
    {
        string fullIDc = $"{@namespace}:{id}";
        string fullIDd = $"{@namespace}.{id}";
        displayName ??= fullIDc;
        string displayNameJSON = JsonSerializer.Serialize(displayName, AppJsonSerializerContext.Default.String);

        // Basic info
        using (Stream stream = outputProvider("pack.mcmeta"))
        {
            PackMCMeta metadata = new(description ?? displayName, 83, 83);
            JsonSerializer.Serialize(stream, metadata, AppJsonSerializerContext.Default.PackMCMeta);
            yield return ("pack.mcmeta", new(stream));
        }
        if (packImage is not null)
        {
            using Stream stream = outputProvider("pack.png");
            packImage.CopyTo(stream);
            yield return ("pack.png", new(stream));
            packImage.Dispose();
        }
        using (Stream stream = outputProvider("data/minecraft/tags/function/load.json"))
        {
            TagFile tagLoad = new($"{fullIDc}/load");
            JsonSerializer.Serialize(stream, tagLoad, AppJsonSerializerContext.Default.TagFile);
            yield return ("data/minecraft/tags/function/load.json", new(stream));
        }
        using (Stream stream = outputProvider("data/minecraft/tags/function/tick.json"))
        {
            TagFile tagTick = new($"{fullIDc}/tick");
            JsonSerializer.Serialize(stream, tagTick, AppJsonSerializerContext.Default.TagFile);
            yield return ("data/minecraft/tags/function/tick.json", new(stream));
        }

        // Main functions
        string functionsRoot = $"data/{@namespace}/function/{id}";
        string path;
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/dispose.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard objectives remove {fullIDd}.main
                scoreboard objectives remove {fullIDd}.prev
                scoreboard objectives remove {fullIDd}.abs
                scoreboard objectives remove {fullIDd}.tmp
                data remove storage {@namespace}:temp "{id}"
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/init.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                execute store result score @s {fullIDd}.tmp run data get entity @s Rotation[0]
                scoreboard players add @s {fullIDd}.tmp 45
                scoreboard players operation @s {fullIDd}.tmp /= 90 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp %= 4 {@namespace}.const
                execute if score @s {fullIDd}.tmp matches 0 at @s align xyz positioned ~.5 ~ ~.5 run function {fullIDc}/init/s
                execute if score @s {fullIDd}.tmp matches 1 at @s align xyz positioned ~.5 ~ ~.5 run function {fullIDc}/init/w
                execute if score @s {fullIDd}.tmp matches 2 at @s align xyz positioned ~.5 ~ ~.5 run function {fullIDc}/init/n
                execute if score @s {fullIDd}.tmp matches 3 at @s align xyz positioned ~.5 ~ ~.5 run function {fullIDc}/init/e
                scoreboard players reset @s {fullIDd}.tmp
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/jump.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $$"""
                $execute as @e[type=minecraft:marker,name="{{fullIDc}}",distance=..1] run function {{fullIDc}}/internal/jump {id:$(id)}
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/load.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard objectives add {fullIDd}.main dummy {displayNameJSON}
                scoreboard objectives add {fullIDd}.prev dummy [{displayNameJSON}," [PREV]"]
                scoreboard objectives add {fullIDd}.abs dummy [{displayNameJSON}," [ABS]"]
                scoreboard objectives add {fullIDd}.tmp dummy [{displayNameJSON}," [TMP]"]
                scoreboard objectives add {@namespace}.const dummy
                scoreboard players set 90 {@namespace}.const 90
                scoreboard players set 4 {@namespace}.const 4
                scoreboard players set -1 {@namespace}.const -1
                scoreboard players set 10^1 {@namespace}.const 10
                scoreboard players set 10^2 {@namespace}.const 100
                scoreboard players set 10^3 {@namespace}.const 1000
                scoreboard players set 10^4 {@namespace}.const 10000
                scoreboard players set 10^5 {@namespace}.const 100000
                scoreboard players set 10^6 {@namespace}.const 1000000
                scoreboard players set 10^7 {@namespace}.const 10000000
                scoreboard players set 10^8 {@namespace}.const 100000000
                scoreboard players set 10^9 {@namespace}.const 1000000000
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/next_frame.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard players set @s {fullIDd}.next_frame 0
                execute as @e[type=minecraft:marker,name="{fullIDc}",distance=..1] run function {fullIDc}/internal/next_frame
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/pause.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard players set @s {fullIDd}.pause 0
                execute as @e[type=minecraft:marker,name="{fullIDc}",distance=..1] if score @s {fullIDd}.main matches 1.. run function {fullIDc}/internal/pause
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/play.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard players set @s {fullIDd}.play 0
                execute as @e[type=minecraft:marker,name="{fullIDc}",distance=..1] if score @s {fullIDd}.main matches ..-1 run function {fullIDc}/internal/play
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/prev_frame.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard players set @s {fullIDd}.prev_frame 0
                execute as @e[type=minecraft:marker,name="{fullIDc}",distance=..1] run function {fullIDc}/internal/prev_frame
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/remove.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard players set @s {fullIDd}.remove 0
                execute as @e[type=minecraft:marker,name="{fullIDc}",distance=..1] run function {fullIDc}/internal/remove
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/reset.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard players set @s {fullIDd}.reset 0
                execute as @e[type=minecraft:marker,name="{fullIDc}",distance=..1] run function {fullIDc}/internal/reset
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/tick.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                execute as @e[type=minecraft:marker,name="{fullIDc}"] run function {fullIDc}/internal/tick
                """);
            yield return (path, new(sw));
        }

        // Internal functions
        int secondLastFrame = frameCount - 1;
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/accessor.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                $execute at @s run function {fullIDc}/frames/$(9)$(8)$(7)$(6)$(5)$(4)$(3)$(2)$(1)$(0)
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/jump.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                $tellraw @a[distance=..3] ["[",{displayNameJSON},"]: Jumping to frame #$(id)..."]
                scoreboard players set @s {fullIDd}.prev 0
                """);
            if (frameCount > 1)
            {
                TextWriterExtension.Write(sw, $"""

                    $execute if score @s {fullIDd}.main matches 1..{secondLastFrame} run scoreboard players set @s {fullIDd}.main $(id)
                    $execute if score @s {fullIDd}.main matches -{secondLastFrame}..-1 run scoreboard players set @s {fullIDd}.main -$(id)
                    """);
            }
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/lookup.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                scoreboard players operation @s {fullIDd}.abs = @s {fullIDd}.main
                execute if score @s {fullIDd}.abs matches ..-1 run scoreboard players operation @s {fullIDd}.abs *= -1 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".9 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^9 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                scoreboard players operation @s {fullIDd}.tmp %= 10^9 {@namespace}.const
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".8 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^8 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                scoreboard players operation @s {fullIDd}.tmp %= 10^8 {@namespace}.const
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".7 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^7 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                scoreboard players operation @s {fullIDd}.tmp %= 10^7 {@namespace}.const
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".6 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^6 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                scoreboard players operation @s {fullIDd}.tmp %= 10^6 {@namespace}.const
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".5 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^5 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                scoreboard players operation @s {fullIDd}.tmp %= 10^5 {@namespace}.const
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".4 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^4 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                scoreboard players operation @s {fullIDd}.tmp %= 10^4 {@namespace}.const
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".3 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^3 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                scoreboard players operation @s {fullIDd}.tmp %= 10^3 {@namespace}.const
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".2 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^2 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                scoreboard players operation @s {fullIDd}.tmp %= 10^2 {@namespace}.const
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".1 int 1 run scoreboard players operation @s {fullIDd}.tmp /= 10^1 {@namespace}.const
                scoreboard players operation @s {fullIDd}.tmp = @s {fullIDd}.abs
                $execute store result storage {@namespace}:temp "{id}"."$(UUID)".0 int 1 run scoreboard players operation @s {fullIDd}.tmp %= 10^1 {@namespace}.const
                $function {fullIDc}/internal/accessor with storage {@namespace}:temp "{id}"."$(UUID)"
                $data remove storage {@namespace}:temp "{id}"."$(UUID)"
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/next_frame.mcfunction"), UTF8NoBOM))
        {
            if (frameCount > 1)
            {
                TextWriterExtension.Write(sw, $"""
                    execute if score @s {fullIDd}.main matches 1..{secondLastFrame} run scoreboard players add @s {fullIDd}.main 1
                    execute if score @s {fullIDd}.main matches -{secondLastFrame}..-1 run scoreboard players remove @s {fullIDd}.main 1
                    """);
            }
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/pause.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                tellraw @a[distance=..3] ["[",{displayNameJSON},"]: Pause!"]
                scoreboard players operation @s {fullIDd}.main *= -1 {@namespace}.const
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/play.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                tellraw @a[distance=..3] ["[",{displayNameJSON},"]: Play!"]
                scoreboard players operation @s {fullIDd}.main *= -1 {@namespace}.const
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/prev_frame.mcfunction"), UTF8NoBOM))
        {
            if (frameCount > 1)
            {
                TextWriterExtension.Write(sw, $"""
                    execute if score @s {fullIDd}.main matches 2..{frameCount} run scoreboard players remove @s {fullIDd}.main 1
                    execute if score @s {fullIDd}.main matches -{frameCount}..-2 run scoreboard players add @s {fullIDd}.main 1
                    """);
            }
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/remove.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                tellraw @a[distance=..3] ["[",{displayNameJSON},"]: Removing..."]
                kill @s
                """);
            removeProvider(sw);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/reset.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $"""
                tellraw @a[distance=..3] ["[",{displayNameJSON},"]: Reset!"]
                scoreboard players set @s {fullIDd}.main -1
                """);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/internal/tick.mcfunction"), UTF8NoBOM))
        {
            int invalidFrame = frameCount + 1;
            TextWriterExtension.Write(sw, $"""
                execute if score @s {fullIDd}.main matches 0 run scoreboard players set @s {fullIDd}.main -1
                execute if score @s {fullIDd}.main matches {invalidFrame}.. run scoreboard players set @s {fullIDd}.main {frameCount}
                execute if score @s {fullIDd}.main matches ..-{invalidFrame} run scoreboard players set @s {fullIDd}.main -{frameCount}
                execute unless score @s {fullIDd}.main = @s {fullIDd}.prev run function {fullIDc}/internal/lookup with entity @s
                execute unless score @s {fullIDd}.main = @s {fullIDd}.prev run scoreboard players operation @s {fullIDd}.prev = @s {fullIDd}.main
                """);
            if (frameCount > 1)
            {
                TextWriterExtension.Write(sw, $"""

                    execute if score @s {fullIDd}.main matches 1..{secondLastFrame} run scoreboard players add @s {fullIDd}.main 1
                    """);
            }
            yield return (path, new(sw));
        }

        // Detailed initialization functions
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/init/s.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $$"""
                summon minecraft:marker ~ ~ ~ {CustomName:"{{fullIDc}}",NoGravity:true,Invulnerable:true,Rotation:[180,0]}
                """);
            initializationProvider(fullIDc, Facing.North, sw);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/init/w.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $$"""
                summon minecraft:marker ~ ~ ~ {CustomName:"{{fullIDc}}",NoGravity:true,Invulnerable:true,Rotation:[-90,0]}
                """);
            initializationProvider(fullIDc, Facing.East, sw);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/init/n.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $$"""
                summon minecraft:marker ~ ~ ~ {CustomName:"{{fullIDc}}",NoGravity:true,Invulnerable:true,Rotation:[0,0]}
                """);
            initializationProvider(fullIDc, Facing.South, sw);
            yield return (path, new(sw));
        }
        using (StreamWriter sw = new(outputProvider(path = $"{functionsRoot}/init/e.mcfunction"), UTF8NoBOM))
        {
            TextWriterExtension.Write(sw, $$"""
                summon minecraft:marker ~ ~ ~ {CustomName:"{{fullIDc}}",NoGravity:true,Invulnerable:true,Rotation:[90,0]}
                """);
            initializationProvider(fullIDc, Facing.West, sw);
            yield return (path, new(sw));
        }
    }
}

public readonly struct Either<TA, TB> where TA : class where TB : class
{
    public TA? A { get; }
    public TB? B { get; }

    public bool HasA => A is not null;
    public bool HasB => B is not null;

    public Either(TA a)
    {
        ArgumentNullException.ThrowIfNull(a);
        A = a;
        B = null;
    }
    public Either(TB b)
    {
        ArgumentNullException.ThrowIfNull(b);
        A = null;
        B = b;
    }
    public Either(TA? a, TB? b)
    {
        if ((a is null) == (b is null))
            throw new ArgumentException("2 null or 2 not null");
        A = a;
        B = b;
    }
    public override string ToString()
        => HasA ? $"<A: {A}>" : $"<B: {B}>";
}