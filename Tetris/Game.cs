using System.Runtime.InteropServices;


namespace Tetris
{
    public class Game
    {
        #region Public Variables

        public Block[,] Matrix { get; private set; } = new Block[10, 20];
        #endregion

        #region Private Variables

        private PeriodicTimer GameTickTimer = new PeriodicTimer(TimeSpan.FromSeconds(0.5));

        private bool isFalling = false;

        private Block[] currentBlocks;
        private List<int> fullRowIDs = new List<int>();

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey); // no Idea how this works and what a DLLImport is but it works

        private readonly SemaphoreSlim boardLock = new SemaphoreSlim(1, 1);// AI Code
        #endregion

        #region Constructor

        public Game()
        {
            DataSender.ConnectToTCPServer();
        }
        #endregion

        #region Public Functions
        public async Task StartGame()
        {

            this.TrySpawnBlock();

            this.isFalling = true;

            await DataSender.SendData(this.Matrix.OfType<Block>().ToArray());
            await Task.Delay(1000);

            await Task.WhenAll // To do 2 things at the same time;
            (
            this.KeyboardActionsStarter(),
            this.GameTicksHandler()
            );

        }

        public static bool IsKeyPressed(int key)
        {
            return (GetAsyncKeyState(key) & 0x8000) != 0; //AI
        }
        #endregion

        #region Private Async Functions

        private async Task RestartGame()
        {
            Matrix = new Block[10, 20];
            fullRowIDs.Clear();
            currentBlocks = [];
            isFalling = false;

            TrySpawnBlock();

            await DataSender.SendData(Matrix.OfType<Block>().ToArray());
        }

        private async Task GameTicksHandler()
        {
            while (await this.GameTickTimer.WaitForNextTickAsync())
            {

                if (this.isFalling)
                    this.isFalling = await this.MoveShape((int)HorizontalMoveDirection.Dont, (int)VerticalMoveDirection.Down, this.currentBlocks);

                if (!this.isFalling)
                {
                    foreach (Block block in this.currentBlocks)
                    {
                        block.IsStopped = true;
                    }

                    if (this.IsARowFull())
                        await this.FullRowHandler();

                    if (!this.TrySpawnBlock())
                    {
                        await this.RestartGame();
                        continue;
                    }
                }

                await DataSender.SendData(this.Matrix.OfType<Block>().ToArray());
            }
        }

        private async Task KeyboardActionsStarter()
        {
            await this.KeyHandler();
        }

        private async Task KeyInputUser(int Key)
        {
            switch (Key)
            {
                case 0x41://A
                    await this.MoveShape((int)HorizontalMoveDirection.Left, (int)VerticalMoveDirection.Dont, this.currentBlocks);
                    break;

                case 0x44://D
                    await this.MoveShape((int)HorizontalMoveDirection.Right, (int)VerticalMoveDirection.Dont, this.currentBlocks);
                    break;

                case 0x53://S
                    await this.MoveShape((int)HorizontalMoveDirection.Dont, (int)VerticalMoveDirection.Down, this.currentBlocks);
                    break;
                case 0x57://w
                    await this.TryRotateShapeCounterClockWise(this.currentBlocks);
                    break;
            }

        }

        private async Task KeyHandler() //AI Code
        {
            const int repeatDelay = 200;

            int[] keys = { 0x41, 0x44, 0x53, 0x57 };

            Dictionary<int, bool> wasDown = new Dictionary<int, bool>();

            foreach (int key in keys)
                wasDown[key] = false;

            List<int> pressedKeys = new List<int>();

            int? activeKey = null;
            DateTime nextRepeat = DateTime.MinValue;

            while (true)
            {
                foreach (int key in keys)
                {
                    bool isDown = IsKeyPressed(key);

                    if (isDown && !wasDown[key])
                    {
                        pressedKeys.Remove(key);
                        pressedKeys.Add(key);

                        activeKey = key;

                        await this.KeyInputUser(activeKey.Value);

                        nextRepeat = DateTime.Now.AddMilliseconds(repeatDelay);
                    }

                    if (!isDown && wasDown[key])
                    {
                        pressedKeys.Remove(key);

                        if (activeKey == key)
                        {
                            if (pressedKeys.Count > 0)
                            {
                                activeKey = pressedKeys[^1];

                                await this.KeyInputUser(activeKey.Value);

                                nextRepeat = DateTime.Now.AddMilliseconds(repeatDelay);
                            }
                            else
                            {
                                activeKey = null;
                            }
                        }
                    }

                    wasDown[key] = isDown;
                }

                if (activeKey.HasValue &&
                    pressedKeys.Contains(activeKey.Value) &&
                    DateTime.Now >= nextRepeat)
                {
                    await this.KeyInputUser(activeKey.Value);

                    nextRepeat = DateTime.Now.AddMilliseconds(repeatDelay);
                }

                await Task.Delay(10);
            }
        }

