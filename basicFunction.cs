using System.Net.NetworkInformation;
using Discord.WebSocket;
using System.Threading.Tasks;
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
}