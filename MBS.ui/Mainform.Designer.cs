namespace MBS_Add_in
{
    partial class Mainform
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            ListViewItem listViewItem1 = new ListViewItem("");
            ListViewItem listViewItem2 = new ListViewItem("");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mainform));
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            Modulequantity = new DataGridView();
            ModulesQuarity = new DataGridViewTextBoxColumn();
            Inmodel = new DataGridViewTextBoxColumn();
            Selected = new DataGridViewTextBoxColumn();
            Assign = new DataGridViewCheckBoxColumn();
            Check = new DataGridViewCheckBoxColumn();
            availableModuleTable = new DataGridView();
            module_id = new DataGridViewTextBoxColumn();
            module_type_id = new DataGridViewTextBoxColumn();
            production_year = new DataGridViewTextBoxColumn();
            production_date = new DataGridViewTextBoxColumn();
            status = new DataGridViewTextBoxColumn();
            LocationID = new DataGridViewTextBoxColumn();
            last_update = new DataGridViewTextBoxColumn();
            last_update_by = new DataGridViewTextBoxColumn();
            installation_date = new DataGridViewTextBoxColumn();
            disassembly_date = new DataGridViewTextBoxColumn();
            use_period = new DataGridViewTextBoxColumn();
            carbon_credits = new DataGridViewTextBoxColumn();
            carbon_loads = new DataGridViewTextBoxColumn();
            Select = new DataGridViewCheckBoxColumn();
            label3 = new Label();
            label4 = new Label();
            groupBox1 = new GroupBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            CL = new ListView();
            CC = new ListView();
            Logo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Modulequantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)availableModuleTable).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Logo).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonFace;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Cursor = Cursors.Hand;
            label1.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 59);
            label1.Name = "label1";
            label1.Size = new Size(90, 19);
            label1.TabIndex = 0;
            label1.Text = "New Project";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Cursor = Cursors.Hand;
            label2.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(141, 59);
            label2.Name = "label2";
            label2.Size = new Size(87, 19);
            label2.TabIndex = 1;
            label2.Text = "End Project";
            label2.Click += label2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(183, 134);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(75, 29);
            button1.TabIndex = 2;
            button1.Text = "Confirm";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Modulequantity
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Modulequantity.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            Modulequantity.BackgroundColor = SystemColors.Control;
            Modulequantity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Modulequantity.Columns.AddRange(new DataGridViewColumn[] { ModulesQuarity, Inmodel, Selected, Assign, Check });
            Modulequantity.Location = new Point(7, 104);
            Modulequantity.Margin = new Padding(3, 4, 3, 4);
            Modulequantity.Name = "Modulequantity";
            Modulequantity.RowTemplate.Height = 23;
            Modulequantity.Size = new Size(534, 170);
            Modulequantity.TabIndex = 3;
            Modulequantity.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ModulesQuarity
            // 
            ModulesQuarity.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ModulesQuarity.DividerWidth = 1;
            ModulesQuarity.HeaderText = "Module Type";
            ModulesQuarity.MinimumWidth = 10;
            ModulesQuarity.Name = "ModulesQuarity";
            ModulesQuarity.ReadOnly = true;
            ModulesQuarity.Resizable = DataGridViewTriState.True;
            // 
            // Inmodel
            // 
            Inmodel.DividerWidth = 1;
            Inmodel.HeaderText = "In Model";
            Inmodel.Name = "Inmodel";
            Inmodel.ReadOnly = true;
            // 
            // Selected
            // 
            Selected.DividerWidth = 1;
            Selected.HeaderText = "Selected";
            Selected.Name = "Selected";
            Selected.ReadOnly = true;
            // 
            // Assign
            // 
            Assign.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            Assign.DividerWidth = 1;
            Assign.FlatStyle = FlatStyle.Popup;
            Assign.HeaderText = "Assign";
            Assign.Name = "Assign";
            Assign.Resizable = DataGridViewTriState.True;
            Assign.SortMode = DataGridViewColumnSortMode.Automatic;
            Assign.Width = 68;
            // 
            // Check
            // 
            Check.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Check.DividerWidth = 1;
            Check.FlatStyle = FlatStyle.Popup;
            Check.HeaderText = "Check";
            Check.Name = "Check";
            Check.Resizable = DataGridViewTriState.True;
            Check.SortMode = DataGridViewColumnSortMode.Automatic;
            Check.Width = 50;
            // 
            // availableModuleTable
            // 
            availableModuleTable.AllowUserToAddRows = false;
            availableModuleTable.AllowUserToDeleteRows = false;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            availableModuleTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            availableModuleTable.BackgroundColor = SystemColors.ButtonHighlight;
            availableModuleTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            availableModuleTable.Columns.AddRange(new DataGridViewColumn[] { module_id, module_type_id, production_year, production_date, status, LocationID, last_update, last_update_by, installation_date, disassembly_date, use_period, carbon_credits, carbon_loads, Select });
            availableModuleTable.Location = new Point(7, 336);
            availableModuleTable.Margin = new Padding(3, 4, 3, 4);
            availableModuleTable.Name = "availableModuleTable";
            availableModuleTable.ReadOnly = true;
            availableModuleTable.RowTemplate.DefaultCellStyle.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            availableModuleTable.RowTemplate.Height = 23;
            availableModuleTable.RowTemplate.Resizable = DataGridViewTriState.False;
            availableModuleTable.Size = new Size(1400, 343);
            availableModuleTable.TabIndex = 3;
            availableModuleTable.CellContentClick += dataGridView1_CellContentClick;
            // 
            // module_id
            // 
            module_id.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            module_id.FillWeight = 20F;
            module_id.HeaderText = "Module ID";
            module_id.MinimumWidth = 10;
            module_id.Name = "module_id";
            module_id.ReadOnly = true;
            module_id.Resizable = DataGridViewTriState.True;
            module_id.Width = 80;
            // 
            // module_type_id
            // 
            module_type_id.DividerWidth = 1;
            module_type_id.HeaderText = "Module Type";
            module_type_id.Name = "module_type_id";
            module_type_id.ReadOnly = true;
            // 
            // production_year
            // 
            production_year.DividerWidth = 1;
            production_year.HeaderText = "Production Year";
            production_year.Name = "production_year";
            production_year.ReadOnly = true;
            // 
            // production_date
            // 
            production_date.HeaderText = "Production Date";
            production_date.Name = "production_date";
            production_date.ReadOnly = true;
            // 
            // status
            // 
            status.DividerWidth = 1;
            status.HeaderText = "Status";
            status.Name = "status";
            status.ReadOnly = true;
            status.Resizable = DataGridViewTriState.True;
            status.Width = 50;
            // 
            // LocationID
            // 
            LocationID.HeaderText = "Location ID";
            LocationID.Name = "LocationID";
            LocationID.ReadOnly = true;
            // 
            // last_update
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.Format = "d";
            dataGridViewCellStyle3.NullValue = null;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            last_update.DefaultCellStyle = dataGridViewCellStyle3;
            last_update.HeaderText = "Last Update";
            last_update.Name = "last_update";
            last_update.ReadOnly = true;
            last_update.Width = 120;
            // 
            // last_update_by
            // 
            last_update_by.HeaderText = "Last Update By";
            last_update_by.Name = "last_update_by";
            last_update_by.ReadOnly = true;
            // 
            // installation_date
            // 
            installation_date.HeaderText = "Installation Date";
            installation_date.Name = "installation_date";
            installation_date.ReadOnly = true;
            // 
            // disassembly_date
            // 
            disassembly_date.HeaderText = "Disassembly Date";
            disassembly_date.Name = "disassembly_date";
            disassembly_date.ReadOnly = true;
            // 
            // use_period
            // 
            use_period.HeaderText = "Use Period";
            use_period.Name = "use_period";
            use_period.ReadOnly = true;
            // 
            // carbon_credits
            // 
            carbon_credits.HeaderText = "Carbon Credits";
            carbon_credits.Name = "carbon_credits";
            carbon_credits.ReadOnly = true;
            // 
            // carbon_loads
            // 
            carbon_loads.HeaderText = "Carbon Loads";
            carbon_loads.Name = "carbon_loads";
            carbon_loads.ReadOnly = true;
            // 
            // Select
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.NullValue = false;
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(255, 224, 192);
            Select.DefaultCellStyle = dataGridViewCellStyle4;
            Select.HeaderText = "Select";
            Select.Name = "Select";
            Select.ReadOnly = true;
            Select.Resizable = DataGridViewTriState.True;
            Select.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ButtonHighlight;
            label3.BorderStyle = BorderStyle.FixedSingle;
            label3.Cursor = Cursors.Hand;
            label3.FlatStyle = FlatStyle.System;
            label3.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(14, 296);
            label3.Name = "label3";
            label3.Size = new Size(132, 19);
            label3.TabIndex = 0;
            label3.Text = "Available Modules";
            label3.Click += label1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ButtonHighlight;
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.Cursor = Cursors.Hand;
            label4.FlatStyle = FlatStyle.System;
            label4.Font = new Font("Times New Roman", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(192, 296);
            label4.Name = "label4";
            label4.Size = new Size(219, 19);
            label4.TabIndex = 1;
            label4.Text = "Selected and Assigned Modules";
            label4.Click += label2_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(CL);
            groupBox1.Controls.Add(CC);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(547, 104);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(313, 170);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Total Carbon";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.Menu;
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(22, 75);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(97, 18);
            textBox2.TabIndex = 4;
            textBox2.Text = "Carbon Loads:";
            textBox2.TextChanged += textBox1_TextChanged_1;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Menu;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Times New Roman", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(22, 36);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(97, 18);
            textBox1.TabIndex = 4;
            textBox1.Text = "Carbon Credits:";
            textBox1.TextChanged += textBox1_TextChanged_1;
            // 
            // CL
            // 
            CL.Items.AddRange(new ListViewItem[] { listViewItem1 });
            CL.Location = new Point(125, 75);
            CL.Margin = new Padding(3, 4, 3, 4);
            CL.Name = "CL";
            CL.Size = new Size(133, 30);
            CL.TabIndex = 3;
            CL.UseCompatibleStateImageBehavior = false;
            CL.SelectedIndexChanged += CL_SelectedIndexChanged;
            // 
            // CC
            // 
            CC.Items.AddRange(new ListViewItem[] { listViewItem2 });
            CC.Location = new Point(125, 36);
            CC.Margin = new Padding(3, 4, 3, 4);
            CC.Name = "CC";
            CC.Size = new Size(133, 30);
            CC.TabIndex = 3;
            CC.UseCompatibleStateImageBehavior = false;
            // 
            // Logo
            // 
            Logo.ErrorImage = (Image)resources.GetObject("Logo.ErrorImage");
            Logo.InitialImage = (Image)resources.GetObject("Logo.InitialImage");
            Logo.Location = new Point(866, 112);
            Logo.Margin = new Padding(3, 4, 3, 4);
            Logo.Name = "Logo";
            Logo.Size = new Size(132, 129);
            Logo.SizeMode = PictureBoxSizeMode.AutoSize;
            Logo.TabIndex = 5;
            Logo.TabStop = false;
            Logo.Click += Logo_Click;
            // 
            // Mainform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1414, 692);
            Controls.Add(Logo);
            Controls.Add(groupBox1);
            Controls.Add(availableModuleTable);
            Controls.Add(Modulequantity);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            ImeMode = ImeMode.Off;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Mainform";
            Text = "MBS ";
            Load += Mainform_Load;
            ((System.ComponentModel.ISupportInitialize)Modulequantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)availableModuleTable).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Logo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView Modulequantity;
        private System.Windows.Forms.DataGridView availableModuleTable;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListView CL;
        private System.Windows.Forms.ListView CC;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.PictureBox Logo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ModulesQuarity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Inmodel;
        private System.Windows.Forms.DataGridViewTextBoxColumn Selected;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Assign;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Check;
        private DataGridViewTextBoxColumn module_id;
        private DataGridViewTextBoxColumn module_type_id;
        private DataGridViewTextBoxColumn production_year;
        private DataGridViewTextBoxColumn production_date;
        private DataGridViewTextBoxColumn status;
        private DataGridViewTextBoxColumn LocationID;
        private DataGridViewTextBoxColumn last_update;
        private DataGridViewTextBoxColumn last_update_by;
        private DataGridViewTextBoxColumn installation_date;
        private DataGridViewTextBoxColumn disassembly_date;
        private DataGridViewTextBoxColumn use_period;
        private DataGridViewTextBoxColumn carbon_credits;
        private DataGridViewTextBoxColumn carbon_loads;
        private DataGridViewCheckBoxColumn Select;
    }
}

