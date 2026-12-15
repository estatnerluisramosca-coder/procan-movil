using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PROCAN.Visor
{
    public sealed class MainForm : Form
    {
        private static readonly Color Ink = Color.FromArgb(36, 33, 31);
        private static readonly Color Cream = Color.FromArgb(247, 241, 231);
        private static readonly Color Paper = Color.FromArgb(255, 252, 246);
        private static readonly Color Terracotta = Color.FromArgb(185, 80, 53);
        private static readonly Color Turquoise = Color.FromArgb(8, 127, 131);
        private static readonly Color Sun = Color.FromArgb(242, 181, 68);
        private static readonly Color Berry = Color.FromArgb(190, 63, 116);
        private static readonly Color Muted = Color.FromArgb(111, 105, 97);

        private readonly List<Product> products = new List<Product>();
        private readonly List<Sale> sales = new List<Sale>();
        private readonly FlowLayoutPanel content = new FlowLayoutPanel();
        private readonly PictureBox brandImage = new PictureBox();
        private readonly List<Button> navButtons = new List<Button>();
        private TableLayoutPanel nav;
        private string activePage = "Inicio";
        private string businessType = "";
        private Product selectedProduct;
        private decimal quantity = 1m;
        private TextBox quantityBox;
        private ComboBox saleUnitPicker;
        private TextBox saleCustomUnitBox;
        private TextBox salePriceBox;

        public MainForm()
        {
            Text = "PROCAN | Vista previa de la interfaz";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = true;
            ClientSize = new Size(480, 850);
            BackColor = Cream;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            DoubleBuffered = true;

            BuildFrame();
            ShowQuestionnaire();
        }

        private void BuildFrame()
        {
            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill; root.Margin = new Padding(0); root.Padding = new Padding(0);
            root.ColumnCount = 1; root.RowCount = 3; root.BackColor = Cream;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));

            Panel header = new Panel();
            header.Dock = DockStyle.Fill; header.Margin = new Padding(0);
            header.BackColor = Ink;
            string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "llama_procan.png");
            if (File.Exists(logoPath))
            {
                try
                {
                    using (Image sourceLogo = Image.FromFile(logoPath))
                        brandImage.Image = new Bitmap(sourceLogo);
                }
                catch (ArgumentException)
                {
                    // If the optional logo is unreadable, keep the interface usable without it.
                    brandImage.Image = null;
                }
                catch (OutOfMemoryException)
                {
                    // GDI+ also uses this exception for an invalid or truncated image file.
                    brandImage.Image = null;
                }
            }

            if (brandImage.Image != null)
            {
                brandImage.SizeMode = PictureBoxSizeMode.Zoom;
                brandImage.Size = new Size(66, 78);
                brandImage.Location = new Point(ClientSize.Width - 82, 4);
                brandImage.BackColor = Ink;
                header.Controls.Add(brandImage);
            }

            Label brand = MakeLabel("PROCAN", 19, Color.White, true);
            brand.Location = new Point(20, 15); brand.Size = new Size(250, 30);
            header.Controls.Add(brand);
            Label place = MakeLabel("LA CANCHA  ·  COCHABAMBA", 9, Color.FromArgb(246, 221, 181), true);
            place.Location = new Point(21, 48); place.Size = new Size(260, 20);
            header.Controls.Add(place);
            WeaveStrip headerWeave = new WeaveStrip();
            headerWeave.Dock = DockStyle.Bottom; headerWeave.Height = 8;
            header.Controls.Add(headerWeave);

            content.Dock = DockStyle.Fill;
            content.Margin = new Padding(0);
            content.AutoScroll = true;
            content.WrapContents = false;
            content.FlowDirection = FlowDirection.TopDown;
            content.Padding = new Padding(16, 14, 16, 18);
            content.BackColor = Cream;
            content.Resize += delegate { ResizePageCards(); };

            nav = new TableLayoutPanel();
            nav.Dock = DockStyle.Fill; nav.Margin = new Padding(0); nav.BackColor = Paper;
            nav.ColumnCount = 4; nav.RowCount = 1; nav.Padding = new Padding(5, 5, 5, 3);
            nav.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            for (int i = 0; i < 4; i++) nav.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            nav.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            nav.Controls.Add(NavButton("⌂\nInicio", ShowHome), 0, 0);
            nav.Controls.Add(NavButton("▦\nProductos", ShowProducts), 1, 0);
            nav.Controls.Add(NavButton("＋\nVender", ShowSale), 2, 0);
            nav.Controls.Add(NavButton("≡\nHistorial", ShowHistory), 3, 0);
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(content, 0, 1);
            root.Controls.Add(nav, 0, 2);
            Controls.Add(root);
        }

        private Button NavButton(string text, Action action)
        {
            string label = text.Split('\n')[1];
            Button button = new Button();
            button.Text = text; button.Name = "nav_" + label; button.Dock = DockStyle.Fill;
            button.FlatStyle = FlatStyle.Flat; button.FlatAppearance.BorderSize = 0;
            button.BackColor = Paper; button.ForeColor = Muted;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand; button.TextAlign = ContentAlignment.MiddleCenter;
            button.Margin = new Padding(2);
            button.Click += delegate { action(); };
            button.MouseEnter += delegate { button.ForeColor = Turquoise; };
            button.MouseLeave += delegate { button.ForeColor = activePage == label ? Turquoise : Muted; };
            navButtons.Add(button);
            return button;
        }

        private int AvailableWidth { get { return Math.Max(370, content.ClientSize.Width - content.Padding.Horizontal - 4); } }

        private void BeginPage(string title, string subtitle)
        {
            activePage = title == "Registrar venta" ? "Vender" : title;
            foreach (Button button in navButtons) button.ForeColor = button.Name == "nav_" + activePage ? Turquoise : Muted;
            content.SuspendLayout(); content.Controls.Clear();
            AddBlock(new WeaveStrip(), 11);
            AddGap(12);
            AddBlock(MakeLabel(title, 23, Ink, true), 35);
            AddBlock(MakeLabel(subtitle, 11, Muted), 28);
        }

        private void EndPage() { content.ResumeLayout(true); }

        private void AddBlock(Control control) { AddBlock(control, -1); }
        private void AddBlock(Control control, int height)
        {
            control.Width = AvailableWidth;
            if (height > 0) control.Height = height;
            control.Margin = new Padding(0, 0, 0, 9);
            content.Controls.Add(control);
        }
        private void AddGap(int height) { Panel gap = new Panel(); gap.BackColor = Color.Transparent; AddBlock(gap, height); }
        private void ResizePageCards() { foreach (Control control in content.Controls) control.Width = AvailableWidth; }

        private void ShowQuestionnaire()
        {
            nav.Visible = false;
            activePage = "";
            content.SuspendLayout(); content.Controls.Clear();
            AddBlock(new WeaveStrip(), 12);
            AddGap(18);
            AddBlock(MakeLabel("¡Bienvenida, caserita!", 24, Ink, true), 40);
            AddBlock(MakeLabel("Cuéntanos qué vendes para preparar tu espacio de trabajo.", 11, Muted), 42);
            AddGap(4);
            AddBlock(BusinessOption("🥬", "Verduras", "Kilo · libra · arroba · cuartilla", Turquoise, "Verduras"), 78);
            AddBlock(BusinessOption("🍎", "Frutas", "Kilo · libra · arroba · caja · canastilla", Terracotta, "Frutas"), 78);
            AddBlock(BusinessOption("🧵", "Ropa y telas", "Unidad · par · cuarta · docena", Berry, "Ropa"), 78);
            AddBlock(BusinessOption("🔌", "Electrodomésticos", "Unidad · par · juego · caja", Sun, "Electrodomésticos"), 78);
            AddBlock(BusinessOption("🛍", "Otro comercio", "Puedes escribir tus propias medidas", Color.FromArgb(53, 78, 155), "Otro"), 78);
            AddGap(5);
            AddBlock(MakeLabel("Las medidas se pueden personalizar para cada producto.", 9, Muted), 28);
            content.ResumeLayout(true);
        }

        private Control BusinessOption(string symbol, string title, string description, Color accent, string category)
        {
            RoundedCard card = new RoundedCard(); card.Width = AvailableWidth; card.Height = 78; card.BackColor = Paper; card.Accent = accent;
            Label icon = MakeLabel(symbol, 23, accent, true); icon.Location = new Point(15, 12); icon.Size = new Size(48, 51);
            Label heading = MakeLabel(title, 12, Ink, true); heading.Location = new Point(70, 9); heading.Size = new Size(card.Width - 88, 27);
            Label details = MakeLabel(description, 9, Muted); details.Location = new Point(70, 36); details.Size = new Size(card.Width - 88, 26);
            card.Controls.Add(icon); card.Controls.Add(heading); card.Controls.Add(details);
            EventHandler choose = delegate { businessType = category; nav.Visible = true; ShowHome(); };
            card.Click += choose; icon.Click += choose; heading.Click += choose; details.Click += choose;
            card.Cursor = Cursors.Hand; icon.Cursor = Cursors.Hand; heading.Cursor = Cursors.Hand; details.Cursor = Cursors.Hand;
            return card;
        }

        private string CategorySummary()
        {
            if (businessType == "Verduras") return "Verduras · agrega tus productos y elige cómo los vendes.";
            if (businessType == "Frutas") return "Frutas · agrega tus productos y elige cómo los vendes.";
            if (businessType == "Ropa") return "Ropa y telas · unidad, par, cuarta o docena.";
            if (businessType == "Electrodomésticos") return "Electrodomésticos · registra artículos y existencias.";
            return "Otro comercio · configura las medidas de tus productos.";
        }

        private bool UsesFractionalQuantities { get { return businessType == "Verduras" || businessType == "Frutas"; } }
        private bool ChooseSaleUnitAtSale { get { return businessType == "Ropa" || businessType == "Electrodomésticos"; } }

        private string[] UnitOptions()
        {
            if (businessType == "Verduras") return new[] { "Kilo", "Libra", "Arroba", "Cuartilla", "Quintal", "Saco", "Unidad", "Personalizada" };
            if (businessType == "Frutas") return new[] { "Kilo", "Libra", "Arroba", "Caja", "Canastilla", "Unidad", "Personalizada" };
            if (businessType == "Ropa") return new[] { "Unidad", "Par", "Cuarta", "Media docena", "Docena", "Personalizada" };
            if (businessType == "Electrodomésticos") return new[] { "Unidad", "Par", "Juego", "Caja", "Personalizada" };
            return new[] { "Unidad", "Par", "Paquete", "Docena", "Personalizada" };
        }

        private void ShowHome()
        {
            BeginPage("Inicio", CategorySummary());
            GradientCard hero = new GradientCard();
            hero.Size = new Size(AvailableWidth, 180); hero.StartColor = Color.FromArgb(38, 35, 43); hero.EndColor = Color.FromArgb(111, 54, 48);
            Panel textArea = new Panel(); textArea.Location = new Point(12, 12); textArea.Size = new Size(hero.Width - 145, 135); textArea.BackColor = Color.FromArgb(38, 35, 43); hero.Controls.Add(textArea);
            Label intro = MakeLabel("TU NEGOCIO,\nBIEN ORGANIZADO", 18, Color.White, true);
            intro.BackColor = textArea.BackColor; intro.Location = new Point(9, 12); intro.Size = new Size(textArea.Width - 18, 60); textArea.Controls.Add(intro);
            string categoryHint = businessType == "Verduras" ? "Kilo · libra · arroba · cuartilla" :
                businessType == "Frutas" ? "Kilo · libra · caja · canastilla" :
                businessType == "Ropa" ? "Unidad · par · cuarta · docena" :
                businessType == "Electrodomésticos" ? "Unidades · pares · juegos" : "Medidas de venta a tu manera";
            Label welcome = MakeLabel(categoryHint, 10, Color.FromArgb(255, 238, 204));
            welcome.BackColor = textArea.BackColor; welcome.Location = new Point(10, 78); welcome.Size = new Size(textArea.Width - 18, 42); textArea.Controls.Add(welcome);
            if (brandImage.Image != null)
            {
                PictureBox mascot = new PictureBox(); mascot.Image = brandImage.Image; mascot.SizeMode = PictureBoxSizeMode.Zoom;
                mascot.Size = new Size(113, 151); mascot.Location = new Point(hero.Width - 125, 8); mascot.BackColor = Color.Transparent; hero.Controls.Add(mascot);
            }
            WeaveStrip heroWeave = new WeaveStrip(); heroWeave.Dock = DockStyle.Bottom; heroWeave.Height = 10; hero.Controls.Add(heroWeave);
            AddBlock(hero, 180);

            TableLayoutPanel metrics = new TableLayoutPanel();
            metrics.Height = 166; metrics.Width = AvailableWidth; metrics.ColumnCount = 2; metrics.RowCount = 2; metrics.BackColor = Color.Transparent; metrics.Margin = new Padding(0, 0, 0, 9);
            metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 50)); metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            List<Sale> today = sales.Where(x => x.When.Date == DateTime.Today).ToList();
            metrics.Controls.Add(StatCard("PRODUCTOS", products.Count.ToString(), Terracotta, 19), 0, 0);
            metrics.Controls.Add(StatCard("EXISTENCIAS", FormatQuantity(products.Sum(x => x.Stock)), Turquoise, 19), 1, 0);
            metrics.Controls.Add(StatCard("VENTAS HOY", today.Count.ToString(), Berry, 19), 0, 1);
            metrics.Controls.Add(StatCard("INGRESO HOY", Money(today.Sum(x => x.Total)), Sun, 12), 1, 1);
            AddBlock(metrics, 166);

            AddBlock(MakeLabel("Acciones rápidas", 17, Ink, true), 30);
            TableLayoutPanel actions = new TableLayoutPanel();
            actions.Height = 54; actions.Width = AvailableWidth; actions.ColumnCount = 2; actions.RowCount = 1; actions.BackColor = Color.Transparent; actions.Margin = new Padding(0, 0, 0, 8);
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            actions.Controls.Add(ActionButton("＋  Agregar producto", Turquoise, ShowProducts), 0, 0);
            actions.Controls.Add(ActionButton("↗  Registrar venta", Terracotta, ShowSale), 1, 0);
            AddBlock(actions, 54);

            AddBlock(MakeLabel("Últimos movimientos", 17, Ink, true), 30);
            RoundedCard recent = new RoundedCard(); recent.Size = new Size(AvailableWidth, 98); recent.BackColor = Paper; recent.Accent = Turquoise;
            string recentText = products.Count == 0
                ? "Tu inventario está vacío. Agrega los productos que vendes."
                : "Todavía no hay ventas. Prueba la sección Vender para comenzar.";
            if (sales.Count > 0)
            {
                IEnumerable<string> lines = sales.Take(3).Select(x => string.Format("•  {0}  ·  {1} {2}  ·  {3}", x.ProductName, FormatQuantity(x.Quantity), x.Unit, Money(x.Total)));
                recentText = string.Join("\n", lines.ToArray());
            }
            Label recentLabel = MakeLabel(recentText, 10, Muted); recentLabel.Location = new Point(18, 16); recentLabel.Size = new Size(recent.Width - 36, 66); recent.Controls.Add(recentLabel);
            AddBlock(recent, 98);
            AddBlock(MakeLabel("Inspirado en los colores y tejidos de nuestra tierra", 9, Muted), 23);
            EndPage();
        }

        private Control StatCard(string title, string value, Color accent, float valueSize)
        {
            RoundedCard card = new RoundedCard(); card.Dock = DockStyle.Fill; card.Margin = new Padding(4); card.BackColor = Paper; card.Accent = accent;
            Label titleLabel = MakeLabel(title, 8, Muted, true); titleLabel.Location = new Point(13, 12); titleLabel.Size = new Size(card.Width - 24, 18); titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Label valueLabel = MakeLabel(value, valueSize, Ink, true); valueLabel.Location = new Point(13, 34); valueLabel.Size = new Size(card.Width - 24, 32); valueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Controls.Add(titleLabel); card.Controls.Add(valueLabel); return card;
        }

        private void ShowProducts()
        {
            BeginPage("Productos", "Tu inventario, fácil de revisar.");
            TextBox search = new TextBox(); search.Font = new Font("Segoe UI", 11); search.BorderStyle = BorderStyle.FixedSingle;
            AddBlock(MakeLabel("Buscar un producto", 10, Ink, true), 24);
            AddBlock(search, 36);
            AddBlock(ActionButton("＋  Agregar producto", Turquoise, AddProduct), 52);
            FlowLayoutPanel listHost = new FlowLayoutPanel(); listHost.Width = AvailableWidth; listHost.AutoSize = true; listHost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            listHost.FlowDirection = FlowDirection.TopDown; listHost.WrapContents = false; listHost.BackColor = Color.Transparent; listHost.Margin = new Padding(0);
            Action<string> renderList = delegate(string filter)
            {
                listHost.Controls.Clear();
                List<Product> matches = products.Where(x => x.Name.IndexOf(filter ?? "", StringComparison.CurrentCultureIgnoreCase) >= 0).ToList();
                if (matches.Count == 0) listHost.Controls.Add(InfoCard(products.Count == 0 ? "Aún no hay productos. Agrega el primero." : "No encontramos ese producto.", 76));
                foreach (Product product in matches) listHost.Controls.Add(ProductCard(product));
            };
            search.TextChanged += delegate { renderList(search.Text); };
            renderList(""); AddBlock(listHost); EndPage();
        }

        private Control ProductCard(Product product)
        {
            RoundedCard card = new RoundedCard(); card.Size = new Size(AvailableWidth, 84); card.BackColor = Paper; card.Accent = product.Stock == 0 ? Terracotta : Turquoise;
            Label name = MakeLabel(product.Name, 13, Ink, true); name.Location = new Point(17, 10); name.Size = new Size(card.Width - 135, 24);
            string stockText = product.Stock == 0 ? "AGOTADO" : "Existencias: " + FormatQuantity(product.Stock);
            Label stock = MakeLabel(stockText, 10, product.Stock == 0 ? Terracotta : Turquoise, true); stock.Location = new Point(17, 42); stock.Size = new Size(card.Width - 130, 22);
            if (!ChooseSaleUnitAtSale)
            {
                stock.Text = stockText + " " + product.Unit;
                Label price = MakeLabel(Money(product.Price) + " / " + product.Unit, 10, Muted); price.Location = new Point(17, 63); price.Size = new Size(card.Width - 130, 18); card.Controls.Add(price);
            }
            Button edit = SmallButton("Editar", Color.FromArgb(238, 229, 215), Ink, delegate { EditProduct(product); });
            edit.Size = new Size(82, 37); edit.Location = new Point(card.Width - 98, 23); edit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            card.Controls.Add(name); card.Controls.Add(stock); card.Controls.Add(edit); return card;
        }

        private void ShowSale()
        {
            BeginPage("Registrar venta", "Elige el producto, cuenta y confirma.");
            saleUnitPicker = null; saleCustomUnitBox = null; salePriceBox = null;
            RoundedCard productCard = new RoundedCard(); productCard.Width = AvailableWidth; productCard.Height = 125; productCard.BackColor = Paper; productCard.Accent = Turquoise;
            AddCaption(productCard, "1  ·  ¿Qué producto vendiste?", 15, 11);
            ComboBox picker = new ComboBox(); picker.DropDownStyle = ComboBoxStyle.DropDownList; picker.Font = new Font("Segoe UI", 11);
            picker.Location = new Point(18, 42); picker.Width = productCard.Width - 36; picker.Height = 34; picker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            picker.Items.AddRange(products.Cast<object>().ToArray());
            picker.SelectedIndexChanged += delegate { selectedProduct = picker.SelectedItem as Product; quantity = 1m; if (quantityBox != null) quantityBox.Text = "1"; UpdateSaleLabels(); };
            productCard.Controls.Add(picker);
            Label priceStock = MakeLabel("Elige un producto para ver sus existencias.", 10, Muted); priceStock.Name = "priceStock";
            priceStock.Location = new Point(18, 84); priceStock.Size = new Size(productCard.Width - 34, 30); priceStock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; productCard.Controls.Add(priceStock);
            AddBlock(productCard, 125);

            if (ChooseSaleUnitAtSale)
            {
                RoundedCard saleSetup = new RoundedCard(); saleSetup.Width = AvailableWidth; saleSetup.Height = 173; saleSetup.BackColor = Paper; saleSetup.Accent = Berry;
                AddCaption(saleSetup, "2  ·  ¿Cómo lo vendes?", 15, 10);
                saleUnitPicker = new ComboBox(); saleUnitPicker.DropDownStyle = ComboBoxStyle.DropDownList; saleUnitPicker.Font = new Font("Segoe UI", 11);
                saleUnitPicker.Items.AddRange(UnitOptions().Cast<object>().ToArray()); saleUnitPicker.Location = new Point(18, 41); saleUnitPicker.Size = new Size(saleSetup.Width - 36, 32); saleUnitPicker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                saleSetup.Controls.Add(saleUnitPicker);
                saleCustomUnitBox = new TextBox(); saleCustomUnitBox.Text = "Escribe otra medida"; saleCustomUnitBox.ForeColor = Muted; saleCustomUnitBox.Font = new Font("Segoe UI", 10);
                saleCustomUnitBox.Location = new Point(18, 79); saleCustomUnitBox.Size = new Size(saleSetup.Width - 36, 29); saleCustomUnitBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; saleCustomUnitBox.Visible = false;
                saleCustomUnitBox.Enter += delegate { if (saleCustomUnitBox.Text == "Escribe otra medida") { saleCustomUnitBox.Text = ""; saleCustomUnitBox.ForeColor = Ink; } };
                saleCustomUnitBox.Leave += delegate { if (string.IsNullOrWhiteSpace(saleCustomUnitBox.Text)) { saleCustomUnitBox.Text = "Escribe otra medida"; saleCustomUnitBox.ForeColor = Muted; } };
                saleSetup.Controls.Add(saleCustomUnitBox);
                Label priceCaption = MakeLabel("Precio por esta medida (Bs)", 9, Ink, true); priceCaption.Name = "salePriceCaption"; priceCaption.Location = new Point(18, 78); priceCaption.Size = new Size(saleSetup.Width - 36, 20); saleSetup.Controls.Add(priceCaption);
                salePriceBox = new TextBox(); salePriceBox.Font = new Font("Segoe UI", 11); salePriceBox.BorderStyle = BorderStyle.FixedSingle; salePriceBox.Location = new Point(18, 101); salePriceBox.Size = new Size(saleSetup.Width - 36, 31); salePriceBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                salePriceBox.TextChanged += delegate { UpdateSaleTotalOnly(); }; saleSetup.Controls.Add(salePriceBox);
                saleUnitPicker.SelectedIndexChanged += delegate { UpdateSaleUnitControls(saleSetup, priceCaption); UpdateSaleLabels(); };
                if (saleUnitPicker.Items.Count > 0) saleUnitPicker.SelectedIndex = 0;
                AddBlock(saleSetup, 173);
            }
            else AddGap(2);

            RoundedCard quantityCard = new RoundedCard(); quantityCard.Width = AvailableWidth; quantityCard.Height = 128; quantityCard.BackColor = Paper; quantityCard.Accent = Berry;
            AddCaption(quantityCard, ChooseSaleUnitAtSale ? "3  ·  ¿Qué cantidad vas a vender?" : "2  ·  ¿Qué cantidad vas a vender?", 15, 13);
            Button minus = SmallButton("−", Color.FromArgb(238, 229, 215), Ink, delegate { quantity = Math.Max(UsesFractionalQuantities ? .5m : 1m, quantity - (UsesFractionalQuantities ? .5m : 1m)); UpdateSaleLabels(); });
            minus.Font = new Font("Segoe UI", 20, FontStyle.Bold); minus.Size = new Size(62, 52); minus.Location = new Point(21, 56);
            quantityBox = new TextBox(); quantityBox.Text = "1"; quantityBox.TextAlign = HorizontalAlignment.Center; quantityBox.Font = new Font("Segoe UI", 18, FontStyle.Bold); quantityBox.Location = new Point(95, 62); quantityBox.Size = new Size(quantityCard.Width - 190, 40); quantityBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            quantityBox.TextChanged += delegate { decimal parsed; if (decimal.TryParse(quantityBox.Text, out parsed) && parsed > 0) { quantity = parsed; UpdateSaleTotalOnly(); } };
            Button plus = SmallButton("＋", Turquoise, Color.White, delegate { quantity += UsesFractionalQuantities ? .5m : 1m; UpdateSaleLabels(); });
            plus.Font = new Font("Segoe UI", 18, FontStyle.Bold); plus.Size = new Size(62, 52); plus.Location = new Point(quantityCard.Width - 83, 56); plus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            quantityCard.Controls.Add(minus); quantityCard.Controls.Add(quantityBox); quantityCard.Controls.Add(plus); AddBlock(quantityCard, 128);

            RoundedCard totalCard = new RoundedCard(); totalCard.Width = AvailableWidth; totalCard.Height = 99; totalCard.BackColor = Color.FromArgb(246, 222, 164); totalCard.Accent = Sun;
            AddCaption(totalCard, "TOTAL DE LA VENTA", 14, 11, Muted);
            Label total = MakeLabel("Bs 0,00", 25, Ink, true); total.Name = "total"; total.Location = new Point(18, 39); total.Size = new Size(totalCard.Width - 36, 42); totalCard.Controls.Add(total);
            AddBlock(totalCard, 99);
            AddBlock(ActionButton("Confirmar venta", Terracotta, ConfirmSale), 54);
            AddBlock(MakeLabel(ChooseSaleUnitAtSale ? "La medida y el precio se eligen para cada venta." : "Se usa la medida y el precio registrados con el producto.", 9, Muted), 25);
            if (products.Count > 0) picker.SelectedIndex = 0;
            EndPage();
        }

        private void UpdateSaleUnitControls(Control card, Label priceCaption)
        {
            bool custom = saleUnitPicker != null && saleUnitPicker.SelectedItem != null && saleUnitPicker.SelectedItem.ToString() == "Personalizada";
            if (saleCustomUnitBox != null) saleCustomUnitBox.Visible = custom;
            if (custom)
            {
                priceCaption.Location = new Point(18, 112);
                salePriceBox.Location = new Point(18, 135);
            }
            else
            {
                priceCaption.Location = new Point(18, 78);
                salePriceBox.Location = new Point(18, 101);
            }
        }

        private void UpdateSaleLabels()
        {
            Label priceStock = FindByName(content, "priceStock") as Label;
            Label total = FindByName(content, "total") as Label;
            if (quantityBox != null && quantityBox.Text != FormatQuantity(quantity)) quantityBox.Text = FormatQuantity(quantity);
            if (selectedProduct == null)
            {
                if (priceStock != null) priceStock.Text = "Agrega un producto en Inventario.";
                if (total != null) total.Text = Money(0);
                return;
            }
            if (priceStock != null)
                priceStock.Text = ChooseSaleUnitAtSale
                    ? "Existencias registradas: " + FormatQuantity(selectedProduct.Stock)
                    : string.Format("{0} / {1}   ·   Existencias: {2} {1}", Money(selectedProduct.Price), selectedProduct.Unit, FormatQuantity(selectedProduct.Stock));
            UpdateSaleTotalOnly();
        }

        private void UpdateSaleTotalOnly()
        {
            Label total = FindByName(content, "total") as Label;
            decimal price = selectedProduct == null ? 0 : selectedProduct.Price;
            if (ChooseSaleUnitAtSale && salePriceBox != null && !decimal.TryParse(salePriceBox.Text, out price)) price = 0;
            if (total != null) total.Text = Money(price * quantity);
        }

        private string SelectedSaleUnit()
        {
            if (!ChooseSaleUnitAtSale) return selectedProduct == null ? "" : selectedProduct.Unit;
            if (saleUnitPicker == null || saleUnitPicker.SelectedItem == null) return "";
            if (saleUnitPicker.SelectedItem.ToString() == "Personalizada")
                return saleCustomUnitBox == null || saleCustomUnitBox.Text == "Escribe otra medida" ? "" : saleCustomUnitBox.Text.Trim();
            return saleUnitPicker.SelectedItem.ToString();
        }

        private decimal StockFactor(string unit)
        {
            if (!ChooseSaleUnitAtSale) return 1m;
            if (unit == "Par") return 2m;
            if (unit == "Cuarta") return 3m;
            if (unit == "Media docena") return 6m;
            if (unit == "Docena") return 12m;
            return 1m;
        }

        private void ConfirmSale()
        {
            if (selectedProduct == null) { NoticeDialog.Show(this, "Agrega un producto antes de registrar una venta.", "Elige un producto", false, Turquoise); return; }
            string saleUnit = SelectedSaleUnit();
            if (string.IsNullOrWhiteSpace(saleUnit)) { NoticeDialog.Show(this, "Elige una medida de venta o escribe una medida personalizada.", "Elige la medida", false, Terracotta); return; }
            decimal enteredQuantity;
            if (!decimal.TryParse(quantityBox.Text, out enteredQuantity) || enteredQuantity <= 0 || (!UsesFractionalQuantities && enteredQuantity != decimal.Truncate(enteredQuantity)))
            { NoticeDialog.Show(this, UsesFractionalQuantities ? "Escribe una cantidad válida, por ejemplo 1,5." : "Escribe una cantidad entera, por ejemplo 2.", "Revisa la cantidad", false, Terracotta); return; }
            quantity = enteredQuantity;
            if (selectedProduct.Stock == 0) { NoticeDialog.Show(this, "Este producto está agotado.", "Sin existencias", false, Terracotta); return; }
            decimal salePrice = selectedProduct.Price;
            if (ChooseSaleUnitAtSale && (!decimal.TryParse(salePriceBox.Text, out salePrice) || salePrice <= 0 || salePrice != decimal.Round(salePrice, 2)))
            { NoticeDialog.Show(this, "Escribe un precio válido para esta medida, por ejemplo 5,50.", "Revisa el precio", false, Terracotta); return; }
            decimal stockUsed = quantity * StockFactor(saleUnit);
            if (stockUsed > selectedProduct.Stock) { NoticeDialog.Show(this, "La cantidad supera las existencias registradas.", "No alcanza el stock", false, Terracotta); return; }
            decimal total = salePrice * quantity;
            string message = string.Format("{0} {1} de {2}\nTotal de la venta: {3}", FormatQuantity(quantity), saleUnit, selectedProduct.Name, Money(total));
            if (NoticeDialog.Show(this, message, "Confirmar venta", true, Terracotta) != DialogResult.Yes) return;
            sales.Insert(0, new Sale(selectedProduct.Name, saleUnit, quantity, salePrice, DateTime.Now));
            selectedProduct.Stock -= stockUsed;
            NoticeDialog.Show(this, "La venta se registró y las existencias se actualizaron en esta vista previa.", "¡Venta registrada!", false, Turquoise);
            ShowSale();
        }

        private void ShowHistory()
        {
            BeginPage("Historial", "Revisa ventas por producto o por fecha.");
            TextBox search = new TextBox(); search.Font = new Font("Segoe UI", 11); search.BorderStyle = BorderStyle.FixedSingle;
            AddBlock(search, 36);
            CheckBox filterToggle = new CheckBox(); filterToggle.Text = "Filtrar por fechas"; filterToggle.AutoSize = true;
            filterToggle.Font = new Font("Segoe UI", 10, FontStyle.Bold); filterToggle.ForeColor = Ink; filterToggle.Height = 28; AddBlock(filterToggle, 30);
            TableLayoutPanel range = new TableLayoutPanel(); range.Width = AvailableWidth; range.Height = 58; range.ColumnCount = 2; range.RowCount = 1; range.BackColor = Color.Transparent; range.Visible = false;
            range.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); range.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            DateTimePicker from = new DateTimePicker(); from.Format = DateTimePickerFormat.Custom; from.CustomFormat = "Desde · dd/MM/yyyy"; from.Value = DateTime.Today.AddDays(-30); from.Width = AvailableWidth / 2 - 8; from.Font = new Font("Segoe UI", 9);
            DateTimePicker to = new DateTimePicker(); to.Format = DateTimePickerFormat.Custom; to.CustomFormat = "Hasta · dd/MM/yyyy"; to.Value = DateTime.Today; to.Width = AvailableWidth / 2 - 8; to.Font = new Font("Segoe UI", 9);
            range.Controls.Add(from, 0, 0); range.Controls.Add(to, 1, 0); AddBlock(range, 58);
            RoundedCard summary = new RoundedCard(); summary.Width = AvailableWidth; summary.Height = 66; summary.BackColor = Color.FromArgb(246, 222, 164); summary.Accent = Sun;
            Label summaryLabel = MakeLabel("", 10, Ink, true); summaryLabel.Name = "summary"; summaryLabel.Location = new Point(14, 11); summaryLabel.Size = new Size(summary.Width - 28, 44); summary.Controls.Add(summaryLabel); AddBlock(summary, 66);
            FlowLayoutPanel rows = new FlowLayoutPanel(); rows.Width = AvailableWidth; rows.AutoSize = true; rows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            rows.FlowDirection = FlowDirection.TopDown; rows.WrapContents = false; rows.BackColor = Color.Transparent; rows.Margin = new Padding(0);
            Action renderRows = delegate
            {
                rows.Controls.Clear();
                IEnumerable<Sale> result = sales.Where(x => x.ProductName.IndexOf(search.Text ?? "", StringComparison.CurrentCultureIgnoreCase) >= 0);
                if (filterToggle.Checked)
                {
                    if (from.Value.Date > to.Value.Date) { summaryLabel.Text = "La fecha inicial no puede ser posterior a la fecha final."; return; }
                    result = result.Where(x => x.When.Date >= from.Value.Date && x.When.Date <= to.Value.Date);
                }
                List<Sale> list = result.ToList();
                summaryLabel.Text = string.Format("{0} venta(s)  ·  {1} cantidades  ·  {2}", list.Count, FormatQuantity(list.Sum(x => x.Quantity)), Money(list.Sum(x => x.Total)));
                if (list.Count == 0) rows.Controls.Add(InfoCard("Todavía no hay ventas que coincidan con la búsqueda.", 75));
                foreach (Sale sale in list) rows.Controls.Add(SaleCard(sale));
            };
            search.TextChanged += delegate { renderRows(); };
            filterToggle.CheckedChanged += delegate { range.Visible = filterToggle.Checked; renderRows(); };
            from.ValueChanged += delegate { renderRows(); }; to.ValueChanged += delegate { renderRows(); };
            renderRows(); AddBlock(rows); EndPage();
        }

        private Control SaleCard(Sale sale)
        {
            RoundedCard card = new RoundedCard(); card.Width = AvailableWidth; card.Height = 103; card.BackColor = Paper; card.Accent = Terracotta;
            Label name = MakeLabel(sale.ProductName, 13, Ink, true); name.Location = new Point(17, 10); name.Size = new Size(card.Width - 135, 22);
            Label detail = MakeLabel(string.Format("{0} {1} × {2}", FormatQuantity(sale.Quantity), sale.Unit, Money(sale.UnitPrice)), 10, Muted); detail.Location = new Point(17, 36); detail.Size = new Size(card.Width - 135, 20);
            Label date = MakeLabel(sale.When.ToString("dd MMM yyyy · HH:mm", CultureInfo.GetCultureInfo("es-BO")), 9, Muted); date.Location = new Point(17, 62); date.Size = new Size(card.Width - 135, 20);
            Label total = MakeLabel(Money(sale.Total), 11, Terracotta, true); total.Location = new Point(card.Width - 123, 35); total.Size = new Size(105, 25); total.TextAlign = ContentAlignment.MiddleRight; total.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            card.Controls.Add(name); card.Controls.Add(detail); card.Controls.Add(date); card.Controls.Add(total); return card;
        }

        private void AddProduct() { EditProduct(null); }
        private void EditProduct(Product product)
        {
            using (ProductDialog dialog = new ProductDialog(product, businessType))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (products.Any(x => x != product && string.Equals(x.Name, dialog.EnteredName, StringComparison.OrdinalIgnoreCase) &&
                    (ChooseSaleUnitAtSale || string.Equals(x.Unit, dialog.Unit, StringComparison.OrdinalIgnoreCase))))
                {
                    NoticeDialog.Show(this, "Ya existe un producto con ese nombre. Puedes editarlo desde el inventario.", "Producto repetido", false, Terracotta); return;
                }
                if (product == null) products.Add(new Product(dialog.EnteredName, dialog.Unit, dialog.Price, dialog.Stock));
                else { product.Name = dialog.EnteredName; product.Unit = dialog.Unit; product.Price = dialog.Price; product.Stock = dialog.Stock; }
            }
            ShowProducts();
        }

        private Control InfoCard(string message, int height)
        {
            RoundedCard card = new RoundedCard(); card.Width = AvailableWidth; card.Height = height; card.BackColor = Paper; card.Accent = Sun;
            Label label = MakeLabel(message, 10, Muted); label.Location = new Point(17, 12); label.Size = new Size(card.Width - 34, height - 24); card.Controls.Add(label); return card;
        }

        private static Control ActionButton(string text, Color color, Action onClick)
        {
            Button button = new Button(); button.Text = text; button.Dock = DockStyle.Fill; button.BackColor = color; button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat; button.Font = new Font("Segoe UI", 10, FontStyle.Bold); button.Cursor = Cursors.Hand; button.Margin = new Padding(4);
            button.FlatAppearance.BorderSize = 0; button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, .1f);
            button.Click += delegate { onClick(); }; return button;
        }

        private static Button SmallButton(string text, Color color, Color foreground, Action click)
        {
            Button button = new Button(); button.Text = text; button.BackColor = color; button.ForeColor = foreground; button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold); button.Cursor = Cursors.Hand; button.FlatAppearance.BorderSize = 0;
            button.Click += delegate { click(); }; return button;
        }

        private static Label MakeLabel(string text, float size, Color color, bool bold)
        {
            Label label = new Label(); label.Text = text; label.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            label.ForeColor = color; label.BackColor = Color.Transparent; label.AutoSize = false; label.TextAlign = ContentAlignment.MiddleLeft; return label;
        }
        private static Label MakeLabel(string text, float size, Color color) { return MakeLabel(text, size, color, false); }

        private static void AddCaption(Control parent, string text, int x, int y, Color color)
        {
            Label label = MakeLabel(text, 10, color, true); label.Location = new Point(x, y); label.Size = new Size(parent.Width - x * 2, 24);
            label.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; parent.Controls.Add(label);
        }
        private static void AddCaption(Control parent, string text, int x, int y) { AddCaption(parent, text, x, y, Ink); }

        private static string Money(decimal amount) { return "Bs " + amount.ToString("N2", CultureInfo.CurrentCulture); }
        private static string FormatQuantity(decimal amount) { return amount.ToString("0.##", CultureInfo.CurrentCulture); }

        private static Control FindByName(Control root, string name)
        {
            foreach (Control control in root.Controls)
            {
                if (control.Name == name) return control;
                Control nested = FindByName(control, name); if (nested != null) return nested;
            }
            return null;
        }
    }

    internal sealed class Product
    {
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }
        public Product(string name, string unit, decimal price, decimal stock) { Name = name; Unit = unit; Price = price; Stock = stock; }
        public override string ToString() { return string.IsNullOrWhiteSpace(Unit) ? Name : Name + "  ·  " + Unit; }
    }

    internal sealed class Sale
    {
        public string ProductName { get; private set; }
        public string Unit { get; private set; }
        public decimal Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public DateTime When { get; private set; }
        public decimal Total { get { return UnitPrice * Quantity; } }
        public Sale(string productName, string unit, decimal quantity, decimal unitPrice, DateTime when) { ProductName = productName; Unit = unit; Quantity = quantity; UnitPrice = unitPrice; When = when; }
    }

    internal class RoundedCard : Panel
    {
        public Color Accent { get; set; }
        public int Radius { get; set; }
        public RoundedCard() { Accent = Color.Transparent; Radius = 19; DoubleBuffered = true; ResizeRedraw = true; SetStyle(ControlStyles.SupportsTransparentBackColor, true); }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(1, 1, Width - 3, Height - 3);
            using (GraphicsPath path = RoundPath(rect, Radius))
            using (SolidBrush brush = new SolidBrush(BackColor))
            using (Pen border = new Pen(Color.FromArgb(232, 222, 208), 1))
            {
                e.Graphics.FillPath(brush, path); e.Graphics.DrawPath(border, path);
                if (Accent != Color.Transparent)
                {
                    using (Pen accent = new Pen(Accent, 3)) e.Graphics.DrawLine(accent, Radius, 2, Width - Radius, 2);
                }
            }
            base.OnPaint(e);
        }
        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            if (Width > 0 && Height > 0)
                using (GraphicsPath path = RoundPath(new Rectangle(0, 0, Width, Height), Radius)) Region = new Region(path);
        }
        protected static GraphicsPath RoundPath(Rectangle r, int radius)
        {
            int d = radius * 2; GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90); path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); path.AddArc(r.X, r.Bottom - d, d, d, 90, 90); path.CloseFigure(); return path;
        }
    }

    internal sealed class GradientCard : RoundedCard
    {
        public Color StartColor { get; set; }
        public Color EndColor { get; set; }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width, Height); int d = Radius * 2;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(r.X, r.Y, d, d, 180, 90); path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); path.AddArc(r.X, r.Bottom - d, d, d, 90, 90); path.CloseFigure();
                using (LinearGradientBrush brush = new LinearGradientBrush(ClientRectangle, StartColor, EndColor, LinearGradientMode.Horizontal)) e.Graphics.FillPath(brush, path);
                using (Pen border = new Pen(Color.FromArgb(70, Color.White), 1)) e.Graphics.DrawPath(border, path);
            }
        }
    }

    internal sealed class WeaveStrip : Control
    {
        private readonly Color[] colors = { Color.FromArgb(185, 80, 53), Color.FromArgb(242, 181, 68), Color.FromArgb(8, 127, 131), Color.FromArgb(190, 63, 116), Color.FromArgb(53, 78, 155), Color.FromArgb(117, 168, 75) };
        public WeaveStrip() { DoubleBuffered = true; ResizeRedraw = true; SetStyle(ControlStyles.SupportsTransparentBackColor, true); BackColor = Color.Transparent; }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; e.Graphics.Clear(Color.Transparent);
            int block = 22;
            for (int x = 0; x < Width; x += block)
            {
                using (SolidBrush brush = new SolidBrush(colors[(x / block) % colors.Length]))
                {
                    Point[] diamond = { new Point(x + block / 2, 0), new Point(x + block, Height / 2), new Point(x + block / 2, Height), new Point(x, Height / 2) };
                    e.Graphics.FillPolygon(brush, diamond);
                }
            }
            base.OnPaint(e);
        }
    }

    internal sealed class ProductDialog : Form
    {
        private static readonly Color Ink = Color.FromArgb(36, 33, 31);
        private static readonly Color Cream = Color.FromArgb(247, 241, 231);
        private static readonly Color Terracotta = Color.FromArgb(185, 80, 53);
        private static readonly Color Muted = Color.FromArgb(111, 105, 97);
        private readonly TextBox nameBox = new TextBox();
        private readonly TextBox customUnitBox = new TextBox();
        private readonly TextBox priceBox = new TextBox();
        private readonly TextBox stockBox = new TextBox();
        private readonly ComboBox unitBox = new ComboBox();
        private readonly string businessType;
        private readonly bool produce;
        private readonly bool chooseSaleDetailsAtSale;
        public string EnteredName { get { return nameBox.Text.Trim(); } }
        public string Unit { get { return chooseSaleDetailsAtSale ? "" : (unitBox.SelectedItem != null && unitBox.SelectedItem.ToString() == "Personalizada" ? (customUnitBox.Text == "Escribe otra medida" ? "" : customUnitBox.Text.Trim()) : (unitBox.SelectedItem == null ? "Unidad" : unitBox.SelectedItem.ToString())); } }
        public decimal Price { get { return chooseSaleDetailsAtSale ? 0m : decimal.Parse(priceBox.Text, CultureInfo.CurrentCulture); } }
        public decimal Stock { get { return decimal.Parse(stockBox.Text, CultureInfo.CurrentCulture); } }

        public ProductDialog(Product product, string type)
        {
            businessType = type;
            produce = businessType == "Verduras" || businessType == "Frutas";
            chooseSaleDetailsAtSale = businessType == "Ropa" || businessType == "Electrodomésticos";
            Text = product == null ? "Agregar producto" : "Editar producto";
            StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false; MaximizeBox = false; ShowInTaskbar = false;
            ClientSize = new Size(400, chooseSaleDetailsAtSale ? 340 : 495); BackColor = Cream; Font = new Font("Segoe UI", 10);
            WeaveStrip weave = new WeaveStrip(); weave.Dock = DockStyle.Top; weave.Height = 12; Controls.Add(weave);
            AddCaption("Nombre del producto", 27); nameBox.Location = new Point(24, 52); nameBox.Size = new Size(350, 36); nameBox.Font = new Font("Segoe UI", 12); Controls.Add(nameBox);
            int buttonY;
            if (chooseSaleDetailsAtSale)
            {
                AddCaption("¿Cuántos tienes disponibles?", 112); stockBox.Location = new Point(24, 138);
                stockBox.Size = new Size(350, 36); stockBox.Font = new Font("Segoe UI", 12); Controls.Add(stockBox);
                Label helperForSale = new Label();
                helperForSale.Text = "Aquí anota cuántos tienes. Al vender elegirás la medida y el precio.";
                helperForSale.ForeColor = Muted; helperForSale.BackColor = Cream; helperForSale.Font = new Font("Segoe UI", 9);
                helperForSale.Location = new Point(24, 190); helperForSale.Size = new Size(350, 48); Controls.Add(helperForSale);
                buttonY = 260;
            }
            else
            {
                AddCaption("¿Cómo lo vendes?", 103);
                unitBox.DropDownStyle = ComboBoxStyle.DropDownList; unitBox.Location = new Point(24, 128); unitBox.Size = new Size(350, 34); unitBox.Font = new Font("Segoe UI", 11);
                unitBox.Items.AddRange(UnitOptions(type)); unitBox.SelectedIndexChanged += delegate { customUnitBox.Visible = unitBox.SelectedItem != null && unitBox.SelectedItem.ToString() == "Personalizada"; };
                Controls.Add(unitBox);
                customUnitBox.Location = new Point(24, 169); customUnitBox.Size = new Size(350, 32); customUnitBox.Font = new Font("Segoe UI", 11); customUnitBox.Visible = false; customUnitBox.Text = "Escribe otra medida"; customUnitBox.ForeColor = Muted;
                customUnitBox.Enter += delegate { if (customUnitBox.Text == "Escribe otra medida") { customUnitBox.Text = ""; customUnitBox.ForeColor = Ink; } };
                customUnitBox.Leave += delegate { if (string.IsNullOrWhiteSpace(customUnitBox.Text)) { customUnitBox.Text = "Escribe otra medida"; customUnitBox.ForeColor = Muted; } };
                Controls.Add(customUnitBox);
                AddCaption("Precio por cada medida (Bs)", 204); priceBox.Location = new Point(24, 229); priceBox.Size = new Size(350, 36); priceBox.Font = new Font("Segoe UI", 12); Controls.Add(priceBox);
                AddCaption("Existencias en la medida elegida", 280); stockBox.Location = new Point(24, 305); stockBox.Size = new Size(350, 36); stockBox.Font = new Font("Segoe UI", 12); Controls.Add(stockBox);
                Label helper = new Label(); helper.Text = produce ? "Para frutas y verduras puedes usar fracciones, por ejemplo 2,5 kg." : "Puedes agregar otra medida como un producto separado.";
                helper.ForeColor = Muted; helper.BackColor = Cream; helper.Font = new Font("Segoe UI", 9); helper.Location = new Point(24, 355); helper.Size = new Size(350, 42); Controls.Add(helper);
                buttonY = 418;
            }
            Button save = new Button(); save.Text = "Guardar producto"; save.Location = new Point(24, buttonY); save.Size = new Size(210, 48); save.BackColor = Terracotta; save.ForeColor = Color.White; save.FlatStyle = FlatStyle.Flat; save.Font = new Font("Segoe UI", 10, FontStyle.Bold); save.Click += delegate { Save(); }; save.FlatAppearance.BorderSize = 0; Controls.Add(save);
            Button cancel = new Button(); cancel.Text = "Cancelar"; cancel.Location = new Point(245, buttonY); cancel.Size = new Size(129, 48); cancel.BackColor = Color.FromArgb(232, 222, 208); cancel.ForeColor = Ink; cancel.FlatStyle = FlatStyle.Flat; cancel.DialogResult = DialogResult.Cancel; cancel.FlatAppearance.BorderSize = 0; Controls.Add(cancel);
            AcceptButton = save; CancelButton = cancel;
            if (!chooseSaleDetailsAtSale && unitBox.Items.Count > 0) unitBox.SelectedIndex = 0;
            if (product != null)
            {
                nameBox.Text = product.Name; stockBox.Text = product.Stock.ToString("0.##", CultureInfo.CurrentCulture);
                if (!chooseSaleDetailsAtSale)
                {
                    priceBox.Text = product.Price.ToString("0.00", CultureInfo.CurrentCulture);
                    int index = unitBox.Items.IndexOf(product.Unit);
                    if (index >= 0) unitBox.SelectedIndex = index;
                    else { unitBox.SelectedItem = "Personalizada"; customUnitBox.Text = product.Unit; customUnitBox.ForeColor = Ink; customUnitBox.Visible = true; }
                }
            }
        }

        private static object[] UnitOptions(string type)
        {
            if (type == "Verduras") return new object[] { "Kilo", "Libra", "Arroba", "Cuartilla", "Quintal", "Saco", "Unidad", "Personalizada" };
            if (type == "Frutas") return new object[] { "Kilo", "Libra", "Arroba", "Caja", "Canastilla", "Unidad", "Personalizada" };
            if (type == "Ropa") return new object[] { "Unidad", "Par", "Cuarta", "Media docena", "Docena", "Personalizada" };
            if (type == "Electrodomésticos") return new object[] { "Unidad", "Par", "Juego", "Caja", "Personalizada" };
            return new object[] { "Unidad", "Par", "Paquete", "Docena", "Personalizada" };
        }
        private void AddCaption(string text, int y)
        {
            Label label = new Label(); label.Text = text; label.Location = new Point(24, y); label.Size = new Size(350, 22); label.Font = new Font("Segoe UI", 10, FontStyle.Bold); label.ForeColor = Ink; label.BackColor = Cream; Controls.Add(label);
        }
        private void Save()
        {
            decimal price, stock;
            bool stockValid = decimal.TryParse(stockBox.Text, out stock) && stock >= 0 && stock <= 1000000;
            bool priceValid = chooseSaleDetailsAtSale || (decimal.TryParse(priceBox.Text, out price) && price > 0 && price <= 1000000 && price == decimal.Round(price, 2));
            bool integerStock = produce || (stockValid && stock == decimal.Truncate(stock));
            if (string.IsNullOrWhiteSpace(EnteredName) || (!chooseSaleDetailsAtSale && string.IsNullOrWhiteSpace(Unit)) || !priceValid || !stockValid || !integerStock)
            {
                string message = chooseSaleDetailsAtSale
                    ? "Revisa el nombre y las existencias. Escribe cuántos productos tienes."
                    : (produce ? "Revisa el nombre, la medida, el precio y las existencias. En frutas y verduras puedes escribir decimales." : "Revisa el nombre, la medida, el precio y las existencias. Usa cantidades enteras para este comercio.");
                NoticeDialog.Show(this, message, "Revisa los datos", false, Terracotta); return;
            }
            DialogResult = DialogResult.OK; Close();
        }
    }

    internal sealed class NoticeDialog : Form
    {
        private NoticeDialog(string message, string title, bool confirm, Color accent)
        {
            Text = title; StartPosition = FormStartPosition.CenterParent; FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false; MaximizeBox = false; ShowInTaskbar = false; ClientSize = new Size(405, 220);
            BackColor = Color.FromArgb(255, 252, 246); Font = new Font("Segoe UI", 10);
            Panel header = new Panel(); header.Dock = DockStyle.Top; header.Height = 61; header.BackColor = Color.FromArgb(36, 33, 31); Controls.Add(header);
            Label titleLabel = new Label(); titleLabel.Text = title; titleLabel.Location = new Point(20, 10); titleLabel.Size = new Size(365, 34); titleLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold); titleLabel.ForeColor = Color.White; titleLabel.BackColor = Color.Transparent; header.Controls.Add(titleLabel);
            WeaveStrip weave = new WeaveStrip(); weave.Dock = DockStyle.Bottom; weave.Height = 7; header.Controls.Add(weave);
            Panel stripe = new Panel(); stripe.BackColor = accent; stripe.Location = new Point(0, 61); stripe.Size = new Size(405, 4); Controls.Add(stripe);
            Label body = new Label(); body.Text = message; body.Location = new Point(22, 78); body.Size = new Size(360, 65); body.Font = new Font("Segoe UI", 10); body.ForeColor = Color.FromArgb(36, 33, 31); body.BackColor = Color.FromArgb(255, 252, 246); body.TextAlign = ContentAlignment.MiddleLeft; Controls.Add(body);
            if (confirm)
            {
                Button yes = CreateButton("Sí, confirmar", accent, Color.White); yes.Location = new Point(185, 164); yes.Size = new Size(195, 42); yes.DialogResult = DialogResult.Yes; Controls.Add(yes);
                Button no = CreateButton("Volver", Color.FromArgb(232, 222, 208), Color.FromArgb(36, 33, 31)); no.Location = new Point(22, 164); no.Size = new Size(150, 42); no.DialogResult = DialogResult.No; Controls.Add(no);
                AcceptButton = yes; CancelButton = no;
            }
            else
            {
                Button ok = CreateButton("Entendido", accent, Color.White); ok.Location = new Point(230, 164); ok.Size = new Size(150, 42); ok.DialogResult = DialogResult.OK; Controls.Add(ok);
                AcceptButton = ok; CancelButton = ok;
            }
        }
        private static Button CreateButton(string text, Color background, Color foreground)
        {
            Button button = new Button(); button.Text = text; button.BackColor = background; button.ForeColor = foreground; button.FlatStyle = FlatStyle.Flat; button.Font = new Font("Segoe UI", 10, FontStyle.Bold); button.Cursor = Cursors.Hand; button.FlatAppearance.BorderSize = 0; return button;
        }
        public static DialogResult Show(IWin32Window owner, string message, string title, bool confirm, Color accent)
        {
            using (NoticeDialog dialog = new NoticeDialog(message, title, confirm, accent)) return dialog.ShowDialog(owner);
        }
    }
}
