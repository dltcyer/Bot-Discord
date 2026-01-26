using System.Net.NetworkInformation;
using Discord.WebSocket;
using System.Threading.Tasks;
using Discord;
using System.Text;
class basicFunction
{
    public async Task ping(SocketMessage valor)
    {
        await valor.Channel.SendMessageAsync("Pong!");
    }
    public async Task Respostas_automaticas(SocketMessage valor)
    {
        if (valor.Content == "choramos")
        {
            await valor.Channel.SendMessageAsync("Chora, bb");
        }
        if (valor.Content == "chora")
        {
            await valor.Channel.SendMessageAsync("choramos, bb");
        }
    }
    public async Task limpar(SocketMessage valor)
    {
        var channel = valor.Channel as SocketTextChannel;

        if (channel != null)
        {
            var messages = await channel.GetMessagesAsync(99).FlattenAsync();

            bool certo = false;

            try
            {
                await channel.DeleteMessagesAsync(messages);
                certo = true;
            }
            catch
            {
                Console.WriteLine("deu ruim");
            }
            if (certo)
            {
                var embed = new EmbedBuilder()
           .WithTitle("Mensagens do Bot!")
           .WithDescription("" + valor.Author.Username
 + "")
           .WithColor(Color.DarkRed)
           .AddField("🧹 Moderação",
               "Mensagens limpas!",
               inline: false)
           .WithFooter("Bot desenvolvido por lamofthebrasil")
           .WithCurrentTimestamp()
           .Build();
                await valor.Channel.SendMessageAsync(embed: embed);
            }
            else
            {
                await valor.Channel.SendMessageAsync("❌ Não consegui apagar as mensagens.");
            }
        }
        else
        {
            Console.WriteLine("Não consigo ver nada");
        }
    }
    public async Task cmds(SocketMessage valor)
    {
        var embed = new EmbedBuilder()
           .WithTitle("📜 Painel de Comandos")
           .WithDescription("Veja abaixo os comandos disponíveis")
           .WithColor(Color.DarkBlue)
           .AddField("🧹 Moderação",
               "`!limpar` → Limpa mensagens\n`!ping` → Testa a latência",
               inline: false)
           .WithFooter("Bot desenvolvido por você 😎")
           .WithCurrentTimestamp()
           .Build();

        await valor.Channel.SendMessageAsync(embed: embed);
    }
}