namespace Zhaoxi.FactoryDeviceSystem
{
    partial class FrmDevicesMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDevicesMain));
            this.uPanel1 = new Zhaoxi.FactoryDeviceSystem.UControls.UPanel();
            this.lblConnection = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCollection = new Zhaoxi.FactoryDeviceSystem.UControls.CircleButton();
            this.uPanel6 = new Zhaoxi.FactoryDeviceSystem.UControls.UPanel();
            this.dgvAlarmList = new System.Windows.Forms.DataGridView();
            this.colDeviceName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlarmState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlarmNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlarmValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.uCircle2 = new Zhaoxi.FactoryDeviceSystem.UControls.UCircle();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.uPanel5 = new Zhaoxi.FactoryDeviceSystem.UControls.UPanel();
            this.txtStopCount = new Zhaoxi.FactoryDeviceSystem.UControls.ParaTextBox();
            this.txtRunCount = new Zhaoxi.FactoryDeviceSystem.UControls.ParaTextBox();
            this.uCircle1 = new Zhaoxi.FactoryDeviceSystem.UControls.UCircle();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.uPanel4 = new Zhaoxi.FactoryDeviceSystem.UControls.UPanel();
            this.btnAllClose = new Zhaoxi.FactoryDeviceSystem.UControls.CircleButton();
            this.btnAllOpen = new Zhaoxi.FactoryDeviceSystem.UControls.CircleButton();
            this.flpSwitchList = new System.Windows.Forms.FlowLayoutPanel();
            this.uPanel3 = new Zhaoxi.FactoryDeviceSystem.UControls.UPanel();
            this.flpDevList = new System.Windows.Forms.FlowLayoutPanel();
            this.panelTop = new Zhaoxi.FactoryDeviceSystem.UControls.UPanel();
            this.btnStoreSetting = new Zhaoxi.FactoryDeviceSystem.UControls.CircleButton();
            this.btnDeviceSetting = new Zhaoxi.FactoryDeviceSystem.UControls.CircleButton();
            this.btnPLCSetting = new Zhaoxi.FactoryDeviceSystem.UControls.CircleButton();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnMax = new System.Windows.Forms.Button();
            this.btnMin = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.uPanel1.SuspendLayout();
            this.uPanel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarmList)).BeginInit();
            this.uPanel5.SuspendLayout();
            this.uPanel4.SuspendLayout();
            this.uPanel3.SuspendLayout();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // uPanel1
            // 
            this.uPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uPanel1.BackColor = System.Drawing.Color.Transparent;
            this.uPanel1.BgColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(128)))));
            this.uPanel1.BgColor2 = System.Drawing.Color.Transparent;
            this.uPanel1.Controls.Add(this.lblConnection);
            this.uPanel1.Controls.Add(this.label3);
            this.uPanel1.Controls.Add(this.btnCollection);
            this.uPanel1.Controls.Add(this.uPanel6);
            this.uPanel1.Controls.Add(this.uPanel5);
            this.uPanel1.Controls.Add(this.uPanel4);
            this.uPanel1.Controls.Add(this.uPanel3);
            this.uPanel1.Controls.Add(this.panelTop);
            this.uPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.uPanel1.Location = new System.Drawing.Point(1, 1);
            this.uPanel1.Name = "uPanel1";
            this.uPanel1.Radius = 1;
            this.uPanel1.Size = new System.Drawing.Size(1619, 847);
            this.uPanel1.TabIndex = 0;
            // 
            // lblConnection
            // 
            this.lblConnection.AutoSize = true;
            this.lblConnection.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblConnection.ForeColor = System.Drawing.Color.Blue;
            this.lblConnection.Location = new System.Drawing.Point(363, 117);
            this.lblConnection.Name = "lblConnection";
            this.lblConnection.Size = new System.Drawing.Size(54, 19);
            this.lblConnection.TabIndex = 3;
            this.lblConnection.Text = "未连接";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(17, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "设备监控列表：";
            // 
            // btnCollection
            // 
            this.btnCollection.BackColor = System.Drawing.Color.Transparent;
            this.btnCollection.BgColor = System.Drawing.Color.RoyalBlue;
            this.btnCollection.BgColor2 = System.Drawing.Color.MidnightBlue;
            this.btnCollection.FlatAppearance.BorderSize = 0;
            this.btnCollection.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnCollection.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnCollection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCollection.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCollection.ForeColor = System.Drawing.Color.White;
            this.btnCollection.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.btnCollection.Location = new System.Drawing.Point(236, 106);
            this.btnCollection.Name = "btnCollection";
            this.btnCollection.Radius = 8;
            this.btnCollection.SelectedColor = System.Drawing.Color.White;
            this.btnCollection.Size = new System.Drawing.Size(91, 32);
            this.btnCollection.TabIndex = 4;
            this.btnCollection.Text = "启动监控";
            this.btnCollection.UseVisualStyleBackColor = false;
            this.btnCollection.Click += new System.EventHandler(this.btnCollection_Click);
            // 
            // uPanel6
            // 
            this.uPanel6.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uPanel6.AutoScroll = true;
            this.uPanel6.BackColor = System.Drawing.Color.Transparent;
            this.uPanel6.BgColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(125)))));
            this.uPanel6.BgColor2 = System.Drawing.Color.Transparent;
            this.uPanel6.BorderColor = System.Drawing.Color.SteelBlue;
            this.uPanel6.BorderWidth = 1;
            this.uPanel6.Controls.Add(this.dgvAlarmList);
            this.uPanel6.Controls.Add(this.uCircle2);
            this.uPanel6.Controls.Add(this.label5);
            this.uPanel6.Controls.Add(this.label7);
            this.uPanel6.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.uPanel6.Location = new System.Drawing.Point(1230, 324);
            this.uPanel6.Name = "uPanel6";
            this.uPanel6.Radius = 5;
            this.uPanel6.Size = new System.Drawing.Size(378, 513);
            this.uPanel6.TabIndex = 0;
            // 
            // dgvAlarmList
            // 
            this.dgvAlarmList.AllowUserToAddRows = false;
            this.dgvAlarmList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAlarmList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlarmList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(125)))));
            this.dgvAlarmList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAlarmList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvAlarmList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAlarmList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAlarmList.ColumnHeadersHeight = 22;
            this.dgvAlarmList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDeviceName,
            this.colAlarmState,
            this.colAlarmNote,
            this.colAlarmValue});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAlarmList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAlarmList.EnableHeadersVisualStyles = false;
            this.dgvAlarmList.Location = new System.Drawing.Point(6, 54);
            this.dgvAlarmList.MultiSelect = false;
            this.dgvAlarmList.Name = "dgvAlarmList";
            this.dgvAlarmList.ReadOnly = true;
            this.dgvAlarmList.RowHeadersVisible = false;
            this.dgvAlarmList.RowHeadersWidth = 51;
            this.dgvAlarmList.RowTemplate.Height = 27;
            this.dgvAlarmList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlarmList.Size = new System.Drawing.Size(369, 456);
            this.dgvAlarmList.TabIndex = 5;
            this.dgvAlarmList.DataSourceChanged += new System.EventHandler(this.dgvAlarmList_DataSourceChanged);
            // 
            // colDeviceName
            // 
            this.colDeviceName.DataPropertyName = "DeviceName";
            this.colDeviceName.HeaderText = "设备";
            this.colDeviceName.MinimumWidth = 6;
            this.colDeviceName.Name = "colDeviceName";
            this.colDeviceName.ReadOnly = true;
            // 
            // colAlarmState
            // 
            this.colAlarmState.DataPropertyName = "AlarmState";
            this.colAlarmState.HeaderText = "状态";
            this.colAlarmState.MinimumWidth = 6;
            this.colAlarmState.Name = "colAlarmState";
            this.colAlarmState.ReadOnly = true;
            // 
            // colAlarmNote
            // 
            this.colAlarmNote.DataPropertyName = "AlarmNote";
            this.colAlarmNote.FillWeight = 150F;
            this.colAlarmNote.HeaderText = "报警描述";
            this.colAlarmNote.MinimumWidth = 6;
            this.colAlarmNote.Name = "colAlarmNote";
            this.colAlarmNote.ReadOnly = true;
            // 
            // colAlarmValue
            // 
            this.colAlarmValue.DataPropertyName = "AlarmValue";
            this.colAlarmValue.HeaderText = "当前值";
            this.colAlarmValue.MinimumWidth = 6;
            this.colAlarmValue.Name = "colAlarmValue";
            this.colAlarmValue.ReadOnly = true;
            // 
            // uCircle2
            // 
            this.uCircle2.BackColor = System.Drawing.Color.Transparent;
            this.uCircle2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.uCircle2.Location = new System.Drawing.Point(26, 26);
            this.uCircle2.Name = "uCircle2";
            this.uCircle2.Size = new System.Drawing.Size(10, 10);
            this.uCircle2.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.BackColor = System.Drawing.Color.SteelBlue;
            this.label5.Location = new System.Drawing.Point(3, 50);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(375, 1);
            this.label5.TabIndex = 0;
            this.label5.Text = "label4";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label7.Location = new System.Drawing.Point(41, 19);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(136, 24);
            this.label7.TabIndex = 3;
            this.label7.Text = "设备实时报警：";
            // 
            // uPanel5
            // 
            this.uPanel5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.uPanel5.BackColor = System.Drawing.Color.Transparent;
            this.uPanel5.BgColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(125)))));
            this.uPanel5.BgColor2 = System.Drawing.Color.Transparent;
            this.uPanel5.BorderColor = System.Drawing.Color.SteelBlue;
            this.uPanel5.BorderWidth = 1;
            this.uPanel5.Controls.Add(this.txtStopCount);
            this.uPanel5.Controls.Add(this.txtRunCount);
            this.uPanel5.Controls.Add(this.uCircle1);
            this.uPanel5.Controls.Add(this.label9);
            this.uPanel5.Controls.Add(this.label8);
            this.uPanel5.Controls.Add(this.label4);
            this.uPanel5.Controls.Add(this.label6);
            this.uPanel5.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.uPanel5.Location = new System.Drawing.Point(1230, 143);
            this.uPanel5.Name = "uPanel5";
            this.uPanel5.Radius = 5;
            this.uPanel5.Size = new System.Drawing.Size(378, 170);
            this.uPanel5.TabIndex = 0;
            // 
            // txtStopCount
            // 
            this.txtStopCount.AutoSize = true;
            this.txtStopCount.DataValue = "5";
            this.txtStopCount.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtStopCount.ForeColor = System.Drawing.Color.White;
            this.txtStopCount.Location = new System.Drawing.Point(165, 113);
            this.txtStopCount.Name = "txtStopCount";
            this.txtStopCount.ParaName = null;
            this.txtStopCount.Size = new System.Drawing.Size(37, 20);
            this.txtStopCount.TabIndex = 5;
            this.txtStopCount.Text = "5 台";
            this.txtStopCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtStopCount.Unit = "台";
            // 
            // txtRunCount
            // 
            this.txtRunCount.AutoSize = true;
            this.txtRunCount.DataValue = "3";
            this.txtRunCount.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtRunCount.ForeColor = System.Drawing.Color.White;
            this.txtRunCount.Location = new System.Drawing.Point(165, 74);
            this.txtRunCount.Name = "txtRunCount";
            this.txtRunCount.ParaName = null;
            this.txtRunCount.Size = new System.Drawing.Size(37, 20);
            this.txtRunCount.TabIndex = 5;
            this.txtRunCount.Text = "3 台";
            this.txtRunCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtRunCount.Unit = "台";
            // 
            // uCircle1
            // 
            this.uCircle1.BackColor = System.Drawing.Color.Transparent;
            this.uCircle1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.uCircle1.Location = new System.Drawing.Point(26, 27);
            this.uCircle1.Name = "uCircle1";
            this.uCircle1.Size = new System.Drawing.Size(10, 10);
            this.uCircle1.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.ForeColor = System.Drawing.Color.Red;
            this.label9.Location = new System.Drawing.Point(72, 114);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 19);
            this.label9.TabIndex = 3;
            this.label9.Text = "已经停止";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label8.Location = new System.Drawing.Point(69, 72);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(69, 19);
            this.label8.TabIndex = 3;
            this.label8.Text = "正在运行";
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.BackColor = System.Drawing.Color.SteelBlue;
            this.label4.Location = new System.Drawing.Point(1, 50);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(375, 1);
            this.label4.TabIndex = 0;
            this.label4.Text = "label4";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label6.Location = new System.Drawing.Point(41, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 24);
            this.label6.TabIndex = 3;
            this.label6.Text = "设备情况：";
            // 
            // uPanel4
            // 
            this.uPanel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uPanel4.BackColor = System.Drawing.Color.Transparent;
            this.uPanel4.BgColor = System.Drawing.Color.White;
            this.uPanel4.BgColor2 = System.Drawing.Color.Transparent;
            this.uPanel4.BorderColor = System.Drawing.Color.SteelBlue;
            this.uPanel4.BorderWidth = 1;
            this.uPanel4.Controls.Add(this.btnAllClose);
            this.uPanel4.Controls.Add(this.btnAllOpen);
            this.uPanel4.Controls.Add(this.flpSwitchList);
            this.uPanel4.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.uPanel4.Location = new System.Drawing.Point(11, 707);
            this.uPanel4.Name = "uPanel4";
            this.uPanel4.Radius = 5;
            this.uPanel4.Size = new System.Drawing.Size(1208, 131);
            this.uPanel4.TabIndex = 2;
            // 
            // btnAllClose
            // 
            this.btnAllClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAllClose.BackColor = System.Drawing.Color.Transparent;
            this.btnAllClose.BgColor = System.Drawing.Color.Brown;
            this.btnAllClose.BgColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAllClose.FlatAppearance.BorderSize = 0;
            this.btnAllClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAllClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnAllClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllClose.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAllClose.ForeColor = System.Drawing.Color.White;
            this.btnAllClose.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnAllClose.Location = new System.Drawing.Point(1122, 75);
            this.btnAllClose.Name = "btnAllClose";
            this.btnAllClose.Radius = 8;
            this.btnAllClose.SelectedColor = System.Drawing.Color.White;
            this.btnAllClose.Size = new System.Drawing.Size(74, 38);
            this.btnAllClose.TabIndex = 5;
            this.btnAllClose.Text = "全关";
            this.btnAllClose.UseVisualStyleBackColor = false;
            this.btnAllClose.Click += new System.EventHandler(this.btnAllClose_Click);
            // 
            // btnAllOpen
            // 
            this.btnAllOpen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAllOpen.BackColor = System.Drawing.Color.Transparent;
            this.btnAllOpen.BgColor = System.Drawing.Color.Navy;
            this.btnAllOpen.BgColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnAllOpen.FlatAppearance.BorderSize = 0;
            this.btnAllOpen.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnAllOpen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnAllOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllOpen.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAllOpen.ForeColor = System.Drawing.Color.White;
            this.btnAllOpen.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnAllOpen.Location = new System.Drawing.Point(1120, 21);
            this.btnAllOpen.Name = "btnAllOpen";
            this.btnAllOpen.Radius = 8;
            this.btnAllOpen.SelectedColor = System.Drawing.Color.White;
            this.btnAllOpen.Size = new System.Drawing.Size(74, 38);
            this.btnAllOpen.TabIndex = 5;
            this.btnAllOpen.Text = "全开";
            this.btnAllOpen.UseVisualStyleBackColor = false;
            this.btnAllOpen.Click += new System.EventHandler(this.btnAllOpen_Click);
            // 
            // flpSwitchList
            // 
            this.flpSwitchList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpSwitchList.AutoScroll = true;
            this.flpSwitchList.Location = new System.Drawing.Point(9, 5);
            this.flpSwitchList.Name = "flpSwitchList";
            this.flpSwitchList.Size = new System.Drawing.Size(1095, 122);
            this.flpSwitchList.TabIndex = 0;
            // 
            // uPanel3
            // 
            this.uPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uPanel3.BackColor = System.Drawing.Color.Transparent;
            this.uPanel3.BgColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(125)))));
            this.uPanel3.BgColor2 = System.Drawing.Color.Transparent;
            this.uPanel3.BorderColor = System.Drawing.Color.SteelBlue;
            this.uPanel3.BorderWidth = 1;
            this.uPanel3.Controls.Add(this.flpDevList);
            this.uPanel3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.uPanel3.Location = new System.Drawing.Point(11, 143);
            this.uPanel3.Name = "uPanel3";
            this.uPanel3.Radius = 5;
            this.uPanel3.Size = new System.Drawing.Size(1208, 558);
            this.uPanel3.TabIndex = 1;
            // 
            // flpDevList
            // 
            this.flpDevList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpDevList.AutoScroll = true;
            this.flpDevList.Location = new System.Drawing.Point(9, 11);
            this.flpDevList.Name = "flpDevList";
            this.flpDevList.Size = new System.Drawing.Size(1187, 537);
            this.flpDevList.TabIndex = 0;
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.Transparent;
            this.panelTop.BgColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(89)))), ((int)(((byte)(128)))));
            this.panelTop.BgColor2 = System.Drawing.Color.Transparent;
            this.panelTop.Controls.Add(this.btnStoreSetting);
            this.panelTop.Controls.Add(this.btnDeviceSetting);
            this.panelTop.Controls.Add(this.btnPLCSetting);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.btnMax);
            this.panelTop.Controls.Add(this.btnMin);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.pictureBox1);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Radius = 5;
            this.panelTop.Size = new System.Drawing.Size(1619, 100);
            this.panelTop.TabIndex = 0;
            this.panelTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseDown);
            this.panelTop.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseMove);
            this.panelTop.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseUp);
            // 
            // btnStoreSetting
            // 
            this.btnStoreSetting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnStoreSetting.BackColor = System.Drawing.Color.Transparent;
            this.btnStoreSetting.BgColor = System.Drawing.Color.SteelBlue;
            this.btnStoreSetting.BgColor2 = System.Drawing.Color.Transparent;
            this.btnStoreSetting.FlatAppearance.BorderSize = 0;
            this.btnStoreSetting.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnStoreSetting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnStoreSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStoreSetting.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStoreSetting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnStoreSetting.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnStoreSetting.Location = new System.Drawing.Point(1278, 29);
            this.btnStoreSetting.Name = "btnStoreSetting";
            this.btnStoreSetting.Radius = 5;
            this.btnStoreSetting.SelectedColor = System.Drawing.Color.White;
            this.btnStoreSetting.Size = new System.Drawing.Size(119, 38);
            this.btnStoreSetting.TabIndex = 4;
            this.btnStoreSetting.Text = "存储配置";
            this.btnStoreSetting.UseVisualStyleBackColor = false;
            this.btnStoreSetting.Click += new System.EventHandler(this.btnStoreSetting_Click);
            // 
            // btnDeviceSetting
            // 
            this.btnDeviceSetting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDeviceSetting.BackColor = System.Drawing.Color.Transparent;
            this.btnDeviceSetting.BgColor = System.Drawing.Color.SteelBlue;
            this.btnDeviceSetting.BgColor2 = System.Drawing.Color.Transparent;
            this.btnDeviceSetting.FlatAppearance.BorderSize = 0;
            this.btnDeviceSetting.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnDeviceSetting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnDeviceSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeviceSetting.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDeviceSetting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnDeviceSetting.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnDeviceSetting.Location = new System.Drawing.Point(1138, 29);
            this.btnDeviceSetting.Name = "btnDeviceSetting";
            this.btnDeviceSetting.Radius = 5;
            this.btnDeviceSetting.SelectedColor = System.Drawing.Color.White;
            this.btnDeviceSetting.Size = new System.Drawing.Size(119, 38);
            this.btnDeviceSetting.TabIndex = 4;
            this.btnDeviceSetting.Text = "设备信息";
            this.btnDeviceSetting.UseVisualStyleBackColor = false;
            this.btnDeviceSetting.Click += new System.EventHandler(this.btnDeviceSetting_Click);
            // 
            // btnPLCSetting
            // 
            this.btnPLCSetting.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPLCSetting.BackColor = System.Drawing.Color.Transparent;
            this.btnPLCSetting.BgColor = System.Drawing.Color.SteelBlue;
            this.btnPLCSetting.BgColor2 = System.Drawing.Color.Transparent;
            this.btnPLCSetting.FlatAppearance.BorderSize = 0;
            this.btnPLCSetting.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnPLCSetting.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Transparent;
            this.btnPLCSetting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPLCSetting.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPLCSetting.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnPLCSetting.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnPLCSetting.Location = new System.Drawing.Point(996, 29);
            this.btnPLCSetting.Name = "btnPLCSetting";
            this.btnPLCSetting.Radius = 5;
            this.btnPLCSetting.SelectedColor = System.Drawing.Color.White;
            this.btnPLCSetting.Size = new System.Drawing.Size(119, 38);
            this.btnPLCSetting.TabIndex = 4;
            this.btnPLCSetting.Text = "通信设置";
            this.btnPLCSetting.UseVisualStyleBackColor = false;
            this.btnPLCSetting.Click += new System.EventHandler(this.btnPLCSetting_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Webdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.btnClose.ForeColor = System.Drawing.Color.Gray;
            this.btnClose.Location = new System.Drawing.Point(1575, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(35, 35);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "r";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMax
            // 
            this.btnMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMax.FlatAppearance.BorderSize = 0;
            this.btnMax.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMax.Font = new System.Drawing.Font("Webdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.btnMax.ForeColor = System.Drawing.Color.Gray;
            this.btnMax.Location = new System.Drawing.Point(1528, 8);
            this.btnMax.Name = "btnMax";
            this.btnMax.Size = new System.Drawing.Size(35, 35);
            this.btnMax.TabIndex = 3;
            this.btnMax.Text = "1";
            this.btnMax.UseVisualStyleBackColor = true;
            this.btnMax.Click += new System.EventHandler(this.btnMax_Click);
            // 
            // btnMin
            // 
            this.btnMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMin.FlatAppearance.BorderSize = 0;
            this.btnMin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMin.Font = new System.Drawing.Font("Webdings", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.btnMin.ForeColor = System.Drawing.Color.Gray;
            this.btnMin.Location = new System.Drawing.Point(1478, 8);
            this.btnMin.Name = "btnMin";
            this.btnMin.Size = new System.Drawing.Size(35, 35);
            this.btnMin.TabIndex = 3;
            this.btnMin.Text = "0";
            this.btnMin.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnMin.UseVisualStyleBackColor = true;
            this.btnMin.Click += new System.EventHandler(this.btnMin_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("楷体", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(214, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(379, 43);
            this.label2.TabIndex = 2;
            this.label2.Text = "车间设备控制中心";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Zhaoxi.FactoryDeviceSystem.Properties.Resources.Logo;
            this.pictureBox1.Location = new System.Drawing.Point(18, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(52, 52);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.CadetBlue;
            this.label1.Location = new System.Drawing.Point(3, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1613, 1);
            this.label1.TabIndex = 0;
            // 
            // FrmDevicesMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1621, 850);
            this.Controls.Add(this.uPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmDevicesMain";
            this.ShowIcon = false;
            this.Text = "车间设备控制中心";
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(56)))), ((int)(((byte)(78)))));
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmDevicesMain_FormClosing);
            this.Load += new System.EventHandler(this.FrmDevicesMain_Load);
            this.uPanel1.ResumeLayout(false);
            this.uPanel1.PerformLayout();
            this.uPanel6.ResumeLayout(false);
            this.uPanel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlarmList)).EndInit();
            this.uPanel5.ResumeLayout(false);
            this.uPanel5.PerformLayout();
            this.uPanel4.ResumeLayout(false);
            this.uPanel3.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private UControls.UPanel uPanel1;
        private UControls.UPanel panelTop;
        private UControls.UPanel uPanel3;
        private System.Windows.Forms.Label label1;
        private UControls.UPanel uPanel4;
        private System.Windows.Forms.FlowLayoutPanel flpDevList;
        private System.Windows.Forms.FlowLayoutPanel flpSwitchList;
        private UControls.UPanel uPanel6;
        private UControls.UPanel uPanel5;
        private System.Windows.Forms.PictureBox pictureBox1;
        private UControls.CircleButton btnPLCSetting;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnMin;
        private System.Windows.Forms.Label label2;
        private UControls.CircleButton btnStoreSetting;
        private UControls.CircleButton btnDeviceSetting;
        private System.Windows.Forms.Label lblConnection;
        private System.Windows.Forms.Label label3;
        private UControls.CircleButton btnCollection;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private UControls.UCircle uCircle2;
        private System.Windows.Forms.Label label7;
        private UControls.UCircle uCircle1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvAlarmList;
        private UControls.ParaTextBox txtStopCount;
        private UControls.ParaTextBox txtRunCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeviceName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmState;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmValue;
        private UControls.CircleButton btnAllClose;
        private UControls.CircleButton btnAllOpen;
        private System.Windows.Forms.Button btnMax;
    }
}

