using Discord;
using Discord.WebSocket;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

class Program
{
    static async Task Main()
    {
        var basic = new basicFunction();

        var token = Environment.GetEnvironmentVariable("DISCORD_TOKEN");

        if (string.IsNullOrWhiteSpace(token))
        {
            Console.WriteLine("DISCORD_TOKEN não encontrado nas variáveis de ambiente");
            return;
        }

        var client = new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents =
                GatewayIntents.Guilds |
                GatewayIntents.GuildMessages |
                GatewayIntents.MessageContent
        });

        client.Log += msg =>
        {
            Console.WriteLine(msg);
            return Task.CompletedTask;
        };

        var commands = new List<ApplicationCommandProperties>
        {
            new SlashCommandBuilder()
                .WithName("ping")
                .WithDescription("Responde pong")
                .Build()
        };

        client.Ready += async () =>
        {
            Console.WriteLine("Bot conectado e pronto");
            await client.Rest.BulkOverwriteGlobalCommands(commands.ToArray());
        };

        client.MessageReceived += async msg =>
        {
            if (msg.Author.IsBot) return;
            basic.Respostas_automaticas(msg);
        };

        client.MessageReceived += async command =>
        {
            if (command.Content == "!cmds")
            {
                basic.cmds(command);
            }
            if (command.Content == "!ping")
            {
                basic.ping(command);
            }
        };
        client.MessageReceived += async command =>
             {
                 if (command.Content == "!limpar")
                 {
                     var basic = new basicFunction();
                     await basic.limpar(command);
                 }
             };
        await client.LoginAsync(TokenType.Bot, token);
        await client.StartAsync();

        await Task.Delay(-1);
    }
}
