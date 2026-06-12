
namespace EPDDispatcherTestTool
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbDevStart = new System.Windows.Forms.TextBox();
            this.tbDevEnd = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbModel = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tb_Delay = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnTranTest = new System.Windows.Forms.Button();
            this.btnTranStop = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTranStart = new System.Windows.Forms.Button();
            this.tbTranInterval = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.labDevice = new System.Windows.Forms.Label();
            this.labSuccess = new System.Windows.Forms.Label();
            this.labFailure = new System.Windows.Forms.Label();
            this.labStart = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnBind = new System.Windows.Forms.Button();
            this.cbItem = new System.Windows.Forms.ComboBox();
            this.cbTemplate = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "MAC Start No:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 12);
            this.label2.TabIndex = 1;
            this.label2.Text = "MAC End No:";
            // 
            // tbDevStart
            // 
            this.tbDevStart.Location = new System.Drawing.Point(166, 77);
            this.tbDevStart.Name = "tbDevStart";
            this.tbDevStart.Size = new System.Drawing.Size(100, 22);
            this.tbDevStart.TabIndex = 2;
            this.tbDevStart.Text = "1";
            this.tbDevStart.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbDevStart_KeyPress);
            // 
            // tbDevEnd
            // 
            this.tbDevEnd.Location = new System.Drawing.Point(166, 110);
            this.tbDevEnd.Name = "tbDevEnd";
            this.tbDevEnd.Size = new System.Drawing.Size(100, 22);
            this.tbDevEnd.TabIndex = 3;
            this.tbDevEnd.Text = "10";
            this.tbDevEnd.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbDevEnd_KeyPress);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(21, 140);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(107, 23);
            this.btnConnect.TabIndex = 7;
            this.btnConnect.Text = "CONNECT";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Location = new System.Drawing.Point(166, 140);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(100, 23);
            this.btnDisconnect.TabIndex = 8;
            this.btnDisconnect.Text = "DISCONNECT";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbModel);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btnDisconnect);
            this.groupBox1.Controls.Add(this.tbDevStart);
            this.groupBox1.Controls.Add(this.btnConnect);
            this.groupBox1.Controls.Add(this.tbDevEnd);
            this.groupBox1.Location = new System.Drawing.Point(28, 160);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(288, 199);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "EPD Connection";
            // 
            // cbModel
            // 
            this.cbModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbModel.FormattingEnabled = true;
            this.cbModel.Location = new System.Drawing.Point(145, 45);
            this.cbModel.Name = "cbModel";
            this.cbModel.Size = new System.Drawing.Size(121, 20);
            this.cbModel.TabIndex = 11;
            this.cbModel.SelectedIndexChanged += new System.EventHandler(this.cbModel_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 12);
            this.label4.TabIndex = 10;
            this.label4.Text = "EPD Model:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(204, 151);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(88, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "Remain Jobs";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tb_Delay);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.btnTranTest);
            this.groupBox2.Controls.Add(this.btnTranStop);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.btnTranStart);
            this.groupBox2.Controls.Add(this.tbTranInterval);
            this.groupBox2.Location = new System.Drawing.Point(620, 160);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(330, 199);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Transmit Schedule";
            // 
            // tb_Delay
            // 
            this.tb_Delay.Location = new System.Drawing.Point(146, 42);
            this.tb_Delay.Name = "tb_Delay";
            this.tb_Delay.Size = new System.Drawing.Size(146, 22);
            this.tb_Delay.TabIndex = 18;
            this.tb_Delay.Text = "3";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 45);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 12);
            this.label5.TabIndex = 17;
            this.label5.Text = "Result Delays (Second):";
            // 
            // btnTranTest
            // 
            this.btnTranTest.Location = new System.Drawing.Point(20, 110);
            this.btnTranTest.Name = "btnTranTest";
            this.btnTranTest.Size = new System.Drawing.Size(86, 23);
            this.btnTranTest.TabIndex = 16;
            this.btnTranTest.Text = "TEST";
            this.btnTranTest.UseVisualStyleBackColor = true;
            this.btnTranTest.Click += new System.EventHandler(this.btnTranTest_Click);
            // 
            // btnTranStop
            // 
            this.btnTranStop.Location = new System.Drawing.Point(204, 110);
            this.btnTranStop.Name = "btnTranStop";
            this.btnTranStop.Size = new System.Drawing.Size(86, 23);
            this.btnTranStop.TabIndex = 10;
            this.btnTranStop.Text = "STOP";
            this.btnTranStop.UseVisualStyleBackColor = true;
            this.btnTranStop.Click += new System.EventHandler(this.btnTranStop_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(36, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 12);
            this.label3.TabIndex = 7;
            this.label3.Text = "Interval (Minute):";
            // 
            // btnTranStart
            // 
            this.btnTranStart.Location = new System.Drawing.Point(112, 110);
            this.btnTranStart.Name = "btnTranStart";
            this.btnTranStart.Size = new System.Drawing.Size(86, 23);
            this.btnTranStart.TabIndex = 9;
            this.btnTranStart.Text = "START";
            this.btnTranStart.UseVisualStyleBackColor = true;
            this.btnTranStart.Click += new System.EventHandler(this.btnTranStart_Click);
            // 
            // tbTranInterval
            // 
            this.tbTranInterval.Location = new System.Drawing.Point(146, 74);
            this.tbTranInterval.Name = "tbTranInterval";
            this.tbTranInterval.Size = new System.Drawing.Size(146, 22);
            this.tbTranInterval.TabIndex = 8;
            this.tbTranInterval.Text = "60";
            this.tbTranInterval.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbTranInterval_KeyPress);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label10.Location = new System.Drawing.Point(17, 18);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(132, 21);
            this.label10.TabIndex = 12;
            this.label10.Text = "Online Devices";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label11.Location = new System.Drawing.Point(441, 18);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(74, 21);
            this.label11.TabIndex = 13;
            this.label11.Text = "Success";
            this.label11.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label12.Location = new System.Drawing.Point(691, 18);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(66, 21);
            this.label12.TabIndex = 14;
            this.label12.Text = "Failure";
            this.label12.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // labDevice
            // 
            this.labDevice.AutoSize = true;
            this.labDevice.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labDevice.ForeColor = System.Drawing.Color.Red;
            this.labDevice.Location = new System.Drawing.Point(17, 56);
            this.labDevice.Name = "labDevice";
            this.labDevice.Size = new System.Drawing.Size(21, 21);
            this.labDevice.TabIndex = 15;
            this.labDevice.Text = "0";
            this.labDevice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labSuccess
            // 
            this.labSuccess.AutoSize = true;
            this.labSuccess.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labSuccess.ForeColor = System.Drawing.Color.Red;
            this.labSuccess.Location = new System.Drawing.Point(441, 56);
            this.labSuccess.Name = "labSuccess";
            this.labSuccess.Size = new System.Drawing.Size(21, 21);
            this.labSuccess.TabIndex = 16;
            this.labSuccess.Text = "0";
            this.labSuccess.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // labFailure
            // 
            this.labFailure.AutoSize = true;
            this.labFailure.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labFailure.ForeColor = System.Drawing.Color.Red;
            this.labFailure.Location = new System.Drawing.Point(691, 56);
            this.labFailure.Name = "labFailure";
            this.labFailure.Size = new System.Drawing.Size(21, 21);
            this.labFailure.TabIndex = 17;
            this.labFailure.Text = "0";
            this.labFailure.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // labStart
            // 
            this.labStart.AutoSize = true;
            this.labStart.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.labStart.ForeColor = System.Drawing.Color.Red;
            this.labStart.Location = new System.Drawing.Point(220, 56);
            this.labStart.Name = "labStart";
            this.labStart.Size = new System.Drawing.Size(21, 21);
            this.labStart.TabIndex = 19;
            this.labStart.Text = "0";
            this.labStart.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("新細明體", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label14.Location = new System.Drawing.Point(220, 18);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(99, 21);
            this.label14.TabIndex = 18;
            this.label14.Text = "Job Started";
            this.label14.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.labFailure);
            this.groupBox3.Controls.Add(this.labStart);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.labSuccess);
            this.groupBox3.Controls.Add(this.labDevice);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Location = new System.Drawing.Point(28, 29);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(922, 100);
            this.groupBox3.TabIndex = 20;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Current Status";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnReload);
            this.groupBox4.Controls.Add(this.btnBind);
            this.groupBox4.Controls.Add(this.cbItem);
            this.groupBox4.Controls.Add(this.cbTemplate);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Location = new System.Drawing.Point(322, 160);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(292, 199);
            this.groupBox4.TabIndex = 21;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Bind Data / Template";
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(116, 110);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(75, 23);
            this.btnReload.TabIndex = 6;
            this.btnReload.Text = "Reload";
            this.btnReload.UseVisualStyleBackColor = true;
            // 
            // btnBind
            // 
            this.btnBind.Location = new System.Drawing.Point(197, 110);
            this.btnBind.Name = "btnBind";
            this.btnBind.Size = new System.Drawing.Size(75, 23);
            this.btnBind.TabIndex = 4;
            this.btnBind.Text = "Bind";
            this.btnBind.UseVisualStyleBackColor = true;
            this.btnBind.Click += new System.EventHandler(this.btnBind_Click);
            // 
            // cbItem
            // 
            this.cbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbItem.FormattingEnabled = true;
            this.cbItem.Location = new System.Drawing.Point(76, 77);
            this.cbItem.Name = "cbItem";
            this.cbItem.Size = new System.Drawing.Size(196, 20);
            this.cbItem.TabIndex = 3;
            // 
            // cbTemplate
            // 
            this.cbTemplate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTemplate.FormattingEnabled = true;
            this.cbTemplate.Location = new System.Drawing.Point(76, 42);
            this.cbTemplate.Name = "cbTemplate";
            this.cbTemplate.Size = new System.Drawing.Size(196, 20);
            this.cbTemplate.TabIndex = 2;
            this.cbTemplate.SelectedIndexChanged += new System.EventHandler(this.cbTemplate_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 45);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 12);
            this.label7.TabIndex = 1;
            this.label7.Text = "Template: ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(14, 80);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "Item Data: ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(410, 370);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(174, 12);
            this.label8.TabIndex = 22;
            this.label8.Text = "EPD Simulator Tool Version: v1.0.1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(972, 391);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "EPD Simulator Tool";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbDevStart;
        private System.Windows.Forms.TextBox tbDevEnd;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnTranStop;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnTranStart;
        private System.Windows.Forms.TextBox tbTranInterval;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label labDevice;
        private System.Windows.Forms.Label labSuccess;
        private System.Windows.Forms.Label labFailure;
        private System.Windows.Forms.Label labStart;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Button btnTranTest;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cbModel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tb_Delay;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btnBind;
        private System.Windows.Forms.ComboBox cbItem;
        private System.Windows.Forms.ComboBox cbTemplate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Label label8;
    }
}

