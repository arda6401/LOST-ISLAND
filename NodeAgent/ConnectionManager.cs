using System.Net;
using System.Net.Sockets;
using System.Text;

public static class ConnectionManager
{
    private static TcpListener Listener = null;
    public static void Start()
    {
        Listener = new TcpListener(IPAddress.Any, ConfigurationManager.Config.Port);
        Listener.Start();

        TcpClient client = Listener.AcceptTcpClient();
        Console.WriteLine("Bir istemci bağlandı!");
        Task.Run(() => HandleClientAsync(client));

    }

    private static async Task HandleClientAsync(TcpClient client)
    {
        try
        {
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int read = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (read <= 0)
            {
                client.Close();
                return;
            }
            string initialData = Encoding.ASCII.GetString(buffer, 0, read);

            byte[] data = new byte[read];
            Array.Copy(buffer, 0, data, 0,read);

            HandleConnection(client,data);
        }
        catch(Exception e)
        {
            // log
            client.Close();
        }

    }

    private static void HandleConnection(TcpClient client, byte[] initialData)
    {
        try
        {
            Session session = new Session(client, initialData);
            _ = session.StartAsync();

        }
        catch (Exception e)
        {
            // log
        }

    }
}