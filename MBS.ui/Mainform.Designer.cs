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
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Mainform));
            button1 = new Button();
            moduleQuantity = new DataGridView();
            moduleType = new DataGridViewTextBoxColumn();
            Inmodel = new DataGridViewTextBoxColumn();
            selected = new DataGridViewTextBoxColumn();
            Assign = new DataGridViewTextBoxColumn();
            Check = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            projectInfoTable = new DataGridView();
            confirmUse = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            availableModuleTable = new DataGridView();
            moduleId = new DataGridViewTextBoxColumn();
            moduleTypeId = new DataGridViewTextBoxColumn();
            productionDate = new DataGridViewTextBoxColumn();
            status = new DataGridViewTextBoxColumn();
            locationId = new DataGridViewTextBoxColumn();
            useCycle = new DataGridViewTextBoxColumn();
            carbonCredits = new DataGridViewTextBoxColumn();
            carbonLoads = new DataGridViewTextBoxColumn();
            carbon_production_last = new DataGridViewTextBoxColumn();
            carbon_disposal_last = new DataGridViewTextBoxColumn();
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
            dataGridViewCheckBoxColumn1 = new DataGridViewCheckBoxColumn();
            panel1 = new Panel();
            groupBox2 = new GroupBox();
            panel2 = new Panel();
            tabControl2 = new TabControl();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            groupBox3 = new GroupBox();
            endProjectInfoTable = new DataGridView();
            button4 = new Button();
            confirmEnd = new Button();
            panel3 = new Panel();
            lblLastLoadTime = new Label();
            progressBar1 = new ProgressBar();
            loadButton = new Button();
            backButton = new Button();
            nextButton = new Button();
            applyButton = new Button();
            button6 = new Button();
            button7 = new Button();
            panel4 = new Panel();
            ((System.ComponentModel.ISupportInitialize)moduleQuantity).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)projectInfoTable).BeginInit();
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
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)endProjectInfoTable).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.Location = new Point(564, 195);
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
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            moduleQuantity.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            moduleQuantity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            moduleQuantity.BorderStyle = BorderStyle.Fixed3D;
            moduleQuantity.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            moduleQuantity.Columns.AddRange(new DataGridViewColumn[] { moduleType, Inmodel, selected, Assign, Check });
            moduleQuantity.Dock = DockStyle.Fill;
            moduleQuantity.Location = new Point(10, 26);
            moduleQuantity.Margin = new Padding(3, 4, 3, 4);
            moduleQuantity.Name = "moduleQuantity";
            moduleQuantity.ReadOnly = true;
            dataGridViewCellStyle8.BackColor = SystemColors.Control;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            moduleQuantity.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            moduleQuantity.RowTemplate.Height = 23;
            moduleQuantity.Size = new Size(639, 242);
            moduleQuantity.TabIndex = 3;
            moduleQuantity.CellContentClick += dataGridView1_CellContentClick;
            // 
            // moduleType
            // 
            moduleType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            moduleType.DefaultCellStyle = dataGridViewCellStyle7;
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
            groupBox1.Controls.Add(projectInfoTable);
            groupBox1.Controls.Add(confirmUse);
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
            // projectInfoTable
            // 
            projectInfoTable.AllowUserToAddRows = false;
            projectInfoTable.AllowUserToDeleteRows = false;
            projectInfoTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            projectInfoTable.ColumnHeadersVisible = false;
            projectInfoTable.Dock = DockStyle.Top;
            projectInfoTable.Location = new Point(10, 26);
            projectInfoTable.Name = "projectInfoTable";
            projectInfoTable.RowHeadersVisible = false;
            projectInfoTable.RowTemplate.Height = 20;
            projectInfoTable.RowTemplate.Resizable = DataGridViewTriState.False;
            projectInfoTable.Size = new Size(654, 160);
            projectInfoTable.TabIndex = 7;
            projectInfoTable.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // confirmUse
            // 
            confirmUse.Anchor = AnchorStyles.Bottom;
            confirmUse.Location = new Point(237, 195);
            confirmUse.Margin = new Padding(3, 4, 3, 4);
            confirmUse.Name = "confirmUse";
            confirmUse.Size = new Size(200, 25);
            confirmUse.TabIndex = 6;
            confirmUse.Text = "Confirm - Use";
            confirmUse.UseVisualStyleBackColor = true;
            confirmUse.Click += confirmUse_Click;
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
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            availableModuleTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle9;
            availableModuleTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            availableModuleTable.BorderStyle = BorderStyle.Fixed3D;
            availableModuleTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            availableModuleTable.Columns.AddRange(new DataGridViewColumn[] { moduleId, moduleTypeId, productionDate, status, locationId, useCycle, carbonCredits, carbonLoads, carbon_production_last, carbon_disposal_last, select });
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
            // moduleId
            // 
            moduleId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            moduleId.FillWeight = 25F;
            moduleId.HeaderText = "Module ID";
            moduleId.MinimumWidth = 10;
            moduleId.Name = "moduleId";
            moduleId.ReadOnly = true;
            moduleId.Resizable = DataGridViewTriState.False;
            // 
            // moduleTypeId
            // 
            moduleTypeId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            moduleTypeId.DividerWidth = 1;
            moduleTypeId.FillWeight = 35F;
            moduleTypeId.HeaderText = "Module Type";
            moduleTypeId.Name = "moduleTypeId";
            moduleTypeId.ReadOnly = true;
            moduleTypeId.Resizable = DataGridViewTriState.False;
            // 
            // productionDate
            // 
            productionDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            productionDate.FillWeight = 35F;
            productionDate.HeaderText = "Production Date";
            productionDate.Name = "productionDate";
            productionDate.ReadOnly = true;
            productionDate.Resizable = DataGridViewTriState.False;
            // 
            // status
            // 
            status.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            status.DividerWidth = 1;
            status.FillWeight = 35F;
            status.HeaderText = "Status";
            status.Name = "status";
            status.ReadOnly = true;
            status.Resizable = DataGridViewTriState.False;
            // 
            // locationId
            // 
            locationId.HeaderText = "Location ID";
            locationId.Name = "locationId";
            locationId.ReadOnly = true;
            locationId.Resizable = DataGridViewTriState.False;
            // 
            // useCycle
            // 
            useCycle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            useCycle.FillWeight = 25F;
            useCycle.HeaderText = "Use Cycle";
            useCycle.Name = "useCycle";
            useCycle.ReadOnly = true;
            useCycle.Resizable = DataGridViewTriState.False;
            // 
            // carbonCredits
            // 
            carbonCredits.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            carbonCredits.FillWeight = 25F;
            carbonCredits.HeaderText = "Carbon Credits";
            carbonCredits.Name = "carbonCredits";
            carbonCredits.ReadOnly = true;
            carbonCredits.Resizable = DataGridViewTriState.False;
            // 
            // carbonLoads
            // 
            carbonLoads.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            carbonLoads.FillWeight = 25F;
            carbonLoads.HeaderText = "Carbon Loads";
            carbonLoads.Name = "carbonLoads";
            carbonLoads.ReadOnly = true;
            carbonLoads.Resizable = DataGridViewTriState.False;
            // 
            // carbon_production_last
            // 
            carbon_production_last.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            carbon_production_last.FillWeight = 50F;
            carbon_production_last.HeaderText = "Production Impact for Last Cycle";
            carbon_production_last.Name = "carbon_production_last";
            carbon_production_last.ReadOnly = true;
            carbon_production_last.Resizable = DataGridViewTriState.False;
            // 
            // carbon_disposal_last
            // 
            carbon_disposal_last.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            carbon_disposal_last.FillWeight = 50F;
            carbon_disposal_last.HeaderText = "Disposal Impact for Last Cycle";
            carbon_disposal_last.Name = "carbon_disposal_last";
            carbon_disposal_last.ReadOnly = true;
            carbon_disposal_last.Resizable = DataGridViewTriState.False;
            // 
            // select
            // 
            select.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            select.FillWeight = 20F;
            select.HeaderText = "Select";
            select.Name = "select";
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
            dataGridViewCellStyle10.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectedModuleTable.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            selectedModuleTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            selectedModuleTable.BorderStyle = BorderStyle.Fixed3D;
            selectedModuleTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            selectedModuleTable.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, dataGridViewTextBoxColumn9, dataGridViewTextBoxColumn10, dataGridViewCheckBoxColumn1 });
            selectedModuleTable.Dock = DockStyle.Fill;
            selectedModuleTable.Location = new Point(10, 10);
            selectedModuleTable.Margin = new Padding(3, 4, 3, 4);
            selectedModuleTable.Name = "selectedModuleTable";
            selectedModuleTable.RowTemplate.DefaultCellStyle.Font = new Font("Arial Narrow", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectedModuleTable.RowTemplate.Height = 23;
            selectedModuleTable.RowTemplate.Resizable = DataGridViewTriState.False;
            selectedModuleTable.Size = new Size(1352, 255);
            selectedModuleTable.TabIndex = 5;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn1.FillWeight = 25F;
            dataGridViewTextBoxColumn1.HeaderText = "Module ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 10;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn2.DividerWidth = 1;
            dataGridViewTextBoxColumn2.FillWeight = 35F;
            dataGridViewTextBoxColumn2.HeaderText = "Module Type";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn3.FillWeight = 35F;
            dataGridViewTextBoxColumn3.HeaderText = "Production Date";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn4.DividerWidth = 1;
            dataGridViewTextBoxColumn4.FillWeight = 35F;
            dataGridViewTextBoxColumn4.HeaderText = "Status";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Location ID";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn6.FillWeight = 25F;
            dataGridViewTextBoxColumn6.HeaderText = "Use Cycle";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            dataGridViewTextBoxColumn6.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn7.FillWeight = 25F;
            dataGridViewTextBoxColumn7.HeaderText = "Carbon Credits";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            dataGridViewTextBoxColumn7.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn8.FillWeight = 25F;
            dataGridViewTextBoxColumn8.HeaderText = "Carbon Loads";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            dataGridViewTextBoxColumn8.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn9.FillWeight = 50F;
            dataGridViewTextBoxColumn9.HeaderText = "Production Impact for Last Cycle";
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            dataGridViewTextBoxColumn9.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn10.FillWeight = 50F;
            dataGridViewTextBoxColumn10.HeaderText = "Disposal Impact for Last Cycle";
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.ReadOnly = true;
            dataGridViewTextBoxColumn10.Resizable = DataGridViewTriState.False;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            dataGridViewCheckBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCheckBoxColumn1.FillWeight = 20F;
            dataGridViewCheckBoxColumn1.HeaderText = "Select";
            dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(groupBox2);
            panel1.Location = new Point(7, 13);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(10);
            panel1.Size = new Size(679, 298);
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
            groupBox2.Size = new Size(659, 278);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Module Quantity";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonHighlight;
            panel2.Controls.Add(tabControl2);
            panel2.Location = new Point(685, 13);
            panel2.Margin = new Padding(0);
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
            tabPage4.Controls.Add(groupBox3);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(10);
            tabPage4.Size = new Size(694, 250);
            tabPage4.TabIndex = 1;
            tabPage4.Text = "End Project";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(endProjectInfoTable);
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(confirmEnd);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Location = new Point(10, 10);
            groupBox3.Margin = new Padding(0);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(10);
            groupBox3.Size = new Size(674, 230);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            groupBox3.Text = "Project Information";
            // 
            // endProjectInfoTable
            // 
            endProjectInfoTable.AllowUserToAddRows = false;
            endProjectInfoTable.AllowUserToDeleteRows = false;
            endProjectInfoTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            endProjectInfoTable.ColumnHeadersVisible = false;
            endProjectInfoTable.Dock = DockStyle.Top;
            endProjectInfoTable.Location = new Point(10, 26);
            endProjectInfoTable.Name = "endProjectInfoTable";
            endProjectInfoTable.RowHeadersVisible = false;
            endProjectInfoTable.RowTemplate.Height = 20;
            endProjectInfoTable.RowTemplate.Resizable = DataGridViewTriState.False;
            endProjectInfoTable.Size = new Size(654, 160);
            endProjectInfoTable.TabIndex = 9;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button4.Location = new Point(564, 195);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(100, 25);
            button4.TabIndex = 7;
            button4.Text = "Back";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // confirmEnd
            // 
            confirmEnd.Location = new Point(237, 195);
            confirmEnd.Name = "confirmEnd";
            confirmEnd.Size = new Size(200, 25);
            confirmEnd.TabIndex = 8;
            confirmEnd.Text = "Confirm - End";
            confirmEnd.UseVisualStyleBackColor = true;
            confirmEnd.Click += confirmEnd_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ButtonHighlight;
            panel3.Controls.Add(lblLastLoadTime);
            panel3.Controls.Add(progressBar1);
            panel3.Controls.Add(loadButton);
            panel3.Controls.Add(backButton);
            panel3.Controls.Add(nextButton);
            panel3.Controls.Add(tabControl1);
            panel3.Location = new Point(7, 310);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(10);
            panel3.Size = new Size(1400, 350);
            panel3.TabIndex = 11;
            // 
            // lblLastLoadTime
            // 
            lblLastLoadTime.AutoSize = true;
            lblLastLoadTime.Location = new Point(10, 316);
            lblLastLoadTime.Name = "lblLastLoadTime";
            lblLastLoadTime.Size = new Size(70, 15);
            lblLastLoadTime.TabIndex = 12;
            lblLastLoadTime.Text = "Last loaded:";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(10, 333);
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
            loadButton.Location = new Point(1024, 318);
            loadButton.Name = "loadButton";
            loadButton.Size = new Size(150, 25);
            loadButton.TabIndex = 10;
            loadButton.Text = "Load from Database";
            loadButton.UseVisualStyleBackColor = true;
            loadButton.Click += loadButton_Click;
            // 
            // backButton
            // 
            backButton.Location = new Point(1180, 318);
            backButton.Name = "backButton";
            backButton.Size = new Size(100, 25);
            backButton.TabIndex = 8;
            backButton.Text = "Back";
            backButton.UseVisualStyleBackColor = true;
            backButton.Click += backButton_Click;
            // 
            // nextButton
            // 
            nextButton.Location = new Point(1286, 318);
            nextButton.Name = "nextButton";
            nextButton.Size = new Size(100, 25);
            nextButton.TabIndex = 8;
            nextButton.Text = "Next";
            nextButton.UseVisualStyleBackColor = true;
            nextButton.Click += nextButton_Click;
            // 
            // applyButton
            // 
            applyButton.Enabled = false;
            applyButton.Location = new Point(1293, 12);
            applyButton.Name = "applyButton";
            applyButton.Size = new Size(100, 25);
            applyButton.TabIndex = 9;
            applyButton.Text = "Apply";
            applyButton.UseVisualStyleBackColor = true;
            applyButton.Click += applyButton_Click;
            // 
            // button6
            // 
            button6.Location = new Point(1187, 12);
            button6.Name = "button6";
            button6.Size = new Size(100, 25);
            button6.TabIndex = 12;
            button6.Text = "Cancel";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(1081, 12);
            button7.Name = "button7";
            button7.Size = new Size(100, 25);
            button7.TabIndex = 13;
            button7.Text = "OK";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ButtonFace;
            panel4.Controls.Add(button7);
            panel4.Controls.Add(applyButton);
            panel4.Controls.Add(button6);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 659);
            panel4.Margin = new Padding(0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1417, 50);
            panel4.TabIndex = 12;
            // 
            // Mainform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1417, 709);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            ImeMode = ImeMode.Off;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Mainform";
            Text = "MBS ";
            Load += Mainform_Load;
            ((System.ComponentModel.ISupportInitialize)moduleQuantity).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)projectInfoTable).EndInit();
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
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)endProjectInfoTable).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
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
        private DataGridViewTextBoxColumn moduleType;
        private DataGridViewTextBoxColumn Inmodel;
        private DataGridViewTextBoxColumn selected;
        private DataGridViewTextBoxColumn Assign;
        private DataGridViewTextBoxColumn Check;
        private GroupBox groupBox2;
        private Button loadButton;
        private Button confirmUse;
        private Button confirmEnd;
        private Button button4;
        private ProgressBar progressBar1;
        private DataGridView projectInfoTable;
        private DataGridView endProjectInfoTable;
        private GroupBox groupBox3;
        private Button button7;
        private Button button6;
        private Panel panel4;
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
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private DataGridViewTextBoxColumn moduleId;
        private DataGridViewTextBoxColumn module_type_id;
        private DataGridViewTextBoxColumn production_date;
        private DataGridViewTextBoxColumn status;
        private DataGridViewTextBoxColumn location_id;
        private DataGridViewTextBoxColumn use_cycle;
        private DataGridViewTextBoxColumn carbon_credits;
        private DataGridViewTextBoxColumn carbon_loads;
        private DataGridViewTextBoxColumn carbon_production_last;
        private DataGridViewTextBoxColumn carbon_disposal_last;
        private DataGridViewCheckBoxColumn select;
        private DataGridViewTextBoxColumn moduleTypeId;
        private DataGridViewTextBoxColumn carbonCredits;
        private DataGridViewTextBoxColumn carbonLoads;
        private DataGridViewTextBoxColumn productionDate;
        private DataGridViewTextBoxColumn locationId;
        private DataGridViewTextBoxColumn useCycle;
        private Label lblLastLoadTime;
    }
}

