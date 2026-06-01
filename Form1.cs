namespace CalculosGeometricos;

public partial class Form1 : Form
{
    ComboBox cmbFiguras;
    ComboBox cmbCalculos;
    TextBox txtResultado;
    Button btnCalcular;
    Label lblCampo1;
    Label lblCampo2;
    Label lblCampo3;
    TextBox txtCampo1;
    TextBox txtCampo2;
    TextBox txtCampo3;

    public Form1()
    {
        InitializeComponent();
        InicializarComponentes();
    }
    public void InicializarComponentes()
    {
        this.Size = new Size(400, 410);
        Label lblFiguara = new Label();
        lblFiguara.Text = "Figura";
        lblFiguara.Location = new Point(13, 13);
        lblFiguara.AutoSize = true;
        this.Controls.Add(lblFiguara);

        cmbFiguras = new ComboBox();
        cmbFiguras.Items.Add("Cuadrado");
        cmbFiguras.Items.Add("Rectángulo");
        cmbFiguras.Items.Add("Triángulo");
        cmbFiguras.Items.Add("Rombo");
        cmbFiguras.Size = new Size(120, 23);
        cmbFiguras.Location = new Point(13, 30);
        this.Controls.Add(cmbFiguras);

        Label lblCalculos = new Label();
        lblCalculos.Text = "Cálculo";
        lblCalculos.AutoSize = true;
        lblCalculos.Location = new Point(151, 15);
        this.Controls.Add(lblCalculos);

        cmbCalculos = new ComboBox();
        cmbCalculos.Items.Add("Área");
        cmbCalculos.Items.Add("Perímetro");
        cmbCalculos.Size = new Size(120, 23);
        cmbCalculos.Location = new Point(151, 30);
        this.Controls.Add(cmbCalculos);

        btnCalcular = new Button();
        btnCalcular.Text = "Calcular";
        btnCalcular.AutoSize = true;
        btnCalcular.Location = new Point(165, 180);
        this.Controls.Add(btnCalcular);

        Label lblResultado = new Label();
        lblResultado.Text = "Resultado: ";
        lblResultado.AutoSize = true;
        lblResultado.Location = new Point(15, 240);
        this.Controls.Add(lblResultado);

        txtResultado = new TextBox();
        txtResultado.Size = new Size(160, 300);
        txtResultado.Location = new Point(100, 240);
        this.Controls.Add(txtResultado);

        cmbFiguras.SelectedIndexChanged += new EventHandler(btnSelectedIndexChanged);
        cmbCalculos.SelectedIndexChanged += new EventHandler(btnSelectedIndexChanged);

        lblCampo1 = new Label();
        lblCampo2 = new Label();
        lblCampo3 = new Label();
        lblCampo1.Text = "1";
        lblCampo2.Text = "2";
        lblCampo3.Text = "3";
        lblCampo1.AutoSize = true;
        lblCampo2.AutoSize = true;
        lblCampo3.AutoSize = true;
        lblCampo1.Location = new Point(15, 60);
        lblCampo2.Location = new Point(15, 90);
        lblCampo3.Location = new Point(15, 120);
        this.Controls.Add(lblCampo1);
        this.Controls.Add(lblCampo2);
        this.Controls.Add(lblCampo3);

        txtCampo1 = new TextBox();
        txtCampo2 = new TextBox();
        txtCampo3 = new TextBox();
        txtCampo1.Size = new Size(80, 20);
        txtCampo2.Size = new Size(80, 20);
        txtCampo3.Size = new Size(80, 20);
        txtCampo1.Location = new Point(80, 60);
        txtCampo2.Location = new Point(80, 90);
        txtCampo3.Location = new Point(80, 120);
        lblCampo1.Visible = false;
        lblCampo2.Visible = false;
        lblCampo3.Visible = false;
        txtCampo1.Visible = false;
        txtCampo2.Visible = false;
        txtCampo3.Visible = false;
        this.Controls.Add(txtCampo1);
        this.Controls.Add(txtCampo2);
        this.Controls.Add(txtCampo3);

        btnCalcular.Click += new EventHandler(btnCalcular_Click);

    }
    private void btnSelectedIndexChanged(object sender, EventArgs e)
    {
        if (this.cmbCalculos.SelectedIndex != -1 && this.cmbFiguras.SelectedIndex != -1)
        {
            switch (this.cmbFiguras.SelectedItem)
            {
                case "Cuadrado":
                    if (this.cmbCalculos.SelectedItem == "Perímetro")
                    {
                        lblCampo1.Text = "Lado";
                        lblCampo1.Visible = true;
                        txtCampo1.Visible = true;
                    }
                    else
                    {
                        lblCampo1.Text = "Lado";
                        lblCampo1.Visible = true;
                        txtCampo1.Visible = true;
                    }
                    break;
                case "Rectángulo":
                    if (this.cmbCalculos.SelectedItem == "Perímetro")
                    {
                        lblCampo1.Text = "Base";
                        lblCampo2.Text = "Altura";
                        lblCampo1.Visible = true;
                        lblCampo2.Visible = true;
                        txtCampo1.Visible = true;
                        txtCampo2.Visible = true;
                    }
                    else
                    {
                        lblCampo1.Text = "Base";
                        lblCampo2.Text = "Altura";
                        lblCampo1.Visible = true;
                        lblCampo2.Visible = true;
                        txtCampo1.Visible = true;
                        txtCampo2.Visible = true;
                    }
                    break;
                case "Triángulo":
                    if (this.cmbCalculos.SelectedItem == "Perímetro")
                    {
                        lblCampo1.Text = "Lado 1";
                        lblCampo2.Text = "Lado 2";
                        lblCampo3.Text = "Lado 3";
                        lblCampo1.Visible = true;
                        lblCampo2.Visible = true;
                        lblCampo3.Visible = true;
                        txtCampo1.Visible = true;
                        txtCampo2.Visible = true;
                        txtCampo3.Visible = true;
                    }
                    else
                    {
                        lblCampo1.Text = "Base";
                        lblCampo2.Text = "Altura";
                        lblCampo1.Visible = true;
                        lblCampo2.Visible = true;
                        txtCampo1.Visible = true;
                        txtCampo2.Visible = true;
                    }
                    break;
                case "Rombo":
                    if (this.cmbCalculos.SelectedItem == "Perímetro")
                    {
                        lblCampo1.Text = "Lado";
                        lblCampo1.Visible = true;
                        txtCampo1.Visible = true;
                    }
                    else
                    {
                        lblCampo1.Text = "Diagonal Mayor";
                        lblCampo2.Text = "Diagonal Menor";
                        lblCampo1.Visible = true;
                        lblCampo2.Visible = true;
                        txtCampo1.Visible = true;
                        txtCampo2.Visible = true;
                    }
                    break;
            }
        }
    }
    private void btnCalcular_Click(object sender, EventArgs e)
    {
        if (this.cmbCalculos.SelectedIndex != -1 && this.cmbFiguras.SelectedIndex != -1)
        {
            switch (this.cmbFiguras.SelectedItem)
            {
                case "Cuadrado":
                    if (this.cmbCalculos.SelectedItem == "Perímetro")
                    {
                        double lado = double.Parse(txtCampo1.Text);
                        double perimetro = 4 * lado;
                        txtResultado.Text = perimetro.ToString();
                    }
                    else
                    {
                        double lado = double.Parse(txtCampo1.Text);
                        double area = lado * lado;
                        txtResultado.Text = area.ToString();
                    }
                    break;
                case "Rectángulo":
                    if (this.cmbCalculos.SelectedItem == "Perímetro")
                    {
                        double baseRectangulo = double.Parse(txtCampo1.Text);
                        double alturaRectangulo = double.Parse(txtCampo2.Text);
                        double perimetro = 2 * (baseRectangulo + alturaRectangulo);
                        txtResultado.Text = perimetro.ToString();
                    }
                    else
                    {
                        double baseRectangulo = double.Parse(txtCampo1.Text);
                        double alturaRectangulo = double.Parse(txtCampo2.Text);
                        double area = baseRectangulo * alturaRectangulo;
                        txtResultado.Text = area.ToString();
                    }
                    break;
                case "Triángulo":
                    if (this.cmbCalculos.SelectedItem == "Perímetro")
                    {
                        double lado1 = double.Parse(txtCampo1.Text);
                        double lado2 = double.Parse(txtCampo2.Text);
                        double lado3 = double.Parse(txtCampo3.Text);
                        double perimetro = lado1 + lado2 + lado3;
                        txtResultado.Text = perimetro.ToString();
                    }
                    else
                    {
                        double baseTriangulo = double.Parse(txtCampo1.Text);
                        double alturaTriangulo = double.Parse(txtCampo2.Text);
                        double area = 0.5 * baseTriangulo * alturaTriangulo;
                        txtResultado.Text = area.ToString();
                    }
                    break;
                case "Rombo":
                    if (this.cmbCalculos.SelectedItem == "Perímetro")
                    {
                        double lado = double.Parse(txtCampo1.Text);
                        double perimetro = 4 * lado;
                        txtResultado.Text = perimetro.ToString();
                    }
                    else
                    {
                        double diagonalMayor = double.Parse(txtCampo1.Text);
                        double diagonalMenor = double.Parse(txtCampo2.Text);
                        double area = 0.5 * diagonalMayor * diagonalMenor;
                        txtResultado.Text = area.ToString();
                    }
                    break;
            }
        }
    }
}
