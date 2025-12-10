namespace cs_ivde6f_eresznye
{
    partial class BikeUserControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            productSkDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            brandIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryFkDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            categoryBindingSource = new BindingSource(components);
            modelYearDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            listPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            brandDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            categoryFkNavigationDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            orderItemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            stocksDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productBindingSource = new BindingSource(components);
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            listBox1 = new ListBox();
            textBox1 = new TextBox();
            Del = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { productSkDataGridViewTextBoxColumn, productNameDataGridViewTextBoxColumn, brandIdDataGridViewTextBoxColumn, categoryFkDataGridViewTextBoxColumn, modelYearDataGridViewTextBoxColumn, listPriceDataGridViewTextBoxColumn, brandDataGridViewTextBoxColumn, categoryFkNavigationDataGridViewTextBoxColumn, orderItemsDataGridViewTextBoxColumn, stocksDataGridViewTextBoxColumn });
            dataGridView1.DataSource = productBindingSource;
            dataGridView1.Location = new Point(179, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(759, 427);
            dataGridView1.TabIndex = 0;
            // 
            // productSkDataGridViewTextBoxColumn
            // 
            productSkDataGridViewTextBoxColumn.DataPropertyName = "ProductSk";
            productSkDataGridViewTextBoxColumn.HeaderText = "ProductSk";
            productSkDataGridViewTextBoxColumn.Name = "productSkDataGridViewTextBoxColumn";
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            productNameDataGridViewTextBoxColumn.HeaderText = "ProductName";
            productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            // 
            // brandIdDataGridViewTextBoxColumn
            // 
            brandIdDataGridViewTextBoxColumn.DataPropertyName = "BrandId";
            brandIdDataGridViewTextBoxColumn.HeaderText = "BrandId";
            brandIdDataGridViewTextBoxColumn.Name = "brandIdDataGridViewTextBoxColumn";
            brandIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // categoryFkDataGridViewTextBoxColumn
            // 
            categoryFkDataGridViewTextBoxColumn.DataPropertyName = "CategoryFk";
            categoryFkDataGridViewTextBoxColumn.DataSource = categoryBindingSource;
            categoryFkDataGridViewTextBoxColumn.DisplayMember = "CategoryName";
            categoryFkDataGridViewTextBoxColumn.HeaderText = "CategoryFk";
            categoryFkDataGridViewTextBoxColumn.Name = "categoryFkDataGridViewTextBoxColumn";
            categoryFkDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            categoryFkDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            categoryFkDataGridViewTextBoxColumn.ValueMember = "CategorySk";
            // 
            // categoryBindingSource
            // 
            categoryBindingSource.DataSource = typeof(Models.Category);
            // 
            // modelYearDataGridViewTextBoxColumn
            // 
            modelYearDataGridViewTextBoxColumn.DataPropertyName = "ModelYear";
            modelYearDataGridViewTextBoxColumn.HeaderText = "ModelYear";
            modelYearDataGridViewTextBoxColumn.Name = "modelYearDataGridViewTextBoxColumn";
            // 
            // listPriceDataGridViewTextBoxColumn
            // 
            listPriceDataGridViewTextBoxColumn.DataPropertyName = "ListPrice";
            listPriceDataGridViewTextBoxColumn.HeaderText = "ListPrice";
            listPriceDataGridViewTextBoxColumn.Name = "listPriceDataGridViewTextBoxColumn";
            // 
            // brandDataGridViewTextBoxColumn
            // 
            brandDataGridViewTextBoxColumn.DataPropertyName = "Brand";
            brandDataGridViewTextBoxColumn.HeaderText = "Brand";
            brandDataGridViewTextBoxColumn.Name = "brandDataGridViewTextBoxColumn";
            // 
            // categoryFkNavigationDataGridViewTextBoxColumn
            // 
            categoryFkNavigationDataGridViewTextBoxColumn.DataPropertyName = "CategoryFkNavigation";
            categoryFkNavigationDataGridViewTextBoxColumn.DataSource = categoryBindingSource;
            categoryFkNavigationDataGridViewTextBoxColumn.DisplayMember = "CategoryName";
            categoryFkNavigationDataGridViewTextBoxColumn.HeaderText = "CategoryFkNavigation";
            categoryFkNavigationDataGridViewTextBoxColumn.Name = "categoryFkNavigationDataGridViewTextBoxColumn";
            categoryFkNavigationDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            categoryFkNavigationDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            categoryFkNavigationDataGridViewTextBoxColumn.ValueMember = "CategorySk";
            categoryFkNavigationDataGridViewTextBoxColumn.Visible = false;
            // 
            // orderItemsDataGridViewTextBoxColumn
            // 
            orderItemsDataGridViewTextBoxColumn.DataPropertyName = "OrderItems";
            orderItemsDataGridViewTextBoxColumn.HeaderText = "OrderItems";
            orderItemsDataGridViewTextBoxColumn.Name = "orderItemsDataGridViewTextBoxColumn";
            orderItemsDataGridViewTextBoxColumn.Visible = false;
            // 
            // stocksDataGridViewTextBoxColumn
            // 
            stocksDataGridViewTextBoxColumn.DataPropertyName = "Stocks";
            stocksDataGridViewTextBoxColumn.HeaderText = "Stocks";
            stocksDataGridViewTextBoxColumn.Name = "stocksDataGridViewTextBoxColumn";
            // 
            // productBindingSource
            // 
            productBindingSource.DataSource = typeof(Models.Product);
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // listBox1
            // 
            listBox1.DataSource = productBindingSource;
            listBox1.DisplayMember = "ProductName";
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(3, 53);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(162, 319);
            listBox1.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(3, 24);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Search name";
            textBox1.Size = new Size(162, 23);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // Del
            // 
            Del.BackColor = Color.Red;
            Del.ForeColor = Color.Azure;
            Del.Location = new Point(3, 378);
            Del.Name = "Del";
            Del.Size = new Size(162, 39);
            Del.TabIndex = 3;
            Del.Text = "Delete current";
            Del.UseVisualStyleBackColor = false;
            Del.Click += Del_Click;
            // 
            // BikeUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Del);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Controls.Add(dataGridView1);
            Name = "BikeUserControl";
            Size = new Size(938, 427);
            Load += BikeUserControl_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource productBindingSource;
        private BindingSource categoryBindingSource;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private ListBox listBox1;
        private TextBox textBox1;
        private DataGridViewTextBoxColumn productSkDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn brandIdDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn categoryFkDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn modelYearDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn listPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn brandDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn categoryFkNavigationDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn orderItemsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn stocksDataGridViewTextBoxColumn;
        private Button Del;
    }
}
