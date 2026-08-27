using System.Net.Sockets;

namespace Tetris
{
    public static class DataSender
    {
        #region Private Variables

        private static TcpClient _client;
        private static NetworkStream _stream;
        #endregion

        #region Public Functions

        public static void ConnectToTCPServer(string hostname = "127.0.0.1", int port = 13000)
        {
            DataSender._client = new TcpClient();
            DataSender._client.Connect(hostname, port);

            DataSender._stream = DataSender._client.GetStream();
        }

        public static async Task SendData(Block[] blockData) 
        {
            byte[] message = [255, 0, 0, 0, 0];

            await DataSender._stream.WriteAsync(message);

            foreach(Block block in blockData)
            {
                message = block.TcpWallData;

                await DataSender._stream.WriteAsync(message);
            }
        }
        #endregion
    }
}
