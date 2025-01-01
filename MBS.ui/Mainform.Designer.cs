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
            ListViewItem listViewItem1 = new ListViewItem("");
            ListViewItem listViewItem2 = new ListViewItem("");
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mainform));
            button1 = new Button();
            Modulequantity = new DataGridView();
            ModulesQuarity = new DataGridViewTextBoxColumn();
            Inmodel = new DataGridViewTextBoxColumn();
            Selected = new DataGridViewTextBoxColumn();
            Assign = new DataGridViewCheckBoxColumn();
            Check = new DataGridViewCheckBoxColumn();
            groupBox1 = new GroupBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            CL = new ListView();
            CC = new ListView();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            availableModuleTable = new DataGridView();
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
            panel2 = new Panel();
            tabControl2 = new TabControl();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            panel3 = new Panel();
            finishButton = new Button();
            backButton = new Button();
            nextButton = new Button();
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
            ((System.ComponentModel.ISupportInitialize)Modulequantity).BeginInit();
            groupBox1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)availableModuleTable).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)selectedModuleTable).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            tabControl2.SuspendLayout();
            tabPage3.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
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
            Modulequantity.Dock = DockStyle.Bottom;
            Modulequantity.Location = new Point(10, 166);
            Modulequantity.Margin = new Padding(3, 4, 3, 4);
            Modulequantity.Name = "Modulequantity";
            Modulequantity.RowTemplate.Height = 23;
            Modulequantity.Size = new Size(652, 122);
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
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(CL);
            groupBox1.Controls.Add(CC);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(6, 7);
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
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(availableModuleTable);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(10);
            tabPage1.Size = new Size(1372, 275);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Available Modules";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // availableModuleTable
            // 
            availableModuleTable.AllowUserToAddRows = false;
            availableModuleTable.AllowUserToDeleteRows = false;
            availableModuleTable.AllowUserToResizeColumns = false;
            availableModuleTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            availableModuleTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            availableModuleTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            availableModuleTable.BackgroundColor = SystemColors.ButtonHighlight;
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
            // tabPage2
            // 
            tabPage2.Controls.Add(selectedModuleTable);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(10);
            tabPage2.Size = new Size(1372, 275);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Selected and Assigned Modules";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // selectedModuleTable
            // 
            selectedModuleTable.AllowUserToAddRows = false;
            selectedModuleTable.AllowUserToDeleteRows = false;
            selectedModuleTable.AllowUserToResizeColumns = false;
            selectedModuleTable.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectedModuleTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            selectedModuleTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            selectedModuleTable.BackgroundColor = SystemColors.ButtonHighlight;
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
            dataGridViewCheckBoxColumn1.HeaderText = "Select";
            dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            dataGridViewCheckBoxColumn1.Width = 44;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.Controls.Add(Modulequantity);
            panel1.Location = new Point(7, 13);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(672, 298);
            panel1.TabIndex = 9;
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
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(groupBox1);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(694, 250);
            tabPage3.TabIndex = 0;
            tabPage3.Text = "New Project";
            tabPage3.UseVisualStyleBackColor = true;
            tabPage3.Click += tabPage3_Click;
            // 
            // tabPage4
            // 
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(694, 250);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "End Project";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.Controls.Add(finishButton);
            panel3.Controls.Add(backButton);
            panel3.Controls.Add(nextButton);
            panel3.Controls.Add(tabControl1);
            panel3.Location = new Point(7, 317);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10);
            panel3.Size = new Size(1400, 356);
            panel3.TabIndex = 11;
            // 
            // finishButton
            // 
            finishButton.Enabled = false;
            finishButton.Location = new Point(1267, 318);
            finishButton.Name = "finishButton";
            finishButton.Size = new Size(108, 25);
            finishButton.TabIndex = 9;
            finishButton.Text = "Finish";
            finishButton.UseVisualStyleBackColor = true;
            finishButton.Click += button2_Click;
            // 
            // backButton
            // 
            backButton.Location = new Point(1039, 318);
            backButton.Name = "backButton";
            backButton.Size = new Size(108, 25);
            backButton.TabIndex = 8;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // nextButton
            // 
            nextButton.Location = new Point(1153, 318);
            nextButton.Name = "nextButton";
            nextButton.Size = new Size(108, 25);
            nextButton.TabIndex = 8;
            nextButton.Text = "Next";
            nextButton.UseVisualStyleBackColor = true;
            nextButton.Click += nextButton_Click;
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
            module_id.Width = 87;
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
            // Mainform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1417, 685);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel3);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            ImeMode = ImeMode.Off;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Mainform";
            Padding = new Padding(10);
            Text = "MBS ";
            Load += Mainform_Load;
            ((System.ComponentModel.ISupportInitialize)Modulequantity).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)availableModuleTable).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)selectedModuleTable).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            tabControl2.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView Modulequantity;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListView CL;
        private System.Windows.Forms.ListView CC;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ModulesQuarity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Inmodel;
        private System.Windows.Forms.DataGridViewTextBoxColumn Selected;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Assign;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Check;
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
        private Button finishButton;
        private DataGridView selectedModuleTable;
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
    }
}

