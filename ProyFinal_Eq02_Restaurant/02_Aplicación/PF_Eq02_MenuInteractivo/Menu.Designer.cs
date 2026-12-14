using System.Drawing;
using System.Windows.Forms;
namespace PF_Eq02_MenuInteractivo
{
    partial class Menu
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.cbxQuitarIngs = new System.Windows.Forms.ComboBox();
            this.cbxDietas = new System.Windows.Forms.ComboBox();
            this.btnACarretilla = new System.Windows.Forms.Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.cartaMenu1 = new PF_Eq02_MenuInteractivo.CartaMenu();
            this.cartaMenu2 = new PF_Eq02_MenuInteractivo.CartaMenu();
            this.cartaMenu3 = new PF_Eq02_MenuInteractivo.CartaMenu();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnRetornar = new System.Windows.Forms.Button();
            this.lblNomRest = new System.Windows.Forms.Label();
            this.lblDescEncabezado = new System.Windows.Forms.Label();
            this.gbxEncabezado = new System.Windows.Forms.GroupBox();
            this.MenuLogo = new System.Windows.Forms.PictureBox();
            this.btnAlmuerzo = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnDesayuno = new System.Windows.Forms.Button();
            this.raiz = new System.Windows.Forms.TableLayoutPanel();
            this.cab = new System.Windows.Forms.TableLayoutPanel();
            this.estadoCarrito = new System.Windows.Forms.Label();
            this.filtros = new System.Windows.Forms.TableLayoutPanel();
            this.campoIngrediente = new System.Windows.Forms.TableLayoutPanel();
            this.campoDieta = new System.Windows.Forms.TableLayoutPanel();
            this.campoMesa = new System.Windows.Forms.TableLayoutPanel();
            this.etiquetaMesa = new System.Windows.Forms.Label();
            this.equipo = new System.Windows.Forms.ComboBox();
            this.categoria = new System.Windows.Forms.ComboBox();
            this.excluir = new System.Windows.Forms.Button();
            this.todos = new System.Windows.Forms.Button();
            this.nav = new System.Windows.Forms.TableLayoutPanel();
            this.flowLayoutPanel1.SuspendLayout();
            this.gbxEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuLogo)).BeginInit();
            this.raiz.SuspendLayout();
            this.cab.SuspendLayout();
            this.filtros.SuspendLayout();
            this.campoIngrediente.SuspendLayout();
            this.campoDieta.SuspendLayout();
            this.campoMesa.SuspendLayout();
            this.nav.SuspendLayout();
            this.SuspendLayout();
            // 
            // cbxQuitarIngs
            // 
            this.cbxQuitarIngs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbxQuitarIngs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxQuitarIngs.FormattingEnabled = true;
            this.cbxQuitarIngs.Items.AddRange(new object[] {
            "huevo",
            "espinaca",
            "cebolla",
            "aceite de oliva",
            "harina de maíz",
            "pollo desmenuzado",
            "queso",
            "especias",
            "avena",
            "leche",
            "banana",
            "nueces",
            "canela",
            "pan integral",
            "aguacate",
            "limón",
            "tofu",
            "tomate",
            "champiñones",
            "papaya",
            "piña",
            "melón",
            "sandía",
            "yogur natural",
            "semillas",
            "miel",
            "orégano",
            "pepino",
            "queso crema",
            "hierbas",
            "cilantro",
            "harina",
            "chía",
            "leche vegetal",
            "vainilla",
            "fruta",
            "arándanos",
            "azúcar",
            "pan",
            "mantequilla",
            "frutas de temporada",
            "coco rallado",
            "pechuga de pollo",
            "arroz",
            "ensalada",
            "filete de pescado",
            "ajo",
            "aceite",
            "plátano verde",
            "quinoa",
            "garbanzos",
            "tahini",
            "carne de res",
            "papa",
            "zanahoria",
            "pasta",
            "zucchini",
            "pimentón",
            "parmesano",
            "lentejas",
            "apio",
            "caldo vegetal",
            "lechuga romana",
            "crutones",
            "aderezo césar",
            "pescado",
            "bastones de vegetales",
            "zapallo",
            "crema",
            "caramelo",
            "chocolate",
            "gelatina",
            "jugo de frutas",
            "trozos de fruta",
            "maracuyá",
            "leche condensada",
            "mango fresco",
            "jugo de limón",
            "salmón",
            "brócoli",
            "tortillas de maíz",
            "pollo",
            "repollo",
            "berenjena",
            "cebollina",
            "vegetales",
            "pan tostado",
            "albahaca",
            "mozzarella",
            "perejil",
            "pico de gallo",
            "galleta",
            "fresa",
            "yogur",
            "fresas",
            "moras",
            "granola",
            "manzana",
            "dátiles",
            "cacao",
            "almendras",
            "coco",
            "leche de coco",
            "lechuga",
            "tortilla integral",
            "hummus",
            "salsa de soya",
            "jamón",
            "mayonesa",
            "romero",
            "sal",
            "edamame",
            "sal marina",
            "totopos de maíz",
            "aceite vegetal",
            "bebida vegetal",
            "menta",
            "almendra",
            "café",
            "agua",
            "hojas de té verde",
            "azúcar opcional",
            "naranja",
            "té negro",
            "agua de coco",
            "mango",
            "agua o leche vegetal",
            "hielo",
            "agua carbonatada",
            "hierbabuena"});
            this.cbxQuitarIngs.Location = new System.Drawing.Point(3, 25);
            this.cbxQuitarIngs.Name = "cbxQuitarIngs";
            this.cbxQuitarIngs.Size = new System.Drawing.Size(335, 24);
            this.cbxQuitarIngs.TabIndex = 8;
            this.cbxQuitarIngs.SelectedIndexChanged += new System.EventHandler(this.cbxQuitarIngs_SelectedIndexChanged);
            // 
            // cbxDietas
            // 
            this.cbxDietas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbxDietas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxDietas.FormattingEnabled = true;
            this.cbxDietas.Items.AddRange(new object[] {
            "Vegetariana",
            "Vegana",
            "Cetogénica"});
            this.cbxDietas.Location = new System.Drawing.Point(3, 25);
            this.cbxDietas.Name = "cbxDietas";
            this.cbxDietas.Size = new System.Drawing.Size(335, 24);
            this.cbxDietas.TabIndex = 9;
            this.cbxDietas.SelectedIndexChanged += new System.EventHandler(this.cbxDietas_SelectedIndexChanged);
            // 
            // btnACarretilla
            // 
            this.btnACarretilla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(222)))));
            this.btnACarretilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnACarretilla.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnACarretilla.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.btnACarretilla.Image = ((System.Drawing.Image)(resources.GetObject("btnACarretilla.Image")));
            this.btnACarretilla.Location = new System.Drawing.Point(874, 3);
            this.btnACarretilla.Name = "btnACarretilla";
            this.btnACarretilla.Size = new System.Drawing.Size(164, 48);
            this.btnACarretilla.TabIndex = 11;
            this.btnACarretilla.Text = "Carrito (0)";
            this.btnACarretilla.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnACarretilla.UseVisualStyleBackColor = false;
            this.btnACarretilla.Click += new System.EventHandler(this.btnACarretilla_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.Controls.Add(this.cartaMenu1);
            this.flowLayoutPanel1.Controls.Add(this.cartaMenu2);
            this.flowLayoutPanel1.Controls.Add(this.cartaMenu3);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(15, 253);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(6);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1041, 488);
            this.flowLayoutPanel1.TabIndex = 12;
            // 
            // cartaMenu1
            // 
            this.cartaMenu1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(224)))));
            this.cartaMenu1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cartaMenu1.Location = new System.Drawing.Point(13, 13);
            this.cartaMenu1.Margin = new System.Windows.Forms.Padding(7);
            this.cartaMenu1.Name = "cartaMenu1";
            this.cartaMenu1.Padding = new System.Windows.Forms.Padding(2);
            this.cartaMenu1.Size = new System.Drawing.Size(255, 365);
            this.cartaMenu1.TabIndex = 0;
            this.cartaMenu1.Load += new System.EventHandler(this.cartaMenu1_Load);
            // 
            // cartaMenu2
            // 
            this.cartaMenu2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(224)))));
            this.cartaMenu2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cartaMenu2.Location = new System.Drawing.Point(282, 13);
            this.cartaMenu2.Margin = new System.Windows.Forms.Padding(7);
            this.cartaMenu2.Name = "cartaMenu2";
            this.cartaMenu2.Padding = new System.Windows.Forms.Padding(2);
            this.cartaMenu2.Size = new System.Drawing.Size(255, 365);
            this.cartaMenu2.TabIndex = 1;
            this.cartaMenu2.Load += new System.EventHandler(this.cartaMenu2_Load);
            // 
            // cartaMenu3
            // 
            this.cartaMenu3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(224)))));
            this.cartaMenu3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cartaMenu3.Location = new System.Drawing.Point(551, 13);
            this.cartaMenu3.Margin = new System.Windows.Forms.Padding(7);
            this.cartaMenu3.Name = "cartaMenu3";
            this.cartaMenu3.Padding = new System.Windows.Forms.Padding(2);
            this.cartaMenu3.Size = new System.Drawing.Size(255, 365);
            this.cartaMenu3.TabIndex = 2;
            this.cartaMenu3.Load += new System.EventHandler(this.cartaMenu3_Load);
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(335, 22);
            this.label2.TabIndex = 14;
            this.label2.Text = "Excluir ingredientes:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkGreen;
            this.label3.Location = new System.Drawing.Point(3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(335, 22);
            this.label3.TabIndex = 15;
            this.label3.Text = "Dieta:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnRetornar
            // 
            this.btnRetornar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(222)))));
            this.btnRetornar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRetornar.Font = new System.Drawing.Font("Microsoft Tai Le", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRetornar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.btnRetornar.Location = new System.Drawing.Point(3, 3);
            this.btnRetornar.Name = "btnRetornar";
            this.btnRetornar.Size = new System.Drawing.Size(254, 30);
            this.btnRetornar.TabIndex = 16;
            this.btnRetornar.Text = "Regresar";
            this.btnRetornar.UseVisualStyleBackColor = false;
            this.btnRetornar.Click += new System.EventHandler(this.btnRetornar_Click);
            // 
            // lblNomRest
            // 
            this.lblNomRest.AutoSize = true;
            this.lblNomRest.Font = new System.Drawing.Font("Script MT Bold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomRest.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblNomRest.Location = new System.Drawing.Point(91, 0);
            this.lblNomRest.Name = "lblNomRest";
            this.lblNomRest.Size = new System.Drawing.Size(187, 37);
            this.lblNomRest.TabIndex = 0;
            this.lblNomRest.Text = "Sabor y Gusto";
            this.lblNomRest.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblNomRest.Click += new System.EventHandler(this.lblNomRest_Click);
            // 
            // lblDescEncabezado
            // 
            this.lblDescEncabezado.AutoSize = true;
            this.lblDescEncabezado.Font = new System.Drawing.Font("Ink Free", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescEncabezado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblDescEncabezado.Location = new System.Drawing.Point(95, 44);
            this.lblDescEncabezado.Name = "lblDescEncabezado";
            this.lblDescEncabezado.Size = new System.Drawing.Size(318, 21);
            this.lblDescEncabezado.TabIndex = 1;
            this.lblDescEncabezado.Text = "Menú digital - Platillos, bebidas y más";
            this.lblDescEncabezado.Click += new System.EventHandler(this.lblDescEncabezado_Click);
            // 
            // gbxEncabezado
            // 
            this.gbxEncabezado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(213)))), ((int)(((byte)(180)))));
            this.gbxEncabezado.Controls.Add(this.MenuLogo);
            this.gbxEncabezado.Controls.Add(this.lblDescEncabezado);
            this.gbxEncabezado.Controls.Add(this.lblNomRest);
            this.gbxEncabezado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbxEncabezado.Location = new System.Drawing.Point(3, 3);
            this.gbxEncabezado.Name = "gbxEncabezado";
            this.cab.SetRowSpan(this.gbxEncabezado, 2);
            this.gbxEncabezado.Size = new System.Drawing.Size(865, 78);
            this.gbxEncabezado.TabIndex = 2;
            this.gbxEncabezado.TabStop = false;
            this.gbxEncabezado.Enter += new System.EventHandler(this.gbxEncabezado_Enter);
            // 
            // MenuLogo
            // 
            this.MenuLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.MenuLogo.Image = global::PF_Eq02_MenuInteractivo.Properties.Resources.SABOR_Y_GUSTO_LOGO;
            this.MenuLogo.Location = new System.Drawing.Point(6, 5);
            this.MenuLogo.Name = "MenuLogo";
            this.MenuLogo.Size = new System.Drawing.Size(79, 66);
            this.MenuLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.MenuLogo.TabIndex = 2;
            this.MenuLogo.TabStop = false;
            this.MenuLogo.Click += new System.EventHandler(this.MenuLogo_Click);
            // 
            // btnAlmuerzo
            // 
            this.btnAlmuerzo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAlmuerzo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlmuerzo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAlmuerzo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlmuerzo.Location = new System.Drawing.Point(523, 3);
            this.btnAlmuerzo.Name = "btnAlmuerzo";
            this.btnAlmuerzo.Size = new System.Drawing.Size(254, 30);
            this.btnAlmuerzo.TabIndex = 21;
            this.btnAlmuerzo.Text = "Almuerzo";
            this.btnAlmuerzo.UseVisualStyleBackColor = false;
            this.btnAlmuerzo.Click += new System.EventHandler(this.btnAlmuerzo_Click);
            // 
            // button3
            // 
            this.button3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Location = new System.Drawing.Point(783, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(255, 30);
            this.button3.TabIndex = 22;
            this.button3.Text = "Cena";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnDesayuno
            // 
            this.btnDesayuno.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnDesayuno.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDesayuno.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDesayuno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDesayuno.Location = new System.Drawing.Point(263, 3);
            this.btnDesayuno.Name = "btnDesayuno";
            this.btnDesayuno.Size = new System.Drawing.Size(254, 30);
            this.btnDesayuno.TabIndex = 20;
            this.btnDesayuno.Text = "Desayuno";
            this.btnDesayuno.UseVisualStyleBackColor = false;
            this.btnDesayuno.Click += new System.EventHandler(this.btnDesayuno_Click);
            // 
            // raiz
            // 
            this.raiz.ColumnCount = 1;
            this.raiz.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.raiz.Controls.Add(this.cab, 0, 0);
            this.raiz.Controls.Add(this.filtros, 0, 1);
            this.raiz.Controls.Add(this.nav, 0, 2);
            this.raiz.Controls.Add(this.flowLayoutPanel1, 0, 3);
            this.raiz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.raiz.Location = new System.Drawing.Point(0, 0);
            this.raiz.Name = "raiz";
            this.raiz.Padding = new System.Windows.Forms.Padding(12);
            this.raiz.RowCount = 4;
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 106F));
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.raiz.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.raiz.Size = new System.Drawing.Size(1071, 756);
            this.raiz.TabIndex = 0;
            // 
            // cab
            // 
            this.cab.ColumnCount = 2;
            this.cab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cab.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.cab.Controls.Add(this.gbxEncabezado, 0, 0);
            this.cab.Controls.Add(this.btnACarretilla, 1, 0);
            this.cab.Controls.Add(this.estadoCarrito, 1, 1);
            this.cab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cab.Location = new System.Drawing.Point(15, 15);
            this.cab.Name = "cab";
            this.cab.RowCount = 2;
            this.cab.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.cab.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.cab.Size = new System.Drawing.Size(1041, 84);
            this.cab.TabIndex = 0;
            // 
            // estadoCarrito
            // 
            this.estadoCarrito.AutoEllipsis = true;
            this.estadoCarrito.Dock = System.Windows.Forms.DockStyle.Fill;
            this.estadoCarrito.ForeColor = System.Drawing.Color.DarkGreen;
            this.estadoCarrito.Location = new System.Drawing.Point(874, 54);
            this.estadoCarrito.Name = "estadoCarrito";
            this.estadoCarrito.Size = new System.Drawing.Size(164, 30);
            this.estadoCarrito.TabIndex = 12;
            this.estadoCarrito.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // filtros
            // 
            this.filtros.ColumnCount = 3;
            this.filtros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            this.filtros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            this.filtros.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.3333F));
            this.filtros.Controls.Add(this.campoIngrediente, 0, 0);
            this.filtros.Controls.Add(this.campoDieta, 1, 0);
            this.filtros.Controls.Add(this.campoMesa, 2, 0);
            this.filtros.Controls.Add(this.categoria, 0, 1);
            this.filtros.Controls.Add(this.excluir, 1, 1);
            this.filtros.Controls.Add(this.todos, 2, 1);
            this.filtros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filtros.Location = new System.Drawing.Point(15, 105);
            this.filtros.Name = "filtros";
            this.filtros.RowCount = 2;
            this.filtros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.filtros.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.filtros.Size = new System.Drawing.Size(1041, 100);
            this.filtros.TabIndex = 1;
            // 
            // campoIngrediente
            // 
            this.campoIngrediente.ColumnCount = 1;
            this.campoIngrediente.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.campoIngrediente.Controls.Add(this.label2, 0, 0);
            this.campoIngrediente.Controls.Add(this.cbxQuitarIngs, 0, 1);
            this.campoIngrediente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.campoIngrediente.Location = new System.Drawing.Point(3, 0);
            this.campoIngrediente.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.campoIngrediente.Name = "campoIngrediente";
            this.campoIngrediente.RowCount = 2;
            this.campoIngrediente.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.campoIngrediente.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.campoIngrediente.Size = new System.Drawing.Size(341, 55);
            this.campoIngrediente.TabIndex = 0;
            // 
            // campoDieta
            // 
            this.campoDieta.ColumnCount = 1;
            this.campoDieta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.campoDieta.Controls.Add(this.label3, 0, 0);
            this.campoDieta.Controls.Add(this.cbxDietas, 0, 1);
            this.campoDieta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.campoDieta.Location = new System.Drawing.Point(350, 0);
            this.campoDieta.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.campoDieta.Name = "campoDieta";
            this.campoDieta.RowCount = 2;
            this.campoDieta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.campoDieta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.campoDieta.Size = new System.Drawing.Size(341, 55);
            this.campoDieta.TabIndex = 1;
            // 
            // campoMesa
            // 
            this.campoMesa.ColumnCount = 1;
            this.campoMesa.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.campoMesa.Controls.Add(this.etiquetaMesa, 0, 0);
            this.campoMesa.Controls.Add(this.equipo, 0, 1);
            this.campoMesa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.campoMesa.Location = new System.Drawing.Point(697, 0);
            this.campoMesa.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.campoMesa.Name = "campoMesa";
            this.campoMesa.RowCount = 2;
            this.campoMesa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.campoMesa.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.campoMesa.Size = new System.Drawing.Size(341, 55);
            this.campoMesa.TabIndex = 2;
            // 
            // etiquetaMesa
            // 
            this.etiquetaMesa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.etiquetaMesa.Location = new System.Drawing.Point(3, 0);
            this.etiquetaMesa.Name = "etiquetaMesa";
            this.etiquetaMesa.Size = new System.Drawing.Size(335, 22);
            this.etiquetaMesa.TabIndex = 0;
            this.etiquetaMesa.Text = "Mesa / equipo";
            // 
            // equipo
            // 
            this.equipo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.equipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.equipo.Items.AddRange(new object[] {
            "Mesa 1",
            "Mesa 2",
            "Mesa 3",
            "Mesa 4"});
            this.equipo.Location = new System.Drawing.Point(3, 25);
            this.equipo.Name = "equipo";
            this.equipo.Size = new System.Drawing.Size(335, 24);
            this.equipo.TabIndex = 1;
            this.equipo.SelectedIndexChanged += new System.EventHandler(this.equipo_SelectedIndexChanged);
            // 
            // categoria
            // 
            this.categoria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.categoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categoria.Items.AddRange(new object[] {
            "Todas las categorías",
            "Entrada",
            "Plato fuerte",
            "Postre",
            "Bebida"});
            this.categoria.Location = new System.Drawing.Point(3, 58);
            this.categoria.Name = "categoria";
            this.categoria.Size = new System.Drawing.Size(341, 24);
            this.categoria.TabIndex = 3;
            this.categoria.SelectedIndexChanged += new System.EventHandler(this.categoria_SelectedIndexChanged);
            // 
            // excluir
            // 
            this.excluir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.excluir.Location = new System.Drawing.Point(350, 58);
            this.excluir.Name = "excluir";
            this.excluir.Size = new System.Drawing.Size(341, 39);
            this.excluir.TabIndex = 4;
            this.excluir.Text = "Excluir varios...";
            this.excluir.Click += new System.EventHandler(this.excluir_Click);
            // 
            // todos
            // 
            this.todos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.todos.Location = new System.Drawing.Point(697, 58);
            this.todos.Name = "todos";
            this.todos.Size = new System.Drawing.Size(341, 39);
            this.todos.TabIndex = 5;
            this.todos.Text = "Todos los horarios";
            this.todos.Click += new System.EventHandler(this.todos_Click);
            // 
            // nav
            // 
            this.nav.ColumnCount = 4;
            this.nav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.nav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.nav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.nav.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.nav.Controls.Add(this.btnRetornar, 0, 0);
            this.nav.Controls.Add(this.btnDesayuno, 1, 0);
            this.nav.Controls.Add(this.btnAlmuerzo, 2, 0);
            this.nav.Controls.Add(this.button3, 3, 0);
            this.nav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nav.Location = new System.Drawing.Point(15, 211);
            this.nav.Name = "nav";
            this.nav.RowCount = 1;
            this.nav.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.nav.Size = new System.Drawing.Size(1041, 36);
            this.nav.TabIndex = 2;
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(246)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(1071, 756);
            this.Controls.Add(this.raiz);
            this.Name = "Menu";
            this.Text = "Sabor & Gusto Menú";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Menu_FormClosed);
            this.Load += new System.EventHandler(this.Menu_Load);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.gbxEncabezado.ResumeLayout(false);
            this.gbxEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MenuLogo)).EndInit();
            this.raiz.ResumeLayout(false);
            this.cab.ResumeLayout(false);
            this.filtros.ResumeLayout(false);
            this.campoIngrediente.ResumeLayout(false);
            this.campoDieta.ResumeLayout(false);
            this.campoMesa.ResumeLayout(false);
            this.nav.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox cbxQuitarIngs;
        private System.Windows.Forms.ComboBox cbxDietas;
        private System.Windows.Forms.Button btnACarretilla;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnRetornar;
        private CartaMenu cartaMenu1;
        private CartaMenu cartaMenu2;
        private CartaMenu cartaMenu3;
        private System.Windows.Forms.Label lblNomRest;
        private System.Windows.Forms.Label lblDescEncabezado;
        private System.Windows.Forms.GroupBox gbxEncabezado;
        private System.Windows.Forms.Button btnAlmuerzo;
        private System.Windows.Forms.Button btnDesayuno;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.PictureBox MenuLogo;
        private TableLayoutPanel raiz;
        private TableLayoutPanel cab;
        private TableLayoutPanel filtros;
        private TableLayoutPanel nav;
        private TableLayoutPanel campoIngrediente;
        private TableLayoutPanel campoDieta;
        private TableLayoutPanel campoMesa;
        private ComboBox categoria;
        private ComboBox equipo;
        private Label estadoCarrito;
        private Label etiquetaMesa;
        private Button excluir;
        private Button todos;
    }
}

