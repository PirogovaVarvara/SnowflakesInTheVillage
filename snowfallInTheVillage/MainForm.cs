namespace snowfallInTheVillage
{
    /// <summary>
    /// Главная форма приложения, отображающая анимированный снегопад на фоне изображения деревни.
    /// Содержит логику инициализации снежинок, их анимации и обработки пользовательского ввода.
    /// </summary>
    public partial class MainForm : Form
    {
        private Bitmap frameBuffer;
        private Graphics frameBufferGraphics;

        private const int SnowflakesPointsSize = 150;
        int[] SnowflakesPointsX = new int[SnowflakesPointsSize];
        int[] SnowflakesPointsY = new int[SnowflakesPointsSize];
        double[] SnowflakesPointsSpeed = new double[SnowflakesPointsSize];

        private const int snowflakeDem = 20;
        private Size snowflakeSize;

        private int snowflakeDeltaY = 3;
        private int snowflakeCoordinateY = -20;

        private readonly Random random = new();

        private System.Windows.Forms.Timer timer;
        const int timerInterval = 200;

        /// <summary>
        /// Получает изображение снежинки, используемое для отрисовки в анимации снегопада.
        /// </summary>
        public Image pictureSnowflakes2 { get; private set; }

        /// <summary>
        /// Получает фоновое изображение деревни, на котором отображается снегопад.
        /// </summary>
        public Image pictureVillage { get; private set; }

        /// <summary>
        /// Инициализирует новый экземпляр класса MainForm.
        /// Выполняет настройку размеров снежинок, загрузку графических ресурсов и инициализацию таймера для анимации.
        /// </summary>
        public MainForm()
        {
            InitializeComponent();

            snowflakeSize = new Size(width: snowflakeDem, height: snowflakeDem);

            pictureSnowflakes2 = Properties.Resources.snowflake2;
            pictureVillage = Properties.Resources.village;

            System.Windows.Forms.Timer myTimer = new()
            {
                Interval = timerInterval
            };
            timer = myTimer;
            timer.Tick += Timer_Tick;
        }

        private void UpdateFrameBuffer()
        {
            frameBufferGraphics.Clear(Color.Transparent);

            using (var graphics = Graphics.FromImage(frameBuffer))
            {
                graphics.Clear(Color.Transparent);
                for (var indexSnowflakesPoints = 0; indexSnowflakesPoints < SnowflakesPointsSize; indexSnowflakesPoints++)
                {
                    graphics.DrawImage(pictureSnowflakes2,
                        SnowflakesPointsX[indexSnowflakesPoints],
                        SnowflakesPointsY[indexSnowflakesPoints],
                        snowflakeSize.Width,
                        snowflakeSize.Height);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            frameBuffer = new Bitmap(this.Width, this.Height);
            frameBufferGraphics = Graphics.FromImage(frameBuffer);
            for (var indexSnowflakesPoints = 0; indexSnowflakesPoints < SnowflakesPointsSize; indexSnowflakesPoints++)
            {
                SnowflakesPointsX[indexSnowflakesPoints] = random.Next(Width);
                SnowflakesPointsY[indexSnowflakesPoints] = snowflakeCoordinateY;
                SnowflakesPointsSpeed[indexSnowflakesPoints] = random.NextDouble() * 100;
            }
            UpdateFrameBuffer();
            pictureBox1.Image = frameBuffer;
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            for (var indexSnowflakesPoints = 0; indexSnowflakesPoints < SnowflakesPointsSize; indexSnowflakesPoints++)
            {
                if (SnowflakesPointsY[indexSnowflakesPoints] > Height)
                {
                    SnowflakesPointsY[indexSnowflakesPoints] = -snowflakeSize.Height;
                    SnowflakesPointsX[indexSnowflakesPoints] = random.Next(Width);
                }
                else
                {
                    SnowflakesPointsY[indexSnowflakesPoints] += (int)(snowflakeDeltaY * SnowflakesPointsSpeed[indexSnowflakesPoints]);
                }
            }
            UpdateFrameBuffer();
            pictureBox1.Image = frameBuffer;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            Application.Exit();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer.Stop();
        }
    }
}