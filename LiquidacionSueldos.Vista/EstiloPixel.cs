using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;

/// TODO ESTA CLASE ES PARA QUE LA INTERFAZ TENGA ESA FORMA

namespace LiquidacionSueldos.Vista
{
    // Estilo visual "pixel / bloques" reutilizable para todos los formularios
    public static class EstiloPixel
    {
        // Paleta de colores
        public static readonly Color Piedra = Color.FromArgb(112, 112, 112);
        public static readonly Color PiedraHover = Color.FromArgb(126, 136, 190);
        public static readonly Color PiedraApagada = Color.FromArgb(75, 75, 75);
        public static readonly Color BiselClaro = Color.FromArgb(170, 170, 170);
        public static readonly Color BiselOscuro = Color.FromArgb(55, 55, 55);
        public static readonly Color Texto = Color.FromArgb(224, 224, 224);
        public static readonly Color TextoHover = Color.FromArgb(255, 255, 160);
        public static readonly Color Sombra = Color.FromArgb(45, 45, 45);

        public static readonly Font Fuente = new("Consolas", 11F, FontStyle.Bold);

        private static Bitmap? _fondo;

        // Genera un mosaico de "bloques de tierra" de 6x6 pixeles con tonos al azar.
        // La semilla fija (7) hace que siempre salga el mismo dibujo.
        public static Bitmap FondoTierra()
        {
            if (_fondo != null) return _fondo;

            const int px = 6, celdas = 16;
            var bmp = new Bitmap(px * celdas, px * celdas);
            var rnd = new Random(7);
            Color[] tonos =
            {
                Color.FromArgb(134, 96, 67), Color.FromArgb(121, 85, 58),
                Color.FromArgb(150, 108, 74), Color.FromArgb(110, 78, 52),
                Color.FromArgb(99, 70, 47)
            };

            using var g = Graphics.FromImage(bmp);
            for (int x = 0; x < celdas; x++)
                for (int y = 0; y < celdas; y++)
                {
                    using var pincel = new SolidBrush(tonos[rnd.Next(tonos.Length)]);
                    g.FillRectangle(pincel, x * px, y * px, px, px);
                }

            return _fondo = bmp;
        }


        // Pone de fondo el paisaje de bloques desenfocado, estirado al tamaño del formulario
        public static void AplicarFondoPaisaje(Form form)
        {
            form.BackgroundImage = FondoPaisaje(form.ClientSize.Width, form.ClientSize.Height);
            form.BackgroundImageLayout = ImageLayout.Stretch;
        }

        // Dibuja un paisaje chico (1 pixel = 1 bloque) y lo agranda suavizado,
        // asi los bloques quedan borrosos como un fondo fuera de foco
        public static Bitmap FondoPaisaje(int ancho, int alto)
        {
            const int bw = 96, bh = 60;      // tamaño del paisaje en bloques
            const int nivelAgua = 41;        // fila donde esta la superficie del agua
            var rnd = new Random(11);        // semilla fija: siempre sale el mismo paisaje

            Color pasto = Color.FromArgb(95, 159, 53);
            Color tierra = Color.FromArgb(134, 96, 67);
            Color piedra = Color.FromArgb(118, 118, 118);
            Color arena = Color.FromArgb(219, 207, 163);
            Color agua = Color.FromArgb(63, 118, 228);
            Color tronco = Color.FromArgb(102, 81, 51);
            Color hojas = Color.FromArgb(60, 120, 40);
            Color lejano = Color.FromArgb(120, 150, 125);

            using var chico = new Bitmap(bw, bh);

            // 1. Cielo: azul arriba, celeste claro hacia el horizonte
            for (int y = 0; y < bh; y++)
            {
                float t = y / (float)bh;
                var cielo = Color.FromArgb((int)(110 + 90 * t), (int)(160 + 60 * t), 255);
                for (int x = 0; x < bw; x++)
                    chico.SetPixel(x, y, cielo);
            }

            // 2. Montañas lejanas (colores apagados por la distancia)
            for (int x = 0; x < bw; x++)
            {
                int cima = (int)(24 + 5 * Math.Sin(x / 7.0) + 3 * Math.Sin(x / 3.1 + 2));
                for (int y = cima; y < bh; y++)
                    chico.SetPixel(x, y, lejano);
            }

            // 3. Terreno cercano: la altura sube y baja con dos ondas (seno) y un poco de azar
            for (int x = 0; x < bw; x++)
            {
                int sup = (int)(35 + 6 * Math.Sin(x / 9.0) + 3 * Math.Sin(x / 4.3 + 1)) + rnd.Next(0, 2);
                bool costa = sup >= nivelAgua - 1;    // cerca del agua va arena en vez de pasto

                for (int y = sup; y < bh; y++)
                {
                    int prof = y - sup;
                    Color c = prof == 0 ? (costa ? arena : pasto)
                            : prof < 4 ? (costa ? arena : tierra)
                            : piedra;
                    chico.SetPixel(x, y, Variar(c, rnd));
                }

                // Agua: llena los pozos que quedan por debajo del nivel
                for (int y = nivelAgua; y < sup; y++)
                    chico.SetPixel(x, y, Variar(agua, rnd));

                // Arbol de vez en cuando (solo sobre pasto): tronco de 3 y copa de 3x3
                if (!costa && x > 1 && x < bw - 2 && rnd.NextDouble() < 0.08)
                {
                    for (int t = 1; t <= 3; t++)
                        chico.SetPixel(x, sup - t, tronco);
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = 4; dy <= 6; dy++)
                            chico.SetPixel(x + dx, sup - dy, Variar(hojas, rnd));
                }
            }

