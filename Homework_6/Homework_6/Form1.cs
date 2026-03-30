namespace Homework_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void AddProduct_Click(object sender, EventArgs e)
        {
            string name = NameText.Text;
            string photo = PhotoText.Text;
            decimal price = decimal.Parse(PriceText.Text);
            int cal = int.Parse(CaloriesText.Text);
            string type = Fruits.Checked ? "Fruit" : "Vegetables";
            string day = DateExpireCombo.SelectedItem.ToString();
            DateTime expiry = GetNextWeekday(day);

            Panel card = BuildProductCard(name, photo, price, type, expiry, cal);
            ProductsPanel.Controls.Add(card);
        }

        private DateTime GetNextWeekday(string dayName)
        {
            Dictionary<string, DayOfWeek> days = new Dictionary<string, DayOfWeek>
    {
        { "Понеділок", DayOfWeek.Monday },
        { "Вівторок",  DayOfWeek.Tuesday },
        { "Середа",    DayOfWeek.Wednesday },
        { "Четвер",    DayOfWeek.Thursday },
        { "П'ятниця",  DayOfWeek.Friday },
        { "Субота",    DayOfWeek.Saturday },
        { "Неділя",    DayOfWeek.Sunday }
    };

            DayOfWeek target = days[dayName];
            DateTime today = DateTime.Now;
            int daysUntil = ((int)target - (int)today.DayOfWeek + 7) % 7;
            if (daysUntil == 0) daysUntil = 7;
            return today.AddDays(daysUntil);
        }

        private Panel BuildProductCard(string name, string photoPath,
    decimal price, string type, DateTime expiry, int calories)
        {
            Panel card = new Panel();
            card.Size = new Size(530, 90);
            card.BackColor = Color.White;
            card.Margin = new Padding(4);

            PictureBox pic = new PictureBox();
            pic.Location = new Point(6, 6);
            pic.Size = new Size(70, 78);
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.BackColor = Color.WhiteSmoke;
            if (System.IO.File.Exists(photoPath))
                pic.Image = Image.FromFile(photoPath);

            Label lblName = new Label();
            lblName.Text = name;
            lblName.Location = new Point(86, 6);
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            Label lblPrice = new Label();
            lblPrice.Text = "$" + price;
            lblPrice.Location = new Point(86, 26);
            lblPrice.AutoSize = true;
            lblPrice.ForeColor = Color.FromArgb(204, 153, 0);
            lblPrice.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            Label lblCal = new Label();
            lblCal.Text = "Calories: " + calories + "Kkal";
            lblCal.Location = new Point(86, 46);
            lblCal.AutoSize = true;
            lblCal.ForeColor = Color.Green;

            Label lblDate = new Label();
            lblDate.Text = "Date Expire: " + expiry.ToString("M/d/yyyy h:mm:ss tt");
            lblDate.Location = new Point(86, 66);
            lblDate.AutoSize = true;
            lblDate.ForeColor = Color.DimGray;

            Button btnDelete = new Button();
            btnDelete.Text = "delete";
            btnDelete.Location = new Point(440, 6);
            btnDelete.Size = new Size(68, 24);
            btnDelete.Click += (s, e) =>
            {
                ProductsPanel.Controls.Remove(card);
                card.Dispose();
            };

            card.Controls.AddRange(new Control[]
            {
        pic, lblName, lblPrice, lblCal, lblDate, btnDelete
            });

            return card;
        }
    }
}
