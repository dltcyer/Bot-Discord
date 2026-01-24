using Discord;
using Discord.WebSocket;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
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

        client.Ready += () =>
        {
            Console.WriteLine("Bot conectado e pronto");
            return Task.CompletedTask;
        };

        client.MessageReceived += async msg =>
        {
            Console.WriteLine("Evento recebido");
            if (msg.Author.IsBot) return;
            var basic = new basicFunction();

            basic.Respostas_automaticas(msg);

            Console.WriteLine($"Mensagem: {msg.Content}");
            if (msg.Content == "!ping")
            {
                basic.ping(msg);
            }

        };

        await client.LoginAsync(TokenType.Bot, token);
        await client.StartAsync();

        await Task.Delay(-1);
    }
}