            // 4. Agrandar suavizado al tamaño del formulario (esto genera el desenfoque)
            var grande = new Bitmap(ancho, alto);
            using var g = Graphics.FromImage(grande);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using var atributos = new ImageAttributes();
            atributos.SetWrapMode(WrapMode.TileFlipXY);   // evita un borde oscuro en los costados

            g.DrawImage(chico, new Rectangle(0, 0, ancho, alto), 0, 0, bw, bh, GraphicsUnit.Pixel, atributos);
            return grande;
        }

        // Cambia apenas el brillo de un color para que los bloques no sean todos iguales
        private static Color Variar(Color c, Random rnd)
        {
            int d = rnd.Next(-12, 13);
            return Color.FromArgb(Math.Clamp(c.R + d, 0, 255),
                                  Math.Clamp(c.G + d, 0, 255),
                                  Math.Clamp(c.B + d, 0, 255));
        }

        // Aplica el estilo a un formulario completo y a todos sus controles
        public static void AplicarFormulario(Form form)
        {
            form.BackgroundImage = FondoTierra();
            form.BackgroundImageLayout = ImageLayout.Tile;
            form.Font = Fuente;

            // Doble buffer: evita el parpadeo al redibujar (la propiedad es protegida, por eso se usa reflection)
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                           ?.SetValue(form, true);

            AplicarControles(form);
        }

        // Recorre los controles (y los de adentro de paneles/grupos) y les aplica el estilo segun su tipo
        private static void AplicarControles(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                switch (c)
                {
                    case Button b:
                        AplicarBoton(b);
                        break;
                    case Label l:
                        l.BackColor = Color.Transparent;
                        l.ForeColor = Texto;
                        break;
                    case TextBox t:
                        t.BackColor = Color.Black;
                        t.ForeColor = Color.White;
                        t.BorderStyle = BorderStyle.FixedSingle;
                        break;
                    case ComboBox cb:
                        cb.BackColor = Color.Black;
                        cb.ForeColor = Color.White;
                        cb.FlatStyle = FlatStyle.Flat;
                        break;
                    case NumericUpDown n:
                        n.BackColor = Color.Black;
                        n.ForeColor = Color.White;
                        n.BorderStyle = BorderStyle.FixedSingle;
                        break;
                    case DataGridView dgv:
                        AplicarGrilla(dgv);
                        break;
                }

                if (c.HasChildren)
                    AplicarControles(c);
            }
        }

        // Boton tipo "bloque de piedra": borde negro, bisel claro arriba-izquierda y oscuro abajo-derecha
        public static void AplicarBoton(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = Fuente;
            b.Cursor = Cursors.Hand;
            b.MouseEnter += (s, e) => b.Invalidate();
            b.MouseLeave += (s, e) => b.Invalidate();
            b.Paint += DibujarBoton;
        }

        // Dibuja el boton a mano, encima del dibujo normal de Windows
        private static void DibujarBoton(object? sender, PaintEventArgs e)
        {
            var b = (Button)sender!;
            var g = e.Graphics;
            int w = b.Width, h = b.Height;
            bool hover = b.Enabled && b.ClientRectangle.Contains(b.PointToClient(Cursor.Position));

            // Borde negro exterior
            g.Clear(Color.Black);

            // Relleno de piedra
            var relleno = !b.Enabled ? PiedraApagada : hover ? PiedraHover : Piedra;
            using (var pincel = new SolidBrush(relleno))
                g.FillRectangle(pincel, 2, 2, w - 4, h - 4);

            // Bisel (2 pixeles)
            using (var claro = new SolidBrush(BiselClaro))
            using (var oscuro = new SolidBrush(BiselOscuro))
            {
                g.FillRectangle(claro, 2, 2, w - 4, 2);
                g.FillRectangle(claro, 2, 2, 2, h - 4);
                g.FillRectangle(oscuro, 2, h - 4, w - 4, 2);
                g.FillRectangle(oscuro, w - 4, 2, 2, h - 4);
            }

            // Texto con sombra corrida 2 pixeles
            var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
            var rect = new Rectangle(0, 0, w, h);
            TextRenderer.DrawText(g, b.Text, b.Font, new Rectangle(2, 2, w, h), Sombra, flags);
            TextRenderer.DrawText(g, b.Text, b.Font, rect,
                                  !b.Enabled ? Color.Gray : hover ? TextoHover : Texto, flags);
        }

        // Titulo grande con sombra (el texto se guarda en Tag y se dibuja a mano)
        public static void AplicarTitulo(Label l, Color color)
        {
            l.BackColor = Color.Transparent;
            l.Tag = l.Text;
            l.Text = string.Empty;

            l.Paint += (s, e) =>
            {
                string texto = l.Tag?.ToString() ?? string.Empty;
                int d = Math.Max(2, (int)(l.Font.Size / 8));
                var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak;
                var r = l.ClientRectangle;

                TextRenderer.DrawText(e.Graphics, texto, l.Font, new Rectangle(r.X + d, r.Y + d, r.Width, r.Height), Sombra, flags);
                TextRenderer.DrawText(e.Graphics, texto, l.Font, r, color, flags);
            };
        }

        // Grilla oscura tipo "inventario"
        public static void AplicarGrilla(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.FromArgb(40, 40, 40);
            dgv.GridColor = Color.Black;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.RowHeadersVisible = false;
            dgv.Font = Fuente;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Piedra;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Piedra;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgv.DefaultCellStyle.BackColor = Color.FromArgb(70, 70, 70);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = PiedraHover;
            dgv.DefaultCellStyle.SelectionForeColor = TextoHover;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
        }
    }
}