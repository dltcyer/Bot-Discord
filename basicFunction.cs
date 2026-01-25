using System.Net.NetworkInformation;
using Discord.WebSocket;
using System.Threading.Tasks;
using Discord;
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
                await valor.Channel.SendMessageAsync("🧹 As mensagens foram apagadas!");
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
}