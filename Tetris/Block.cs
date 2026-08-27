namespace Tetris
{
    public class Block
    {
        #region Public Varibles with Properties

        public byte[] TcpWallData { get; private set; }

        public byte PositionX
        {
            get
            {
                return this._positionX;
            }
            set
            {
                this._positionX = value;
                this.TcpWallData[0] = value;
            }
        }
        public byte PositionY
        {
            get
            {
                return this._positionY;
            }
            set
            {
                this._positionY = value;
                this.TcpWallData[1] = value;
            }
        }

        public bool IsPivot { get; private set; }

        public bool IsRotateable { get; private set; }
        #endregion

        #region Public Varibles without Properties

        public bool IsStopped;
        #endregion

        #region Private Varibles

        private byte _positionX;
        private byte _positionY;
        #endregion

        #region Constructor

        public Block(byte[] data, bool isPivot, bool isRotateable)
        {
            this.TcpWallData = data;

            this.PositionX = data[0];
            this.PositionY = data[1];

            this.IsPivot = isPivot;
            this.IsRotateable = isRotateable;
        }
        #endregion

        #region Public Functions
        public static Block Clone(Block template)
        {
            return new Block((byte[])template.TcpWallData.Clone(), template.IsPivot, template.IsRotateable);
        }
        #endregion
    }
}
