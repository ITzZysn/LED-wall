using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Xml.Serialization;

namespace LED_wall
{
    public class TCPServer
    {
        #region Public Variables

        public byte[] receivedmessage { get; private set; }
        public int[] Range = new int[2];

        public Action DataReceivedAction;
        #endregion

        #region Private Variables

        private bool ServerOnline;

        private TcpListener _tcpListener;
        #endregion

        #region Constructor

        public TCPServer() {}
        #endregion

        #region Public Functions

        public async Task StartServer()
        {
            var port = 13000;
            var hostAddress = IPAddress.Parse("127.0.0.1");

            this._tcpListener = new TcpListener(hostAddress, port);
            this._tcpListener.Start();

            this.ServerOnline = true;

            await this.HandleClients();
        }

        public void CloseServer()
        {
            this._tcpListener.Stop();
            this._tcpListener.Dispose();

            this.ServerOnline = false;
        }
        #endregion

        #region Private Functions

        private async Task HandleClients()
        {
            while (this.ServerOnline)
            {
                TcpClient client = await _tcpListener.AcceptTcpClientAsync();

                try
                {
                    NetworkStream tcpStream = client.GetStream();

                    while (true)
                    {
                        byte[] buffer = new byte[5];
                        int readTotal = 0;

                        while (readTotal < 5)
                        {
                            int bytesRead = await tcpStream.ReadAsync(
                                buffer.AsMemory(readTotal, 5 - readTotal));

                            if (bytesRead == 0)
                            {
                                return;
                            }

                            readTotal += bytesRead;
                        }

                        (byte[] errorm, bool error) = DataControl(buffer);

                        if (!error)
                        {
                            this.receivedmessage = buffer;
                            this.DataReceivedAction?.Invoke();
                        }
                        else
                        {
                            await tcpStream.WriteAsync(errorm);
                        }
                    }
                }
                catch (IOException)
                {
                    Debug.WriteLine("Client Disconected");
                }
                finally
                {
                    client.Close();
                }
            }
        }
        
        private (byte[], bool) DataControl(byte[] data)
        {
            if (data.Length != 5)
            {
                return (Encoding.UTF8.GetBytes("The data needs to be a group of five (00-ff 00-ff 00-ff 00-ff 00-ff)"),false);
            }

            if (data[0] >= Range[0])
            {
                if (!((data[0] == 255 && data[1] == 255) || (data[0] == 255) && data[1] == 0))
                {
                    return (Encoding.UTF8.GetBytes("Datapart xy not in range"), true);                   
                }
            }

            if (data[1] >= Range[1])
            {
                if (!((data[0] == 255 && data[1] == 255) || (data[0] == 255) && data[1] == 0))
                {
                    return (Encoding.UTF8.GetBytes("Datapart xy not in range"), true);
                }
            }

            return (Encoding.UTF8.GetBytes(string.Empty), false);
        }
        #endregion
    }
}
