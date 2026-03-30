namespace Homework_6
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ProductName = new Label();
            Type = new Label();
            DateExpire = new Label();
            Calories = new Label();
            NameText = new TextBox();
            CaloriesText = new TextBox();
            PriceText = new TextBox();
            PhotoText = new TextBox();
            Fruits = new RadioButton();
            Vegetables = new RadioButton();
            DateExpireCombo = new ComboBox();
            ProductsPanel = new FlowLayoutPanel();
            AddProduct = new Button();
            Photo = new Label();
            Price = new Label();
            SuspendLayout();
            // 
            // ProductName
            // 
            ProductName.AutoSize = true;
            ProductName.Location = new Point(121, 56);
            ProductName.Name = "ProductName";
            ProductName.Size = new Size(39, 15);
            ProductName.TabIndex = 0;
            ProductName.Text = "Назва";
            ProductName.Click += label1_Click;
            // 
            // Type
            // 
            Type.AutoSize = true;
            Type.Location = new Point(121, 304);
            Type.Name = "Type";
            Type.Size = new Size(27, 15);
            Type.TabIndex = 3;
            Type.Text = "Тип";
            // 
            // DateExpire
            // 
            DateExpire.AutoSize = true;
            DateExpire.Location = new Point(90, 404);
            DateExpire.Name = "DateExpire";
            DateExpire.Size = new Size(114, 15);
            DateExpire.TabIndex = 4;
            DateExpire.Text = "Термін придатності";
            // 
            // Calories
            // 
            Calories.AutoSize = true;
            Calories.Location = new Point(121, 478);
            Calories.Name = "Calories";
            Calories.Size = new Size(47, 15);
            Calories.TabIndex = 5;
            Calories.Text = "Калорії";
            // 
            // NameText
            // 
            NameText.Location = new Point(62, 74);
            NameText.Name = "NameText";
            NameText.Size = new Size(165, 23);
            NameText.TabIndex = 6;
            // 
            // CaloriesText
            // 
            CaloriesText.Location = new Point(62, 496);
            CaloriesText.Name = "CaloriesText";
            CaloriesText.Size = new Size(165, 23);
            CaloriesText.TabIndex = 7;
            // 
            // PriceText
            // 
            PriceText.Location = new Point(62, 242);
            PriceText.Name = "PriceText";
            PriceText.Size = new Size(165, 23);
            PriceText.TabIndex = 8;
            // 
            // PhotoText
            // 
            PhotoText.Location = new Point(62, 157);
            PhotoText.Name = "PhotoText";
            PhotoText.Size = new Size(165, 23);
            PhotoText.TabIndex = 9;
            // 
            // Fruits
            // 
            Fruits.AutoSize = true;
            Fruits.Location = new Point(90, 322);
            Fruits.Name = "Fruits";
            Fruits.Size = new Size(65, 19);
            Fruits.TabIndex = 10;
            Fruits.TabStop = true;
            Fruits.Text = "Фрукти";
            Fruits.UseVisualStyleBackColor = true;
            // 
            // Vegetables
            // 
            Vegetables.AutoSize = true;
            Vegetables.Location = new Point(90, 347);
            Vegetables.Name = "Vegetables";
            Vegetables.Size = new Size(57, 19);
            Vegetables.TabIndex = 11;
            Vegetables.TabStop = true;
            Vegetables.Text = "Овочі";
            Vegetables.UseVisualStyleBackColor = true;
            // 
            // DateExpireCombo
            // 
            DateExpireCombo.FormattingEnabled = true;
            DateExpireCombo.Items.AddRange(new object[] { "Понеділок", "Вівторок", "Середа", "Четвер", "П'ятниця", "Субота", "Неділя" });
            DateExpireCombo.Location = new Point(62, 422);
            DateExpireCombo.Name = "DateExpireCombo";
            DateExpireCombo.Size = new Size(165, 23);
            DateExpireCombo.TabIndex = 12;
            // 
            // ProductsPanel
            // 
            ProductsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ProductsPanel.AutoScroll = true;
            ProductsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ProductsPanel.Location = new Point(299, 56);
            ProductsPanel.Name = "ProductsPanel";
            ProductsPanel.RightToLeft = RightToLeft.No;
            ProductsPanel.Size = new Size(776, 463);
            ProductsPanel.TabIndex = 13;
            // 
            // AddProduct
            // 
            AddProduct.Location = new Point(62, 566);
            AddProduct.Name = "AddProduct";
            AddProduct.Size = new Size(165, 23);
            AddProduct.TabIndex = 14;
            AddProduct.Text = "Додати продукт";
            AddProduct.UseVisualStyleBackColor = true;
            AddProduct.Click += AddProduct_Click;
            // 
            // Photo
            // 
            Photo.AutoSize = true;
            Photo.Location = new Point(121, 139);
            Photo.Name = "Photo";
            Photo.Size = new Size(35, 15);
            Photo.TabIndex = 17;
            Photo.Text = "Фото";
            // 
            // Price
            // 
            Price.AutoSize = true;
            Price.Location = new Point(121, 224);
            Price.Name = "Price";
            Price.Size = new Size(32, 15);
            Price.TabIndex = 18;
            Price.Text = "Ціна";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1117, 644);
            Controls.Add(Price);
            Controls.Add(Photo);
            Controls.Add(AddProduct);
            Controls.Add(ProductsPanel);
            Controls.Add(DateExpireCombo);
            Controls.Add(Vegetables);
            Controls.Add(Fruits);
            Controls.Add(PhotoText);
            Controls.Add(PriceText);
            Controls.Add(CaloriesText);
            Controls.Add(NameText);
            Controls.Add(Calories);
            Controls.Add(DateExpire);
            Controls.Add(Type);
            Controls.Add(ProductName);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ProductName;
        private Label Type;
        private Label DateExpire;
        private Label Calories;
        private TextBox NameText;
        private TextBox CaloriesText;
        private TextBox PriceText;
        private TextBox PhotoText;
        private RadioButton Fruits;
        private RadioButton Vegetables;
        private ComboBox DateExpireCombo;
        private FlowLayoutPanel ProductsPanel;
        private Button AddProduct;
        private Label Photo;
        private Label Price;
    }
}
