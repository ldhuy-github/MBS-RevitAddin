namespace MBS.ui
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mainform));
            button1 = new Button();
            moduleQuantity = new DataGridView();
            moduleType = new DataGridViewTextBoxColumn();
            Inmodel = new DataGridViewTextBoxColumn();
            selected = new DataGridViewTextBoxColumn();
            Assign = new DataGridViewTextBoxColumn();
            Check = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            button5 = new Button();
            button2 = new Button();
            projectInformationLayout = new TableLayoutPanel();
            label15 = new Label();
            label13 = new Label();
            label11 = new Label();
            label1 = new Label();
            label2 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label7 = new Label();
            textBox1 = new TextBox();
            label5 = new Label();
            label3 = new Label();
            label6 = new Label();
            label4 = new Label();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            availableModuleTable = new DataGridView();
            module_id = new DataGridViewTextBoxColumn();
            module_type_id = new DataGridViewTextBoxColumn();
            production_year = new DataGridViewTextBoxColumn();
            production_date = new DataGridViewTextBoxColumn();
            status = new DataGridViewTextBoxColumn();
            location_id = new DataGridViewTextBoxColumn();
            last_update = new DataGridViewTextBoxColumn();
            last_updated_by = new DataGridViewTextBoxColumn();
            installation_date = new DataGridViewTextBoxColumn();
            disassembly_date = new DataGridViewTextBoxColumn();
            use_period = new DataGridViewTextBoxColumn();
            carbon_credits = new DataGridViewTextBoxColumn();
            carbon_loads = new DataGridViewTextBoxColumn();
            select = new DataGridViewCheckBoxColumn();
            tabPage2 = new TabPage();
            selectedModuleTable = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            dataGridViewCheckBoxColumn1 = new DataGridViewCheckBoxColumn();
            panel1 = new Panel();
            groupBox2 = new GroupBox();
            panel2 = new Panel();
            tabControl2 = new TabControl();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            button4 = new Button();
            button3 = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            label12 = new Label();
            textBox2 = new TextBox();
            label14 = new Label();
            label16 = new Label();
            label17 = new Label();
            label18 = new Label();
            label19 = new Label();
            panel3 = new Panel();
            progressBar1 = new ProgressBar();
            loadButton = new Button();
            applyButton = new Button();
            backButton = new Button();
            nextButton = new Button();
            ((System.ComponentModel.ISupportInitialize)moduleQuantity).BeginInit();
            groupBox1.SuspendLayout();
            projectInformationLayout.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)availableModuleTable).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)selectedModuleTable).BeginInit();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel2.SuspendLayout();
            tabControl2.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.Location = new Point(565, 195);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(100, 25);
            button1.TabIndex = 2;
            button1.Text = "End Project";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // moduleQuantity
            // 
            moduleQuantity.AllowUserToAddRows = false;
            moduleQuantity.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            moduleQuantity.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            moduleQuantity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            moduleQuantity.BackgroundColor = SystemColors.Control;
            moduleQuantity.BorderStyle = BorderStyle.Fixed3D;
            moduleQuantity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            moduleQuantity.Columns.AddRange(new DataGridViewColumn[] { moduleType, Inmodel, selected, Assign, Check });
            moduleQuantity.Dock = DockStyle.Fill;
            moduleQuantity.Location = new Point(10, 26);
            moduleQuantity.Margin = new Padding(3, 4, 3, 4);
            moduleQuantity.Name = "moduleQuantity";
            moduleQuantity.ReadOnly = true;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            moduleQuantity.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            moduleQuantity.RowTemplate.Height = 23;
            moduleQuantity.Size = new Size(632, 242);
            moduleQuantity.TabIndex = 3;
            moduleQuantity.CellContentClick += dataGridView1_CellContentClick;
            // 
            // moduleType
            // 
            moduleType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            moduleType.DefaultCellStyle = dataGridViewCellStyle2;
            moduleType.DividerWidth = 1;
            moduleType.HeaderText = "Module Type";
            moduleType.MinimumWidth = 10;
            moduleType.Name = "moduleType";
            moduleType.ReadOnly = true;
            moduleType.Resizable = DataGridViewTriState.True;
            // 
            // Inmodel
            // 
            Inmodel.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Inmodel.DividerWidth = 1;
            Inmodel.HeaderText = "In Model";
            Inmodel.Name = "Inmodel";
            Inmodel.ReadOnly = true;
            // 
            // selected
            // 
            selected.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            selected.DividerWidth = 1;
            selected.HeaderText = "Selected";
            selected.Name = "selected";
            selected.ReadOnly = true;
            // 
            // Assign
            // 
            Assign.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Assign.DividerWidth = 1;
            Assign.HeaderText = "Assign";
            Assign.Name = "Assign";
            Assign.ReadOnly = true;
            Assign.Resizable = DataGridViewTriState.True;
            // 
            // Check
            // 
            Check.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Check.DividerWidth = 1;
            Check.HeaderText = "Check";
            Check.Name = "Check";
            Check.ReadOnly = true;
            Check.Resizable = DataGridViewTriState.True;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button5);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(projectInformationLayout);
            groupBox1.Controls.Add(button1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(10, 10);
            groupBox1.Margin = new Padding(0);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(10);
            groupBox1.Size = new Size(674, 230);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Project Information";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button5
            // 
            button5.Location = new Point(10, 195);
            button5.Name = "button5";
            button5.Size = new Size(100, 25);
            button5.TabIndex = 7;
            button5.Text = "Generate GUID";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom;
            button2.Location = new Point(237, 195);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(200, 25);
            button2.TabIndex = 6;
            button2.Text = "Confirm";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // projectInformationLayout
            // 
            projectInformationLayout.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            projectInformationLayout.ColumnCount = 2;
            projectInformationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26.60141F));
            projectInformationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 73.39859F));
            projectInformationLayout.Controls.Add(label15, 1, 1);
            projectInformationLayout.Controls.Add(label13, 0, 1);
            projectInformationLayout.Controls.Add(label11, 1, 5);
            projectInformationLayout.Controls.Add(label1, 1, 0);
            projectInformationLayout.Controls.Add(label2, 0, 0);
            projectInformationLayout.Controls.Add(label8, 0, 6);
            projectInformationLayout.Controls.Add(label9, 0, 5);
            projectInformationLayout.Controls.Add(label10, 1, 6);
            projectInformationLayout.Controls.Add(label7, 0, 4);
            projectInformationLayout.Controls.Add(textBox1, 1, 4);
            projectInformationLayout.Controls.Add(label5, 0, 3);
            projectInformationLayout.Controls.Add(label3, 0, 2);
            projectInformationLayout.Controls.Add(label6, 1, 3);
            projectInformationLayout.Controls.Add(label4, 1, 2);
            projectInformationLayout.Dock = DockStyle.Top;
            projectInformationLayout.Location = new Point(10, 26);
            projectInformationLayout.Margin = new Padding(0);
            projectInformationLayout.Name = "projectInformationLayout";
            projectInformationLayout.Padding = new Padding(1);
            projectInformationLayout.RowCount = 7;
            projectInformationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            projectInformationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            projectInformationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            projectInformationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            projectInformationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            projectInformationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            projectInformationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            projectInformationLayout.Size = new Size(654, 150);
            projectInformationLayout.TabIndex = 5;
            projectInformationLayout.Paint += tableLayoutPanel1_Paint;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Dock = DockStyle.Fill;
            label15.Location = new Point(175, 23);
            label15.Margin = new Padding(0);
            label15.Name = "label15";
            label15.Size = new Size(477, 20);
            label15.TabIndex = 15;
            label15.Text = "CreationGUID";
            label15.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Dock = DockStyle.Fill;
            label13.Location = new Point(2, 23);
            label13.Margin = new Padding(0);
            label13.Name = "label13";
            label13.Size = new Size(172, 20);
            label13.TabIndex = 8;
            label13.Text = "GUID:";
            label13.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Location = new Point(175, 107);
            label11.Margin = new Padding(0);
            label11.Name = "label11";
            label11.Size = new Size(477, 20);
            label11.TabIndex = 14;
            label11.Text = "programatical cell";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(175, 2);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(477, 20);
            label1.TabIndex = 2;
            label1.Text = "project id";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(2, 2);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(172, 20);
            label2.TabIndex = 1;
            label2.Text = "Building ID:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            label2.Click += label2_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Location = new Point(2, 128);
            label8.Margin = new Padding(0);
            label8.Name = "label8";
            label8.Size = new Size(172, 20);
            label8.TabIndex = 10;
            label8.Text = "Total Carbon Loads:";
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Location = new Point(2, 107);
            label9.Margin = new Padding(0);
            label9.Name = "label9";
            label9.Size = new Size(172, 20);
            label9.TabIndex = 11;
            label9.Text = "Total Carbon Credits:";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Fill;
            label10.Location = new Point(175, 128);
            label10.Margin = new Padding(0);
            label10.Name = "label10";
            label10.Size = new Size(477, 20);
            label10.TabIndex = 13;
            label10.Text = "programatical cell";
            label10.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(2, 86);
            label7.Margin = new Padding(0);
            label7.Name = "label7";
            label7.Size = new Size(151, 15);
            label7.TabIndex = 9;
            label7.Text = "Start Date/Installation Date:";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(175, 86);
            textBox1.Margin = new Padding(0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(477, 23);
            textBox1.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(2, 65);
            label5.Margin = new Padding(0);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 7;
            label5.Text = "Location:";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(2, 44);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(89, 15);
            label3.TabIndex = 3;
            label3.Text = "Building Name:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            label3.Click += label3_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(175, 65);
            label6.Margin = new Padding(0);
            label6.Name = "label6";
            label6.Size = new Size(73, 15);
            label6.TabIndex = 8;
            label6.Text = "location text";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(175, 44);
            label4.Margin = new Padding(0);
            label4.Name = "label4";
            label4.Size = new Size(120, 15);
            label4.TabIndex = 6;
            label4.Text = "project full name text";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Top;
            tabControl1.Location = new Point(10, 10);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1380, 303);
            tabControl1.TabIndex = 7;
            tabControl1.Selecting += TabControl1_Selecting;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(availableModuleTable);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(10);
            tabPage1.Size = new Size(1372, 275);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Available Modules from Database";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // availableModuleTable
            // 
            availableModuleTable.AllowUserToAddRows = false;
            availableModuleTable.AllowUserToDeleteRows = false;
            availableModuleTable.AllowUserToResizeColumns = false;
            availableModuleTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            availableModuleTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            availableModuleTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            availableModuleTable.BackgroundColor = SystemColors.ButtonHighlight;
            availableModuleTable.BorderStyle = BorderStyle.Fixed3D;
            availableModuleTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            availableModuleTable.Columns.AddRange(new DataGridViewColumn[] { module_id, module_type_id, production_year, production_date, status, location_id, last_update, last_updated_by, installation_date, disassembly_date, use_period, carbon_credits, carbon_loads, select });
            availableModuleTable.Dock = DockStyle.Fill;
            availableModuleTable.Location = new Point(10, 10);
            availableModuleTable.Margin = new Padding(3, 4, 3, 4);
            availableModuleTable.Name = "availableModuleTable";
            availableModuleTable.RowTemplate.DefaultCellStyle.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            availableModuleTable.RowTemplate.Height = 23;
            availableModuleTable.RowTemplate.Resizable = DataGridViewTriState.False;
            availableModuleTable.Size = new Size(1352, 255);
            availableModuleTable.TabIndex = 4;
            availableModuleTable.CellContentClick += availableModuleTable_CellContentClick;
            // 
            // module_id
            // 
            module_id.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            module_id.FillWeight = 20F;
            module_id.HeaderText = "Module ID";
            module_id.MinimumWidth = 10;
            module_id.Name = "module_id";
            module_id.ReadOnly = true;
            module_id.Resizable = DataGridViewTriState.False;
            module_id.Width = 80;
            // 
            // module_type_id
            // 
            module_type_id.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            module_type_id.DividerWidth = 1;
            module_type_id.HeaderText = "Module Type";
            module_type_id.Name = "module_type_id";
            module_type_id.ReadOnly = true;
            module_type_id.Resizable = DataGridViewTriState.False;
            module_type_id.Width = 95;
            // 
            // production_year
            // 
            production_year.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            production_year.DividerWidth = 1;
            production_year.HeaderText = "Production Year";
            production_year.Name = "production_year";
            production_year.ReadOnly = true;
            production_year.Resizable = DataGridViewTriState.False;
            production_year.Width = 94;
            // 
            // production_date
            // 
            production_date.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            production_date.HeaderText = "Production Date";
            production_date.Name = "production_date";
            production_date.ReadOnly = true;
            production_date.Resizable = DataGridViewTriState.False;
            production_date.Width = 95;
            // 
            // status
            // 
            status.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            status.DividerWidth = 1;
            status.HeaderText = "Status";
            status.Name = "status";
            status.ReadOnly = true;
            status.Resizable = DataGridViewTriState.False;
            status.Width = 94;
            // 
            // location_id
            // 
            location_id.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            location_id.HeaderText = "Location ID";
            location_id.Name = "location_id";
            location_id.ReadOnly = true;
            location_id.Resizable = DataGridViewTriState.False;
            location_id.Width = 95;
            // 
            // last_update
            // 
            last_update.HeaderText = "Last Update";
            last_update.Name = "last_update";
            last_update.ReadOnly = true;
            last_update.Resizable = DataGridViewTriState.False;
            // 
            // last_updated_by
            // 
            last_updated_by.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            last_updated_by.HeaderText = "Last Update By";
            last_updated_by.Name = "last_updated_by";
            last_updated_by.ReadOnly = true;
            last_updated_by.Resizable = DataGridViewTriState.False;
            last_updated_by.Width = 95;
            // 
            // installation_date
            // 
            installation_date.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            installation_date.HeaderText = "Installation Date";
            installation_date.Name = "installation_date";
            installation_date.ReadOnly = true;
            installation_date.Resizable = DataGridViewTriState.False;
            installation_date.Width = 94;
            // 
            // disassembly_date
            // 
            disassembly_date.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            disassembly_date.HeaderText = "Disassembly Date";
            disassembly_date.Name = "disassembly_date";
            disassembly_date.ReadOnly = true;
            disassembly_date.Resizable = DataGridViewTriState.False;
            disassembly_date.Width = 95;
            // 
            // use_period
            // 
            use_period.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            use_period.HeaderText = "Use Period";
            use_period.Name = "use_period";
            use_period.ReadOnly = true;
            use_period.Resizable = DataGridViewTriState.False;
            use_period.Width = 94;
            // 
            // carbon_credits
            // 
            carbon_credits.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            carbon_credits.HeaderText = "Carbon Credits";
            carbon_credits.Name = "carbon_credits";
            carbon_credits.ReadOnly = true;
            carbon_credits.Resizable = DataGridViewTriState.False;
            carbon_credits.Width = 95;
            // 
            // carbon_loads
            // 
            carbon_loads.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            carbon_loads.HeaderText = "Carbon Loads";
            carbon_loads.Name = "carbon_loads";
            carbon_loads.ReadOnly = true;
            carbon_loads.Resizable = DataGridViewTriState.False;
            carbon_loads.Width = 94;
            // 
            // select
            // 
            select.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            select.HeaderText = "Select";
            select.Name = "select";
            select.Width = 44;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(selectedModuleTable);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(10);
            tabPage2.Size = new Size(1372, 275);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Selected and Assigned Modules for Current Project";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // selectedModuleTable
            // 
            selectedModuleTable.AllowUserToAddRows = false;
            selectedModuleTable.AllowUserToDeleteRows = false;
            selectedModuleTable.AllowUserToResizeColumns = false;
            selectedModuleTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectedModuleTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            selectedModuleTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            selectedModuleTable.BackgroundColor = SystemColors.ButtonHighlight;
            selectedModuleTable.BorderStyle = BorderStyle.Fixed3D;
            selectedModuleTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            selectedModuleTable.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, dataGridViewTextBoxColumn12, dataGridViewTextBoxColumn13, dataGridViewCheckBoxColumn1 });
            selectedModuleTable.Dock = DockStyle.Fill;
            selectedModuleTable.Location = new Point(10, 10);
            selectedModuleTable.Margin = new Padding(3, 4, 3, 4);
            selectedModuleTable.Name = "selectedModuleTable";
            selectedModuleTable.RowTemplate.DefaultCellStyle.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectedModuleTable.RowTemplate.Height = 23;
            selectedModuleTable.RowTemplate.Resizable = DataGridViewTriState.False;
            selectedModuleTable.Size = new Size(1352, 255);
            selectedModuleTable.TabIndex = 5;
            selectedModuleTable.CellContentClick += dataGridView1_CellContentClick_2;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            dataGridViewTextBoxColumn1.FillWeight = 20F;
            dataGridViewTextBoxColumn1.HeaderText = "Module ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 10;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn1.Width = 80;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn2.DividerWidth = 1;
            dataGridViewTextBoxColumn2.HeaderText = "Module Type";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn2.Width = 95;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn3.DividerWidth = 1;
            dataGridViewTextBoxColumn3.HeaderText = "Production Year";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn3.Width = 94;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn4.HeaderText = "Production Date";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn4.Width = 95;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn5.DividerWidth = 1;
            dataGridViewTextBoxColumn5.HeaderText = "Status";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn5.Width = 94;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn6.HeaderText = "Location ID";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            dataGridViewTextBoxColumn6.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn6.Width = 95;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Last Update";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn8.HeaderText = "Last Update By";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            dataGridViewTextBoxColumn8.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn8.Width = 95;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn9.HeaderText = "Installation Date";
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            dataGridViewTextBoxColumn9.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn9.Width = 94;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn10.HeaderText = "Disassembly Date";
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            dataGridViewTextBoxColumn10.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn10.Width = 95;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn11.HeaderText = "Use Period";
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.ReadOnly = true;
            dataGridViewTextBoxColumn11.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn11.Width = 94;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn12.HeaderText = "Carbon Credits";
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.ReadOnly = true;
            dataGridViewTextBoxColumn12.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn12.Width = 95;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn13.HeaderText = "Carbon Loads";
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.ReadOnly = true;
            dataGridViewTextBoxColumn13.Resizable = DataGridViewTriState.False;
            dataGridViewTextBoxColumn13.Width = 94;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            dataGridViewCheckBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            dataGridViewCheckBoxColumn1.HeaderText = "Assign";
            dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            dataGridViewCheckBoxColumn1.Width = 48;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.Controls.Add(groupBox2);
            panel1.Location = new Point(7, 13);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(672, 298);
            panel1.TabIndex = 9;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(moduleQuantity);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(10, 10);
            groupBox2.Margin = new Padding(0);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(10);
            groupBox2.Size = new Size(652, 278);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Module Quantity";
            // 
            // panel2
            // 
            panel2.Controls.Add(tabControl2);
            panel2.Location = new Point(685, 13);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(10);
            panel2.Size = new Size(722, 298);
            panel2.TabIndex = 10;
            // 
            // tabControl2
            // 
            tabControl2.Controls.Add(tabPage3);
            tabControl2.Controls.Add(tabPage4);
            tabControl2.Dock = DockStyle.Fill;
            tabControl2.Location = new Point(10, 10);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new Size(702, 278);
            tabControl2.TabIndex = 6;
            tabControl2.Selecting += TabControl2_Selecting;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(groupBox1);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Margin = new Padding(10);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(10);
            tabPage3.Size = new Size(694, 250);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "New Project";
            tabPage3.UseVisualStyleBackColor = true;
            tabPage3.Click += tabPage3_Click;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(button4);
            tabPage4.Controls.Add(button3);
            tabPage4.Controls.Add(tableLayoutPanel1);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(10);
            tabPage4.Size = new Size(694, 250);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "End Project";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button4.Location = new Point(10, 205);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(100, 25);
            button4.TabIndex = 7;
            button4.Text = "Back";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new Point(247, 205);
            button3.Name = "button3";
            button3.Size = new Size(200, 25);
            button3.TabIndex = 8;
            button3.Text = "Confirm";
            button3.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26.60141F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 73.39859F));
            tableLayoutPanel1.Controls.Add(label12, 0, 3);
            tableLayoutPanel1.Controls.Add(textBox2, 1, 0);
            tableLayoutPanel1.Controls.Add(label14, 1, 1);
            tableLayoutPanel1.Controls.Add(label16, 0, 0);
            tableLayoutPanel1.Controls.Add(label17, 0, 1);
            tableLayoutPanel1.Controls.Add(label18, 0, 2);
            tableLayoutPanel1.Controls.Add(label19, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(10, 10);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(1);
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(674, 105);
            tableLayoutPanel1.TabIndex = 7;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Fill;
            label12.Location = new Point(2, 65);
            label12.Margin = new Padding(0);
            label12.Name = "label12";
            label12.Size = new Size(177, 38);
            label12.TabIndex = 14;
            label12.Text = "Impacts beyond current system boudnary:";
            label12.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox2
            // 
            textBox2.Dock = DockStyle.Fill;
            textBox2.Location = new Point(180, 2);
            textBox2.Margin = new Padding(0);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(492, 23);
            textBox2.TabIndex = 13;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Dock = DockStyle.Fill;
            label14.Location = new Point(180, 23);
            label14.Margin = new Padding(0);
            label14.Name = "label14";
            label14.Size = new Size(492, 20);
            label14.TabIndex = 6;
            label14.Text = "storage drop-down list";
            label14.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Dock = DockStyle.Fill;
            label16.Location = new Point(2, 2);
            label16.Margin = new Padding(0);
            label16.Name = "label16";
            label16.Size = new Size(177, 20);
            label16.TabIndex = 1;
            label16.Text = "End Date/Disassembly Date:";
            label16.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Dock = DockStyle.Fill;
            label17.Location = new Point(2, 23);
            label17.Margin = new Padding(0);
            label17.Name = "label17";
            label17.Size = new Size(177, 20);
            label17.TabIndex = 3;
            label17.Text = "Storage ID:";
            label17.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Dock = DockStyle.Fill;
            label18.Location = new Point(2, 44);
            label18.Margin = new Padding(0);
            label18.Name = "label18";
            label18.Size = new Size(177, 20);
            label18.TabIndex = 7;
            label18.Text = "Storage Location:";
            label18.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Dock = DockStyle.Fill;
            label19.Location = new Point(180, 44);
            label19.Margin = new Padding(0);
            label19.Name = "label19";
            label19.Size = new Size(492, 20);
            label19.TabIndex = 8;
            label19.Text = "location text";
            label19.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            panel3.Controls.Add(progressBar1);
            panel3.Controls.Add(loadButton);
            panel3.Controls.Add(applyButton);
            panel3.Controls.Add(backButton);
            panel3.Controls.Add(nextButton);
            panel3.Controls.Add(tabControl1);
            panel3.Location = new Point(7, 316);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10);
            panel3.Size = new Size(1400, 356);
            panel3.TabIndex = 11;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(10, 339);
            progressBar1.MarqueeAnimationSpeed = 30;
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(200, 10);
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.TabIndex = 11;
            progressBar1.Visible = false;
            progressBar1.Click += progressBar1_Click;
            // 
            // loadButton
            // 
            loadButton.Location = new Point(918, 319);
            loadButton.Name = "loadButton";
            loadButton.Size = new Size(150, 25);
            loadButton.TabIndex = 10;
            loadButton.Text = "Load from database";
            loadButton.UseVisualStyleBackColor = true;
            loadButton.Click += refreshButton_Click;
            // 
            // applyButton
            // 
            applyButton.Enabled = false;
            applyButton.Location = new Point(1286, 319);
            applyButton.Name = "applyButton";
            applyButton.Size = new Size(100, 25);
            applyButton.TabIndex = 9;
            applyButton.Text = "Apply";
            applyButton.UseVisualStyleBackColor = true;
            applyButton.Click += applyButton_Click;
            // 
            // backButton
            // 
            backButton.Location = new Point(1074, 319);
            backButton.Name = "backButton";
            backButton.Size = new Size(100, 25);
            backButton.TabIndex = 8;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // nextButton
            // 
            nextButton.Enabled = false;
            nextButton.Location = new Point(1180, 319);
            nextButton.Name = "nextButton";
            nextButton.Size = new Size(100, 25);
            nextButton.TabIndex = 8;
            nextButton.Text = "Next";
            nextButton.UseVisualStyleBackColor = true;
            nextButton.Click += nextButton_Click;
            // 
            // Mainform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1417, 685);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            ImeMode = ImeMode.Off;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Mainform";
            Padding = new Padding(10);
            Text = "MBS ";
            Load += Mainform_Load;
            ((System.ComponentModel.ISupportInitialize)moduleQuantity).EndInit();
            groupBox1.ResumeLayout(false);
            projectInformationLayout.ResumeLayout(false);
            projectInformationLayout.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)availableModuleTable).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)selectedModuleTable).EndInit();
            panel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            tabControl2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView moduleQuantity;
        private System.Windows.Forms.GroupBox groupBox1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView availableModuleTable;
        private TabPage tabPage2;
        private Panel panel1;
        private Panel panel2;
        internal TabControl tabControl2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Panel panel3;
        private Button nextButton;
        private Button backButton;
        private Button applyButton;
        private DataGridView selectedModuleTable;
        private DataGridViewTextBoxColumn moduleType;
        private DataGridViewTextBoxColumn Inmodel;
        private DataGridViewTextBoxColumn selected;
        private DataGridViewTextBoxColumn Assign;
        private DataGridViewTextBoxColumn Check;
        private GroupBox groupBox2;
        private TableLayoutPanel projectInformationLayout;
        private Button loadButton;
        private Label label2;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label11;
        private Label label10;
        private TextBox textBox1;
        private Button button2;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label14;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Button button3;
        private TextBox textBox2;
        private Label label12;
        private DataGridViewTextBoxColumn module_id;
        private DataGridViewTextBoxColumn module_type_id;
        private DataGridViewTextBoxColumn production_year;
        private DataGridViewTextBoxColumn production_date;
        private DataGridViewTextBoxColumn status;
        private DataGridViewTextBoxColumn location_id;
        private DataGridViewTextBoxColumn last_update;
        private DataGridViewTextBoxColumn last_updated_by;
        private DataGridViewTextBoxColumn installation_date;
        private DataGridViewTextBoxColumn disassembly_date;
        private DataGridViewTextBoxColumn use_period;
        private DataGridViewTextBoxColumn carbon_credits;
        private DataGridViewTextBoxColumn carbon_loads;
        private DataGridViewCheckBoxColumn select;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private Button button4;
        private ProgressBar progressBar1;
        private Button button5;
        private Label label15;
        private Label label13;
    }
}

