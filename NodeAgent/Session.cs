using System.Net.Sockets;
using NodeAgent.UI.Components;

public class Session
{

    private TcpClient client = null;
    private NetworkStream stream;
    private byte[] _initalData;
    public bool IsConnected => client.Connected;
    private GameServerInstance serverData;


    public Session(TcpClient c, byte[]? initalData = null)
    {
        client = c;
        client.NoDelay = true;
        this.stream = client.GetStream();
        this._initalData = initalData;
    }
    public async Task StartAsync()
    {
        if (_initalData != null && _initalData.Length > 0)
        {
            HandleRawData(_initalData, _initalData.Length);
            _initalData = null;
        }
        byte[] buffer = new byte[4096];

        while (true)
        {
            int bytesRead = 0;
            try
            {
                bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
            }
            catch (Exception ex)
            {
                // 
            }
            if (bytesRead <= 0)
            {
                // log
            }
            HandleRawData(buffer, bytesRead);

        }
    }
    private void HandleRawData(byte[] buffer,int length)
    {
        try
        {
            // messagemanager
        }
        catch(Exception ex)
        {
            // todo log
        }
    }
    public void Send(byte[] buffer)
    {
        if(!client.Connected)
        {
            // log
            return;

        }
        try
        {
            stream.Write(buffer,0,buffer.Length);
        }
        catch(Exception e)
        {
            // log
        }
    }

    private bool _isClosed = false;
    private void Close()
    {
        if(_isClosed) return;

        _isClosed =true;


        try
        {
            stream?.Close();
            client?.Close();
        }
        catch(Exception e)
        {
            // log
        }
      // log closed   
    }

    private void Dispose()
    {
        Close();
        GC.SuppressFinalize(this);
    }


}
