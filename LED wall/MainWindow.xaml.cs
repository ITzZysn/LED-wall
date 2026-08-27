using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LED_wall
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Private Variables
        private TCPServer server;
        private Rectangle[,] pixels;

        private int x;
        private int y;

        private double wallWidth;
        private double wallHeight;

        private double pixelWidth;
        private double pixelHeight;
        #endregion

        #region Constructor
        public MainWindow()
        {
            this.InitializeComponent();
            this.DrawWall(10, 20);
            this.StartServer();
        }
        #endregion

        #region Public Functions

        public async void StartServer()
        {
            this.server = new TCPServer();
            this.server.Range = [20, 20];

            this.server.DataReceivedAction += MessageReceiver;

            await server.StartServer();
        }
        #endregion

        #region Private Functions

        private void MessageReceiver()
        {
            byte[] data = this.server.receivedmessage;

            if (data[0] == 255 && data[1] == 255)
            {
                this.ClearPixelColors();
                this.server.CloseServer();
                return;
            }
            if (data[0] == 255 && data[1] == 0)
            {
                this.ClearPixelColors();
                return;
            }

            pixels[data[0], data[1]].Fill = new SolidColorBrush(Color.FromRgb(data[2], data[3], data[4]));
        }

        private void DrawWall(int x, int y)
        {
            this.x = x;
            this.y = y;

            this.wallWidth = this.wall.Width;
            this.wallHeight = this.wall.Height;

            this.pixelWidth = this.wallWidth / this.x;
            this.pixelHeight = this.wallHeight / this.y;

            this.pixels = new Rectangle[x, y];

            this.DrawBG();
            this.DrawPixels();
            this.DrawLines();
        }

        private void DrawPixels()
        {
            this.pixels = new Rectangle[x, y];

            Rectangle BG = new Rectangle();

            BG.Width = this.wallWidth;
            BG.Height = this.wallHeight;

            BG.Fill = Brushes.Black;

            this.wall.Children.Add(BG);

            StackPanel column = new StackPanel();

            for (int i = 0; i < y; i++)
            {
                StackPanel row = new StackPanel();
                row.Orientation = Orientation.Horizontal;

                for (int j = 0; j < x; j++)
                {
                    Rectangle pixel = new Rectangle();

                    pixel.Width = this.pixelWidth;
                    pixel.Height = this.pixelHeight;

                    this.pixels[j, i] = pixel;
                    row.Children.Add(pixel);
                }

                column.Children.Add(row);
            }

            this.wall.Children.Add(column);
        }

        private void DrawLines()
        {
            for (int i = 0; i < x + 1; i++)
            {
                Line separatorLine = new Line();

                separatorLine.Stroke = Brushes.DarkGoldenrod;
                separatorLine.StrokeThickness = 2;

                separatorLine.X1 = i * this.pixelWidth;
                separatorLine.X2 = i * this.pixelWidth;

                separatorLine.Y2 = this.wallHeight;

                this.wall.Children.Add(separatorLine);
            }

            for (int i = 0; i < y + 1; i++)
            {
                Line separatorLine = new Line();

                separatorLine.Stroke = Brushes.DarkGoldenrod;
                separatorLine.StrokeThickness = 2;

                separatorLine.Y1 = i * this.pixelHeight;
                separatorLine.Y2 = i * this.pixelHeight;

                separatorLine.X2 = this.wallWidth;

                this.wall.Children.Add(separatorLine);
            }
        }

        private void DrawBG()
        {
            Rectangle BG = new Rectangle();

            BG.Width = this.wallWidth;
            BG.Height = this.wallHeight;

            BG.Fill = Brushes.Black;

            this.wall.Children.Add(BG);

        }

        private void ClearPixelColors()
        {
            foreach (Rectangle rectangle in pixels)
            {
                rectangle.Fill = Brushes.Black;
            }
        }
        #endregion
    }
}