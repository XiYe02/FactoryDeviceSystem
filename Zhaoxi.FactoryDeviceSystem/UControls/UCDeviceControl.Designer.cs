namespace Zhaoxi.FactoryDeviceSystem.UControls
{
    partial class UCDeviceControl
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

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.uPanel1 = new Zhaoxi.FactoryDeviceSystem.UControls.UPanel();
            this.txtPressure = new Zhaoxi.FactoryDeviceSystem.UControls.ParaTextBox();
            this.txtSpeed = new Zhaoxi.FactoryDeviceSystem.UControls.ParaTextBox();
            this.txtTemperature = new Zhaoxi.FactoryDeviceSystem.UControls.ParaTextBox();
            this.txtPower = new Zhaoxi.FactoryDeviceSystem.UControls.ParaTextBox();
            this.swState = new Zhaoxi.FactoryDeviceSystem.UControls.USwitch();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDevName = new System.Windows.Forms.Label();
            this.uPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // uPanel1
            // 
            this.uPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uPanel1.BackColor = System.Drawing.Color.Transparent;
            this.uPanel1.BgColor = System.Drawing.Color.SteelBlue;
            this.uPanel1.BgColor2 = System.Drawing.Color.Transparent;
            this.uPanel1.BorderColor = System.Drawing.Color.LightGray;
            this.uPanel1.BorderWidth = 1;
            this.uPanel1.Controls.Add(this.txtPressure);
            this.uPanel1.Controls.Add(this.txtSpeed);
            this.uPanel1.Controls.Add(this.txtTemperature);
            this.uPanel1.Controls.Add(this.txtPower);
            this.uPanel1.Controls.Add(this.swState);
            this.uPanel1.Controls.Add(this.pictureBox1);
            this.uPanel1.Controls.Add(this.label5);
            this.uPanel1.Controls.Add(this.label4);
            this.uPanel1.Controls.Add(this.label3);
            this.uPanel1.Controls.Add(this.label2);
            this.uPanel1.Controls.Add(this.lblDevName);
            this.uPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.uPanel1.Location = new System.Drawing.Point(3, 3);
            this.uPanel1.Name = "uPanel1";
            this.uPanel1.Radius = 5;
            this.uPanel1.Size = new System.Drawing.Size(259, 147);
            this.uPanel1.TabIndex = 0;
            // 
            // txtPressure
            // 
            this.txtPressure.AutoSize = true;
            this.txtPressure.DataValue = "3.67";
            this.txtPressure.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtPressure.ForeColor = System.Drawing.Color.White;
            this.txtPressure.Location = new System.Drawing.Point(168, 106);
            this.txtPressure.Name = "txtPressure";
            this.txtPressure.ParaName = null;
            this.txtPressure.Size = new System.Drawing.Size(77, 20);
            this.txtPressure.TabIndex = 4;
            this.txtPressure.Text = "3.67 Mpa";
            this.txtPressure.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPressure.Unit = "Mpa";
            // 
            // txtSpeed
            // 
            this.txtSpeed.AutoSize = true;
            this.txtSpeed.DataValue = "1000";
            this.txtSpeed.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtSpeed.ForeColor = System.Drawing.Color.White;
            this.txtSpeed.Location = new System.Drawing.Point(168, 85);
            this.txtSpeed.Name = "txtSpeed";
            this.txtSpeed.ParaName = null;
            this.txtSpeed.Size = new System.Drawing.Size(85, 20);
            this.txtSpeed.TabIndex = 4;
            this.txtSpeed.Text = "1000 个/分";
            this.txtSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtSpeed.Unit = "个/分";
            // 
            // txtTemperature
            // 
            this.txtTemperature.AutoSize = true;
            this.txtTemperature.DataValue = "22.8";
            this.txtTemperature.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtTemperature.ForeColor = System.Drawing.Color.White;
            this.txtTemperature.Location = new System.Drawing.Point(168, 65);
            this.txtTemperature.Name = "txtTemperature";
            this.txtTemperature.ParaName = null;
            this.txtTemperature.Size = new System.Drawing.Size(59, 20);
            this.txtTemperature.TabIndex = 4;
            this.txtTemperature.Text = "22.8 ℃";
            this.txtTemperature.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtTemperature.Unit = "℃";
            // 
            // txtPower
            // 
            this.txtPower.AutoSize = true;
            this.txtPower.DataValue = "500";
            this.txtPower.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtPower.ForeColor = System.Drawing.Color.White;
            this.txtPower.Location = new System.Drawing.Point(168, 45);
            this.txtPower.Name = "txtPower";
            this.txtPower.ParaName = null;
            this.txtPower.Size = new System.Drawing.Size(65, 20);
            this.txtPower.TabIndex = 4;
            this.txtPower.Text = "500 KW";
            this.txtPower.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.txtPower.Unit = "KW";
            // 
            // swState
            // 
            this.swState.BackColor = System.Drawing.Color.Transparent;
            this.swState.Checked = false;
            this.swState.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(111)))), ((int)(((byte)(122)))), ((int)(((byte)(126)))));
            this.swState.Location = new System.Drawing.Point(128, 8);
            this.swState.Name = "swState";
            this.swState.Size = new System.Drawing.Size(77, 28);
            this.swState.StateTexts = new string[] {
        "运行",
        "停止"};
            this.swState.TabIndex = 3;
            this.swState.TrueColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pictureBox1.Image = global::Zhaoxi.FactoryDeviceSystem.Properties.Resources.dev;
            this.pictureBox1.Location = new System.Drawing.Point(9, 39);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(110, 97);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(123, 106);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 20);
            this.label5.TabIndex = 1;
            this.label5.Text = "压力";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(123, 85);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 20);
            this.label4.TabIndex = 1;
            this.label4.Text = "速度";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(123, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "温度";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(123, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "功率";
            // 
            // lblDevName
            // 
            this.lblDevName.AutoSize = true;
            this.lblDevName.Font = new System.Drawing.Font("微软雅黑", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblDevName.ForeColor = System.Drawing.Color.White;
            this.lblDevName.Location = new System.Drawing.Point(15, 8);
            this.lblDevName.Name = "lblDevName";
            this.lblDevName.Size = new System.Drawing.Size(90, 24);
            this.lblDevName.TabIndex = 0;
            this.lblDevName.Text = "101#设备";
            // 
            // UCDeviceControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.uPanel1);
            this.Name = "UCDeviceControl";
            this.Size = new System.Drawing.Size(265, 153);
            this.uPanel1.ResumeLayout(false);
            this.uPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private UPanel uPanel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDevName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private ParaTextBox txtPower;
        private USwitch swState;
        private ParaTextBox txtPressure;
        private ParaTextBox txtSpeed;
        private ParaTextBox txtTemperature;
    }
}
