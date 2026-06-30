namespace client
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_ip = new System.Windows.Forms.TextBox();
            this.textBox_port = new System.Windows.Forms.TextBox();
            this.button_connect = new System.Windows.Forms.Button();
            this.logs = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button_send_if = new System.Windows.Forms.Button();
            this.logs1 = new System.Windows.Forms.RichTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_username = new System.Windows.Forms.TextBox();
            this.button_disconnect = new System.Windows.Forms.Button();
            this.textBox_if = new System.Windows.Forms.RichTextBox();
            this.textBox_sps = new System.Windows.Forms.RichTextBox();
            this.button_send_sps = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.button_disconnect_if = new System.Windows.Forms.Button();
            this.button_connect_if = new System.Windows.Forms.Button();
            this.button_disconnect_sps = new System.Windows.Forms.Button();
            this.button_connect_sps = new System.Windows.Forms.Button();
            this.logs2 = new System.Windows.Forms.RichTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(75, 107);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(66, 138);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Port:";
            // 
            // textBox_ip
            // 
            this.textBox_ip.Location = new System.Drawing.Point(103, 100);
            this.textBox_ip.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_ip.Name = "textBox_ip";
            this.textBox_ip.Size = new System.Drawing.Size(165, 20);
            this.textBox_ip.TabIndex = 2;
            // 
            // textBox_port
            // 
            this.textBox_port.Location = new System.Drawing.Point(103, 135);
            this.textBox_port.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_port.Name = "textBox_port";
            this.textBox_port.Size = new System.Drawing.Size(165, 20);
            this.textBox_port.TabIndex = 3;
            // 
            // button_connect
            // 
            this.button_connect.Location = new System.Drawing.Point(103, 208);
            this.button_connect.Margin = new System.Windows.Forms.Padding(2);
            this.button_connect.Name = "button_connect";
            this.button_connect.Size = new System.Drawing.Size(60, 23);
            this.button_connect.TabIndex = 4;
            this.button_connect.Text = "connect";
            this.button_connect.UseVisualStyleBackColor = true;
            this.button_connect.Click += new System.EventHandler(this.button_connect_Click);
            // 
            // logs
            // 
            this.logs.Enabled = false;
            this.logs.Location = new System.Drawing.Point(69, 34);
            this.logs.Margin = new System.Windows.Forms.Padding(2);
            this.logs.Name = "logs";
            this.logs.ReadOnly = true;
            this.logs.Size = new System.Drawing.Size(561, 259);
            this.logs.TabIndex = 5;
            this.logs.Text = "";
            this.logs.TextChanged += new System.EventHandler(this.logs_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 312);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Message:";
            // 
            // button_send_if
            // 
            this.button_send_if.Enabled = false;
            this.button_send_if.Location = new System.Drawing.Point(243, 342);
            this.button_send_if.Margin = new System.Windows.Forms.Padding(2);
            this.button_send_if.Name = "button_send_if";
            this.button_send_if.Size = new System.Drawing.Size(191, 26);
            this.button_send_if.TabIndex = 8;
            this.button_send_if.Text = "send";
            this.button_send_if.UseVisualStyleBackColor = true;
            this.button_send_if.Click += new System.EventHandler(this.button_send_if_Click);
            // 
            // logs1
            // 
            this.logs1.Enabled = false;
            this.logs1.Location = new System.Drawing.Point(62, 34);
            this.logs1.Margin = new System.Windows.Forms.Padding(2);
            this.logs1.Name = "logs1";
            this.logs1.ReadOnly = true;
            this.logs1.Size = new System.Drawing.Size(558, 259);
            this.logs1.TabIndex = 9;
            this.logs1.Text = "";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 171);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "username:";
            // 
            // textBox_username
            // 
            this.textBox_username.Location = new System.Drawing.Point(103, 171);
            this.textBox_username.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_username.Name = "textBox_username";
            this.textBox_username.Size = new System.Drawing.Size(165, 20);
            this.textBox_username.TabIndex = 11;
            // 
            // button_disconnect
            // 
            this.button_disconnect.Enabled = false;
            this.button_disconnect.Location = new System.Drawing.Point(198, 208);
            this.button_disconnect.Margin = new System.Windows.Forms.Padding(2);
            this.button_disconnect.Name = "button_disconnect";
            this.button_disconnect.Size = new System.Drawing.Size(70, 23);
            this.button_disconnect.TabIndex = 12;
            this.button_disconnect.Text = "disconnect";
            this.button_disconnect.UseVisualStyleBackColor = true;
            this.button_disconnect.Click += new System.EventHandler(this.button_disconnect_Click);
            // 
            // textBox_if
            // 
            this.textBox_if.Enabled = false;
            this.textBox_if.Location = new System.Drawing.Point(61, 297);
            this.textBox_if.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_if.Name = "textBox_if";
            this.textBox_if.Size = new System.Drawing.Size(559, 41);
            this.textBox_if.TabIndex = 13;
            this.textBox_if.Text = "";
            this.textBox_if.TextChanged += new System.EventHandler(this.textBox_if_TextChanged);
            // 
            // textBox_sps
            // 
            this.textBox_sps.Enabled = false;
            this.textBox_sps.Location = new System.Drawing.Point(69, 297);
            this.textBox_sps.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_sps.Name = "textBox_sps";
            this.textBox_sps.Size = new System.Drawing.Size(558, 41);
            this.textBox_sps.TabIndex = 14;
            this.textBox_sps.Text = "";
            // 
            // button_send_sps
            // 
            this.button_send_sps.Enabled = false;
            this.button_send_sps.Location = new System.Drawing.Point(247, 342);
            this.button_send_sps.Margin = new System.Windows.Forms.Padding(2);
            this.button_send_sps.Name = "button_send_sps";
            this.button_send_sps.Size = new System.Drawing.Size(191, 26);
            this.button_send_sps.TabIndex = 15;
            this.button_send_sps.Text = "send";
            this.button_send_sps.UseVisualStyleBackColor = true;
            this.button_send_sps.Click += new System.EventHandler(this.button_send_sps_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 312);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Message:";
            // 
            // button_disconnect_if
            // 
            this.button_disconnect_if.BackColor = System.Drawing.SystemColors.Control;
            this.button_disconnect_if.Enabled = false;
            this.button_disconnect_if.Location = new System.Drawing.Point(544, 11);
            this.button_disconnect_if.Margin = new System.Windows.Forms.Padding(2);
            this.button_disconnect_if.Name = "button_disconnect_if";
            this.button_disconnect_if.Size = new System.Drawing.Size(76, 19);
            this.button_disconnect_if.TabIndex = 19;
            this.button_disconnect_if.Text = "Unsubscribe";
            this.button_disconnect_if.UseVisualStyleBackColor = false;
            this.button_disconnect_if.Click += new System.EventHandler(this.button_disconnect_if_Click);
            // 
            // button_connect_if
            // 
            this.button_connect_if.BackColor = System.Drawing.SystemColors.Control;
            this.button_connect_if.Enabled = false;
            this.button_connect_if.Location = new System.Drawing.Point(467, 11);
            this.button_connect_if.Margin = new System.Windows.Forms.Padding(2);
            this.button_connect_if.Name = "button_connect_if";
            this.button_connect_if.Size = new System.Drawing.Size(73, 19);
            this.button_connect_if.TabIndex = 20;
            this.button_connect_if.Text = "Subscribe";
            this.button_connect_if.UseVisualStyleBackColor = false;
            this.button_connect_if.Click += new System.EventHandler(this.button_connect_if_Click);
            // 
            // button_disconnect_sps
            // 
            this.button_disconnect_sps.BackColor = System.Drawing.SystemColors.Control;
            this.button_disconnect_sps.Enabled = false;
            this.button_disconnect_sps.Location = new System.Drawing.Point(554, 11);
            this.button_disconnect_sps.Margin = new System.Windows.Forms.Padding(2);
            this.button_disconnect_sps.Name = "button_disconnect_sps";
            this.button_disconnect_sps.Size = new System.Drawing.Size(76, 19);
            this.button_disconnect_sps.TabIndex = 21;
            this.button_disconnect_sps.Text = "Unsubscribe";
            this.button_disconnect_sps.UseVisualStyleBackColor = false;
            this.button_disconnect_sps.Click += new System.EventHandler(this.button_disconnect_sps_Click);
            // 
            // button_connect_sps
            // 
            this.button_connect_sps.BackColor = System.Drawing.SystemColors.Control;
            this.button_connect_sps.Enabled = false;
            this.button_connect_sps.Location = new System.Drawing.Point(485, 11);
            this.button_connect_sps.Margin = new System.Windows.Forms.Padding(2);
            this.button_connect_sps.Name = "button_connect_sps";
            this.button_connect_sps.Size = new System.Drawing.Size(65, 19);
            this.button_connect_sps.TabIndex = 22;
            this.button_connect_sps.Text = "Subscribe";
            this.button_connect_sps.UseVisualStyleBackColor = false;
            this.button_connect_sps.Click += new System.EventHandler(this.button_connect_sps_Click);
            // 
            // logs2
            // 
            this.logs2.Location = new System.Drawing.Point(9, 269);
            this.logs2.Margin = new System.Windows.Forms.Padding(2);
            this.logs2.Name = "logs2";
            this.logs2.ReadOnly = true;
            this.logs2.Size = new System.Drawing.Size(321, 498);
            this.logs2.TabIndex = 23;
            this.logs2.Text = "";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(11, 245);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 13);
            this.label8.TabIndex = 24;
            this.label8.Text = "Status:";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button_disconnect_if);
            this.groupBox1.Controls.Add(this.button_send_if);
            this.groupBox1.Controls.Add(this.textBox_if);
            this.groupBox1.Controls.Add(this.logs1);
            this.groupBox1.Controls.Add(this.button_connect_if);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(367, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(671, 387);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "IF 100";
            this.groupBox1.Visible = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button_send_sps);
            this.groupBox2.Controls.Add(this.textBox_sps);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.logs);
            this.groupBox2.Controls.Add(this.button_connect_sps);
            this.groupBox2.Controls.Add(this.button_disconnect_sps);
            this.groupBox2.Location = new System.Drawing.Point(366, 409);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(672, 387);
            this.groupBox2.TabIndex = 26;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "SPS 101";
            this.groupBox2.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(82, 35);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(224, 42);
            this.label6.TabIndex = 27;
            this.label6.Text = "DISUCORD";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1098, 808);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.logs2);
            this.Controls.Add(this.button_disconnect);
            this.Controls.Add(this.textBox_username);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button_connect);
            this.Controls.Add(this.textBox_port);
            this.Controls.Add(this.textBox_ip);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_ip;
        private System.Windows.Forms.TextBox textBox_port;
        private System.Windows.Forms.Button button_connect;
        private System.Windows.Forms.RichTextBox logs;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_send_if;
        private System.Windows.Forms.RichTextBox logs1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_username;
        private System.Windows.Forms.Button button_disconnect;
        private System.Windows.Forms.RichTextBox textBox_if;
        private System.Windows.Forms.RichTextBox textBox_sps;
        private System.Windows.Forms.Button button_send_sps;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button_disconnect_if;
        private System.Windows.Forms.Button button_connect_if;
        private System.Windows.Forms.Button button_disconnect_sps;
        private System.Windows.Forms.Button button_connect_sps;
        private System.Windows.Forms.RichTextBox logs2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
    }
}

