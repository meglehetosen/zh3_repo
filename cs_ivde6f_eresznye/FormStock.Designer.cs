namespace cs_ivde6f_eresznye
{
    partial class FormStock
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            storeSkDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            storeBindingSource = new BindingSource(components);
            productFkDataGridViewTextBoxColumn = new DataGridViewComboBoxColumn();
            productBindingSource = new BindingSource(components);
            quantityDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            productFkNavigationDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            storeSkNavigationDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            stockBindingSource = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)storeBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)stockBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { storeSkDataGridViewTextBoxColumn, productFkDataGridViewTextBoxColumn, quantityDataGridViewTextBoxColumn, productFkNavigationDataGridViewTextBoxColumn, storeSkNavigationDataGridViewTextBoxColumn });
            dataGridView1.DataSource = stockBindingSource;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(800, 450);
            dataGridView1.TabIndex = 0;
            // 
            // storeSkDataGridViewTextBoxColumn
            // 
            storeSkDataGridViewTextBoxColumn.DataPropertyName = "StoreSk";
            storeSkDataGridViewTextBoxColumn.DataSource = storeBindingSource;
            storeSkDataGridViewTextBoxColumn.DisplayMember = "StoreName";
            storeSkDataGridViewTextBoxColumn.HeaderText = "StoreSk";
            storeSkDataGridViewTextBoxColumn.Name = "storeSkDataGridViewTextBoxColumn";
            storeSkDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            storeSkDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            storeSkDataGridViewTextBoxColumn.ValueMember = "StoreSk";
            // 
            // storeBindingSource
            // 
            storeBindingSource.DataSource = typeof(Models.Store);
            // 
            // productFkDataGridViewTextBoxColumn
            // 
            productFkDataGridViewTextBoxColumn.DataPropertyName = "ProductFk";
            productFkDataGridViewTextBoxColumn.DataSource = productBindingSource;
            productFkDataGridViewTextBoxColumn.DisplayMember = "ProductName";
            productFkDataGridViewTextBoxColumn.HeaderText = "ProductFk";
            productFkDataGridViewTextBoxColumn.Name = "productFkDataGridViewTextBoxColumn";
            productFkDataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            productFkDataGridViewTextBoxColumn.SortMode = DataGridViewColumnSortMode.Automatic;
            productFkDataGridViewTextBoxColumn.ValueMember = "ProductSk";
            // 
            // productBindingSource
            // 
            productBindingSource.DataSource = typeof(Models.Product);
            // 
            // quantityDataGridViewTextBoxColumn
            // 
            quantityDataGridViewTextBoxColumn.DataPropertyName = "Quantity";
            quantityDataGridViewTextBoxColumn.HeaderText = "Quantity";
            quantityDataGridViewTextBoxColumn.Name = "quantityDataGridViewTextBoxColumn";
            // 
            // productFkNavigationDataGridViewTextBoxColumn
            // 
            productFkNavigationDataGridViewTextBoxColumn.DataPropertyName = "ProductFkNavigation";
            productFkNavigationDataGridViewTextBoxColumn.HeaderText = "ProductFkNavigation";
            productFkNavigationDataGridViewTextBoxColumn.Name = "productFkNavigationDataGridViewTextBoxColumn";
            productFkNavigationDataGridViewTextBoxColumn.Visible = false;
            // 
            // storeSkNavigationDataGridViewTextBoxColumn
            // 
            storeSkNavigationDataGridViewTextBoxColumn.DataPropertyName = "StoreSkNavigation";
            storeSkNavigationDataGridViewTextBoxColumn.HeaderText = "StoreSkNavigation";
            storeSkNavigationDataGridViewTextBoxColumn.Name = "storeSkNavigationDataGridViewTextBoxColumn";
            storeSkNavigationDataGridViewTextBoxColumn.Visible = false;
            // 
            // stockBindingSource
            // 
            stockBindingSource.DataSource = typeof(Models.Stock);
            // 
            // FormStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Name = "FormStock";
            Text = "FormStock";
            Load += FormStock_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)storeBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)stockBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private BindingSource storeBindingSource;
        private BindingSource stockBindingSource;
        private BindingSource productBindingSource;
        private DataGridViewComboBoxColumn storeSkDataGridViewTextBoxColumn;
        private DataGridViewComboBoxColumn productFkDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn quantityDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn productFkNavigationDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn storeSkNavigationDataGridViewTextBoxColumn;
    }
}