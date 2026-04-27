using System.Timers;
using Microsoft.Extensions.Logging;
using TCPServer.Server.RequestHandlers;
using TCPServer.Server.RoboTeachServer.Types;
using TCPServer.Server.Services;

namespace TCPServer.Server.RoboTeachServer.Services.DLM;

public class Dlm
{
    /// <summary>
    /// address of the client owning the lock
    /// </summary>
    public string LockOwner;

    /// <summary>
    /// queue of clients who requested the lock
    /// </summary>
    public Queue<string> Queue = new();

    private readonly CancellationToken _token;
    private readonly System.Timers.Timer timer = new();
    private readonly TcpServer _server;
    private readonly Session _session;
    private readonly ILogger<Dlm> _logger;
    
    private readonly TimeSpan timerLength = TimeSpan.FromSeconds(300);

    public Dlm(TcpServer server, Session session, CancellationToken token, ILogger<Dlm> logger)
    {
        _server = server;   
        _session = session;
        _token = token;
        _logger = logger;
        
        timer.Elapsed += OnTimedEvent;
        server.OnDisconnect += OnPlayerDisconnected;
    }

    public void OnPlayerDisconnected(Player player)
    {
        try
        {
            if (player.TcpClient?.Client == null) return;
            var remoteEndpoint = player.TcpClient.Client.RemoteEndPoint!.ToString();
            if (!string.IsNullOrEmpty(LockOwner) && LockOwner.Equals(remoteEndpoint))
            {
                var message = MessageManager.CreateDLMMessage(MessageManager.DLMType.Release, remoteEndpoint);
                new LockHandler(message, _server).HandleAsync(player, _token).Wait();
            }

            RemoveFromQueue(remoteEndpoint);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }
    }


    /// <summary>
    /// Assigns the given address to LockOwner when the field is null. If not then adds the address to the queue.
    /// </summary>
    /// <param name="address">the address of the client trying to acquire the lock</param>
    /// <returns>1 when the given address becomes the Lock owner. 0 when the address gets put in the queue. -1 when the address is in the queue already.</returns>
    public AcquireResult Acquire(string address)
    {
        if (string.IsNullOrEmpty(LockOwner))
        {
            LockOwner = address;
            return AcquireResult.LockOwner;
        }

        if (Queue.Contains(address))
        {
            return AcquireResult.AlreadyInQueue;
        }

        Queue.Enqueue(address);
        return AcquireResult.Enqueued;
    }

    /// <summary>
    /// Removes the given address as the lock owner.
    /// </summary>
    /// <param name="address">The address of the client wanting to release the lock.</param>
    /// <returns>True when the lock owner is now a client from the queue. False when nobody is the lock owner.</returns>
    public bool Release(string address)
    {
        if (LockOwner != null && LockOwner.Equals(address))
        {
            if (Queue.Count > 0)
            {
                return Queue.TryDequeue(out LockOwner);
            }

            LockOwner = null;
            return false;
        }

        return false;
    }

    /// <summary>
    /// Removes the given address from the queue
    /// </summary>
    /// <param name="address">The address of the client to be removed</param>
    private void RemoveFromQueue(string address)
    {
        if (Queue.Contains(address))
        {
            Queue = new Queue<string>(Queue.Where(s => s != address));
        }
    }

    public void StartTimer()
    {
        timer.Interval = 300000;
        timer.Enabled = true;
    }

    public void StopTimer()
    {
        timer.Enabled = false;
    }

    private void OnTimedEvent(object sender, ElapsedEventArgs e)
    {
        try
        {
            var pair = _session.Clients.FirstOrDefault(pair => pair.Key.ToString()!.Equals(LockOwner));
            if (pair.Key == null || pair.Value == null) return;
            
            var remoteEndpoint = pair.Key.ToString();
            if (!string.IsNullOrEmpty(LockOwner) && LockOwner.Equals(remoteEndpoint))
            {
                var message = MessageManager.CreateDLMMessage(MessageManager.DLMType.Release, remoteEndpoint);
                new LockHandler(message, _server).HandleAsync(pair.Value, _token).Wait();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }
    }
}