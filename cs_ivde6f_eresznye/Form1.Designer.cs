namespace cs_ivde6f_eresznye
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
            panel1 = new Panel();
            buttonBike = new Button();
            buttonBrand = new Button();
            buttonAddBrand = new Button();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Location = new Point(132, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(988, 494);
            panel1.TabIndex = 0;
            // 
            // buttonBike
            // 
            buttonBike.Location = new Point(12, 24);
            buttonBike.Name = "buttonBike";
            buttonBike.Size = new Size(114, 23);
            buttonBike.TabIndex = 1;
            buttonBike.Text = "Show Bikes";
            buttonBike.UseVisualStyleBackColor = true;
            buttonBike.Click += buttonBike_Click;
            // 
            // buttonBrand
            // 
            buttonBrand.Location = new Point(12, 162);
            buttonBrand.Name = "buttonBrand";
            buttonBrand.Size = new Size(114, 23);
            buttonBrand.TabIndex = 2;
            buttonBrand.Text = "Show Brands";
            buttonBrand.UseVisualStyleBackColor = true;
            buttonBrand.Click += buttonBrand_Click;
            // 
            // buttonAddBrand
            // 
            buttonAddBrand.Location = new Point(12, 191);
            buttonAddBrand.Name = "buttonAddBrand";
            buttonAddBrand.Size = new Size(114, 23);
            buttonAddBrand.TabIndex = 3;
            buttonAddBrand.Text = "Add a new Brand";
            buttonAddBrand.UseVisualStyleBackColor = true;
            buttonAddBrand.Click += buttonAddBrand_Click;
            // 
            // button1
            // 
            button1.Location = new Point(12, 351);
            button1.Name = "button1";
            button1.Size = new Size(114, 23);
            button1.TabIndex = 4;
            button1.Text = "Show customers";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(12, 453);
            button2.Name = "button2";
            button2.Size = new Size(114, 23);
            button2.TabIndex = 5;
            button2.Text = "Show stock";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1132, 518);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(buttonAddBrand);
            Controls.Add(buttonBrand);
            Controls.Add(buttonBike);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button buttonBike;
        private Button buttonBrand;
        private Button buttonAddBrand;
        private Button button1;
        private Button button2;
    }
}
