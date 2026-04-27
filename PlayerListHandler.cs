using System.Collections;
using System.Net;
using System.Net.Sockets;
using TCPServer.Server.RequestHandlers;

namespace TCPServer.Server.RoboTeachServer.RequestHandlers;

internal class PlayerListHandler(string message, TcpServer server): IRequestHandler
{
    public async Task HandleAsync(Player player, CancellationToken cancellationToken)
    {
        string response = "LockOwner:\n";
        if (player.PlayerSession.Dlm.LockOwner != null)
        {
            string username = player.PlayerSession.Clients[player.PlayerSession.Dlm.LockOwner].Name;
            response += $"{username}<{player.PlayerSession.Dlm.LockOwner}>\n \n";
        }
        else
        {
            response += $"none\n \n";
        }

        response += "queue:\n";
        Queue tmp = (Queue)new Queue(player.PlayerSession.Dlm.Queue).Clone();
        Queue<string> queue = new Queue<string>(tmp.Cast<string>());
        
        while (queue.Count > 0)
        {
            queue.TryDequeue(out string dequeuedElement);
            string username = player.PlayerSession.Clients[dequeuedElement!].Name;
            response += $"{username}<{dequeuedElement}>\n";
        }
        response += "\n";
        
        response += "all players:\n";
        foreach (var (playerEndPoint, p) in player.PlayerSession.Clients)
        {
            response += $"{p.Name}<{playerEndPoint}>\n";
        }
        
        await player.TcpClient.GetStream().WriteStringAsync(MessageManager.CreatePlayerListMessage(response), cancellationToken);
    }
}