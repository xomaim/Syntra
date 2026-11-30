using System.IO.Pipes;
using System.Text;
using System.Text.Json.Nodes;

namespace Syntra;

// Discord Rich Presence over Discord's local pipe (the same way games show "Playing …").
// Talks only to the Discord app on this PC. Off until the Application ID below is filled in.
static class DiscordConfig
{
    public const string AppId = "1576403502211801179";
    const string NormalLogo = "https://raw.githubusercontent.com/xomaim/Syntra/main/docs/site/img/logo.png";
    const string XmasLogo = "https://raw.githubusercontent.com/xomaim/Syntra/main/docs/site/img/logo-xmas.png";
    public static string Logo => Snow.On ? XmasLogo : NormalLogo;
    public const string Site = "https://raw.githack.com/xomaim/Syntra/main/docs/site/index.html";
    public const string Download = "https://github.com/xomaim/Syntra/releases/latest/download/Syntra.exe";
    public static bool On => AppId.Length > 0;
}

sealed class DiscordPresence
{
    readonly CancellationTokenSource cts = new();
    readonly long started = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    NamedPipeClientStream? pipe;
    string details = "", state = "", sent = "";
    DateTime lastSend = DateTime.MinValue;
    bool enabled;

    public DiscordPresence() { _ = Run(); }

    public void Set(bool on, string newDetails, string newState)
    {
        enabled = on; details = newDetails; state = newState;
    }

    public void Stop() { try { cts.Cancel(); } catch { } try { pipe?.Dispose(); } catch { } }

    static byte[] Frame(int op, string json)
    {
        var body = Encoding.UTF8.GetBytes(json);
        var buf = new byte[8 + body.Length];
        BitConverter.GetBytes(op).CopyTo(buf, 0);
        BitConverter.GetBytes(body.Length).CopyTo(buf, 4);
        body.CopyTo(buf, 8);
        return buf;
    }

    async Task<bool> Connect()
    {
        for (int i = 0; i < 10; i++)
        {
            var p = new NamedPipeClientStream(".", "discord-ipc-" + i, PipeDirection.InOut, PipeOptions.Asynchronous);
            try
            {
                await p.ConnectAsync(400, cts.Token);
                var hello = new JsonObject { ["v"] = 1, ["client_id"] = DiscordConfig.AppId };
                await p.WriteAsync(Frame(0, hello.ToJsonString()), cts.Token);
                var head = new byte[8];
                if (await p.ReadAsync(head, cts.Token) < 8) { p.Dispose(); continue; }
                var len = BitConverter.ToInt32(head, 4);
                var rest = new byte[Math.Clamp(len, 0, 65536)];
                int got = 0;
                while (got < rest.Length) { int n = await p.ReadAsync(rest.AsMemory(got), cts.Token); if (n == 0) break; got += n; }
                pipe = p; sent = "";
                return true;
            }
            catch { p.Dispose(); }
        }
        return false;
    }

    async Task Run()
    {
        if (!DiscordConfig.On) return;
        while (!cts.IsCancellationRequested)
        {
            try
            {
                if (pipe == null || !pipe.IsConnected)
                {
                    pipe = null;
                    if (!await Connect()) { await Task.Delay(15000, cts.Token); continue; }
                }
                var want = enabled ? details + "\n" + state : "";
                // Discord allows a few updates per 20 s: only send changes, at most every 5 s.
                if (want != sent && (DateTime.UtcNow - lastSend).TotalSeconds >= 5)
                {
                    JsonNode? activity = null;
                    if (enabled)
                        activity = new JsonObject
                        {
                            ["details"] = details,
                            ["state"] = state,
                            ["timestamps"] = new JsonObject { ["start"] = started },
                            ["assets"] = new JsonObject { ["large_image"] = DiscordConfig.Logo, ["large_text"] = "Syntra by Pixy Studios" },
                            ["buttons"] = new JsonArray(
                                new JsonObject { ["label"] = "View Site", ["url"] = DiscordConfig.Site },
                                new JsonObject { ["label"] = "Download", ["url"] = DiscordConfig.Download }),
                        };
                    var msg = new JsonObject
                    {
                        ["cmd"] = "SET_ACTIVITY",
                        ["args"] = new JsonObject { ["pid"] = Environment.ProcessId, ["activity"] = activity },
                        ["nonce"] = Guid.NewGuid().ToString(),
                    };
                    await pipe!.WriteAsync(Frame(1, msg.ToJsonString()), cts.Token);
                    // read and discard Discord's reply
                    var head = new byte[8];
                    if (await pipe.ReadAsync(head, cts.Token) == 8)
                    {
                        var rest = new byte[Math.Clamp(BitConverter.ToInt32(head, 4), 0, 65536)];
                        int got = 0;
                        while (got < rest.Length) { int n = await pipe.ReadAsync(rest.AsMemory(got), cts.Token); if (n == 0) break; got += n; }
                    }
                    sent = want; lastSend = DateTime.UtcNow;
                }
                await Task.Delay(1000, cts.Token);
            }
            catch (OperationCanceledException) { break; }
            catch { try { pipe?.Dispose(); } catch { } pipe = null; await Task.Delay(5000); }
        }
    }
}
