using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer _timer;
        private int _state = 0; // 0 = Verde, 1 = Amarelo, 2 = Vermelho
        private readonly int[] _durations = { 3000, 1000, 3000 }; // milissegundos por estado
        public Form1()
        {
            InitializeComponent();
            // Redesenha ao redimensionar
            Resize += (s, e) => Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int padding = 20;      // espaço nas bordas da janela
            int spacing = 20;      // espaço entre os círculos

            int availableWidth = ClientSize.Width - 2 * padding;
            int availableHeight = ClientSize.Height - 2 * padding;

            // calcula diâmetro apropriado para caber 3 círculos em linha
            int maxDiameterByHeight = Math.Max(10, availableHeight);
            int maxDiameterByWidth = Math.Max(10, (availableWidth - 2 * spacing) / 3);
            int diameter = Math.Min(maxDiameterByHeight, maxDiameterByWidth);

            // evita valores negativos/pequenos
            diameter = Math.Max(10, diameter);

            int totalWidth = 3 * diameter + 2 * spacing;
            int startX = (ClientSize.Width - totalWidth) / 2;
            int y = (ClientSize.Height - diameter) / 2;

            Color[] baseColors = { Color.Green, Color.Yellow, Color.Red };

            using (var pen = new Pen(Color.Black, 2))
            {
                for (int i = 0; i < 3; i++)
                {
                    var rect = new Rectangle(startX + i * (diameter + spacing), y, diameter, diameter);

                    Color fillColor;

                    // icône aceso/apagado: aceso usa a cor base, apagado usa versão mais escura/transparente
                    if (i == _state)
                        fillColor = baseColors[i];
                    else
                        fillColor = Color.Black;
                    using (var brush = new SolidBrush(fillColor))
                    {
                        g.FillEllipse(brush, rect);
                    }
                    g.DrawEllipse(pen, rect);
                }
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // garante que existe o container de componentes para que o Timer seja corretamente descartado
            if (components == null)
                components = new System.ComponentModel.Container();

            _timer = new System.Windows.Forms.Timer(components);
            _timer.Tick += Timer_Tick;
            _state = 0; // começa no verde
            _timer.Interval = _durations[_state];
            _timer.Start();

            Invalidate();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            _state = (_state + 1) % 3;
            _timer.Interval = _durations[_state];
            Invalidate();
        }

    }
}