        private async Task<bool> MoveShape(int horizontalDirection, int verticalDirection, Block[] currentBlocks)
        {
            await this.boardLock.WaitAsync();

            try
            {
                int directionX = (int)horizontalDirection;
                int directionY = (int)verticalDirection;

                foreach (Block block in currentBlocks)
                {
                    int newX = block.PositionX + directionX;
                    int newY = block.PositionY + directionY;

                    if (newX < 0 || newX >= this.Matrix.GetLength(0) || newY < 0 || newY >= this.Matrix.GetLength(1))
                        return false;


                    Block? destination = this.Matrix[newX, newY];

                    if (destination != null && !currentBlocks.Contains(destination) && destination.IsStopped)
                        return false;
                }

                //if (!this.IsClearBelowShape(currentBlocks))
                //    return false;

                foreach (Block block in currentBlocks)
                {
                    this.Matrix[block.PositionX, block.PositionY] = null;
                }

                foreach (Block block in currentBlocks)
                {
                    block.PositionX = (byte)(block.PositionX + directionX);
                    block.PositionY = (byte)(block.PositionY + directionY);

                    this.Matrix[block.PositionX, block.PositionY] = block;
                }
            }
            finally
            {
                this.boardLock.Release();
            }

            await DataSender.SendData(this.Matrix.OfType<Block>().ToArray());

            return true;
        }

        private async Task FullRowHandler()
        {
            foreach (int row in this.fullRowIDs)
            {
                for (int col = 0; col < this.Matrix.GetLength(0); col++)
                {
                    this.Matrix[col, row] = null;
                }
            }

            List<int> rowsAboveFullRows = Enumerable.Range(0, this.fullRowIDs.Min()).ToList(); // Asked AI whats the fastet way to create a list of ints as 0-x
            List<Block> vaacumFillers = new List<Block>();

            foreach (int row in rowsAboveFullRows)
            {
                for (int col = 0; col < this.Matrix.GetLength(0); col++)
                {
                    if (this.Matrix[col, row] != null)
                        vaacumFillers.Add(this.Matrix[col, row]);
                }
            }

            if (vaacumFillers.Count > 0)
                await this.MoveShape((int)HorizontalMoveDirection.Dont, this.fullRowIDs.Count, vaacumFillers.ToArray());

            this.fullRowIDs.Clear();
        }

        private async Task<bool> TryRotateShapeCounterClockWise(Block[] shape)
        {
            await this.boardLock.WaitAsync();

            try
            {
                int xPivot = 0;
                int yPivot = 0;

                int xMovingVector = 0;
                int yMovingVector = 0;

                foreach (Block block in shape)
                {
                    if (block.IsRotateable == true)
                    {
                        if (block.IsPivot)
                        {
                            xPivot = block.PositionX;
                            yPivot = block.PositionY;
                        }
                    }
                    else
                        return false;
                }

                List<(int, int)> movingVectors = new List<(int, int)>();

                foreach (Block block in shape)
                {
                    xMovingVector = block.PositionY - yPivot;
                    yMovingVector = -(block.PositionX - xPivot);

                    int newX = xPivot + xMovingVector;
                    int newY = yPivot + yMovingVector;

                    if (newX < 0 || newX >= this.Matrix.GetLength(0) || newY < 0 || newY >= this.Matrix.GetLength(1))
                        return false;


                    Block? destination = this.Matrix[newX, newY];

                    if (destination != null && !shape.Contains(destination) && destination.IsStopped)
                        return false;

                    movingVectors.Add((xMovingVector, yMovingVector));
                }               

                foreach (Block block in shape)
                {
                    Matrix[block.PositionX, block.PositionY] = null;
                }

                for (int i = 0; i < shape.Length; i++)
                {
                    shape[i].PositionX = (byte)(xPivot + movingVectors[i].Item1);
                    shape[i].PositionY = (byte)(yPivot + movingVectors[i].Item2);

                    Matrix[(byte)(xPivot + movingVectors[i].Item1), (byte)(yPivot + movingVectors[i].Item2)] = shape[i];
                }
            }
            finally
            {
                this.boardLock.Release();
            }

            await DataSender.SendData(Matrix.OfType<Block>().ToArray());
            return true;
        }
        #endregion

        #region private Functions

        private bool TrySpawnBlock()
        {
            Block[] shape = Shapes._Shapes[Random.Shared.Next(Shapes._Shapes.Count)];

            Block[] newBlocks = shape.Select(block => Block.Clone(block)).ToArray();

            foreach (Block block in newBlocks)
            {
                Block? existing = this.Matrix[block.PositionX, block.PositionY];

                if (existing != null && existing.IsStopped)
                    return false;
            }

            this.currentBlocks = newBlocks;

            foreach (Block block in this.currentBlocks)
            {
                this.Matrix[block.PositionX, block.PositionY] = block;
            }

            this.isFalling = true;
            return true;
        }

        private bool IsARowFull()
        {
            bool isfull = false;

            for (int row = 0; row < this.Matrix.GetLength(1); row++)
            {
                isfull = true;

                for (int col = 0; col < this.Matrix.GetLength(0); col++)
                {
                    if (this.Matrix[col, row] == null)
                    {
                        isfull = false;
                        break;
                    }
                }

                if (isfull)
                    this.fullRowIDs.Add(row);
            }

            if (this.fullRowIDs.Count > 0)
                return true;
            else
                return false;
        }       

        private bool IsClearBelowShape(Block[] shape)
        {
            foreach (Block block in shape)
            {
                int newX = block.PositionX;
                int newY = block.PositionY + 1;

                if (newX < 0 || newX >= this.Matrix.GetLength(0) ||
                    newY < 0 || newY >= this.Matrix.GetLength(1))
                {
                    return false;
                }

                Block? destination = this.Matrix[newX, newY];

                if (destination != null && !shape.Contains(destination) && destination.IsStopped)
                {
                    return false;
                }
            }

            return true;
        }
       
        #endregion
    }
}