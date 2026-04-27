using System.Net;
using System.Net.Sockets;
using TCPServer.Server.RequestHandlers;
using TCPServer.Server.Services;
using Timer = System.Timers.Timer;

namespace TCPServer.Server;

internal class LockHandler(string message, TcpServer server) : IRequestHandler
{
    public async Task HandleAsync(Player player, CancellationToken cancellationToken)
    {
        var dlmType = MessageManager.GetDLMType(message);
        var dlmMessage = MessageManager.GetMessageText(message);
        var pair = player.PlayerSession.Clients.FirstOrDefault(pair => pair.Key.ToString()!.Equals(dlmMessage));

        // if (pair.Key == null)
        // {
        //     return;
        // }
        
        string response = "";
        string broadcastResponse = "";

        if (dlmType == MessageManager.DLMType.Acquire)
        {
            var result = player.PlayerSession.Dlm.Acquire(dlmMessage);
            
            string usernameOfLockOwner = player.PlayerSession.Clients[player.PlayerSession.Dlm.LockOwner].Name;
            string usernameDlmMessage = player.PlayerSession.Clients[dlmMessage].Name;
            string lockAcquireText = MessageManager.CreateDLMMessage(MessageManager.DLMType.Info, $"{usernameOfLockOwner} acquired the lock");
            if (result == AcquireResult.LockOwner)
            {
                player.PlayerSession.State.CurrentLockOwner = lockAcquireText;
            }
            response = result switch
            {
                AcquireResult.LockOwner => MessageManager.CreateDLMResponse(MessageManager.DLMResponse.Success),
                AcquireResult.Enqueued => MessageManager.CreateDLMResponse(MessageManager.DLMResponse.Denied),
                AcquireResult.AlreadyInQueue => MessageManager.CreateDLMResponse(MessageManager.DLMResponse.Denied),
            };
            broadcastResponse = result switch
            {
                AcquireResult.LockOwner => lockAcquireText,
                AcquireResult.Enqueued =>  MessageManager.CreateDLMMessage(MessageManager.DLMType.Info,$"{usernameDlmMessage} was added to the queue"),
                AcquireResult.AlreadyInQueue => MessageManager.CreateDLMMessage(MessageManager.DLMType.Info,$"{usernameDlmMessage} is already in the queue"),
            };
            
            if (result == AcquireResult.LockOwner)
            {
                player.PlayerSession.Dlm.StartTimer();
            }
            
            await pair.Value.TcpClient.GetStream().WriteStringAsync(response, cancellationToken);
            await server.BroadcastAsync(player.PlayerSession, broadcastResponse, cancellationToken);
        }
        else if (dlmType == MessageManager.DLMType.Release)
        {
            response = MessageManager.CreateDLMResponse(MessageManager.DLMResponse.Denied);

            if (pair.Value.TcpClient.Connected)
            {
                await pair.Value.TcpClient.GetStream().WriteStringAsync(response, cancellationToken);
            }
        
            string username = player.PlayerSession.Clients[player.PlayerSession.Dlm.LockOwner].Name;
            string acquiredLockMessage = MessageManager.CreateDLMMessage(MessageManager.DLMType.Info, 
                $"{username} acquired the lock");
            string releasedLockMessage = MessageManager.CreateDLMMessage(MessageManager.DLMType.Info,
                $"{dlmMessage} released the lock and the lock is free");

            bool releaseResult = player.PlayerSession.Dlm.Release(dlmMessage);
            player.PlayerSession.State.CurrentLockOwner = releaseResult ? acquiredLockMessage : releasedLockMessage;
            
            string releaseResponse = releaseResult switch
            {
                true => MessageManager.CreateDLMResponse(MessageManager.DLMResponse.Success),
                false => MessageManager.CreateDLMResponse(MessageManager.DLMResponse.Denied)
            };
            string releaseBroadcastResponse = releaseResult switch
            {
                true => acquiredLockMessage,
                false => releasedLockMessage
            };
            if (releaseResult)
            {
                player.PlayerSession.Dlm.StartTimer();
            }
            else
            {
                player.PlayerSession.Dlm.StopTimer();
            }

            if (pair.Value.TcpClient.Connected)
            {
                await pair.Value.TcpClient.GetStream().WriteStringAsync(releaseResponse, cancellationToken);
            }

            await server.BroadcastAsync(player.PlayerSession, releaseBroadcastResponse, cancellationToken);
        }
        else
        {
            throw new NotImplementedException();
        }
    }
}