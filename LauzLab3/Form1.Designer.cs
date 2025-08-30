namespace LauzLab3;

partial class Form1 {
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
        if (disposing && (components != null)) {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
        button1 = new System.Windows.Forms.Button();
        label1 = new System.Windows.Forms.Label();
        panel1 = new System.Windows.Forms.Panel();
        password_res = new System.Windows.Forms.Label();
        checkPassword = new System.Windows.Forms.Button();
        userPassword = new System.Windows.Forms.TextBox();
        label2 = new System.Windows.Forms.Label();
        username_placeholder = new System.Windows.Forms.Label();
        username_input = new System.Windows.Forms.TextBox();
        panel2 = new System.Windows.Forms.Panel();
        result = new System.Windows.Forms.Label();
        button5 = new System.Windows.Forms.Button();
        button4 = new System.Windows.Forms.Button();
        button3 = new System.Windows.Forms.Button();
        label4 = new System.Windows.Forms.Label();
        secondNum = new System.Windows.Forms.TextBox();
        firstNum = new System.Windows.Forms.TextBox();
        label3 = new System.Windows.Forms.Label();
        add = new System.Windows.Forms.Button();
        panel1.SuspendLayout();
        panel2.SuspendLayout();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Cursor = System.Windows.Forms.Cursors.Hand;
        button1.Location = new System.Drawing.Point(157, 62);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(96, 26);
        button1.TabIndex = 0;
        button1.Text = "Submit";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click_1;
        // 
        // label1
        // 
        label1.Location = new System.Drawing.Point(23, 33);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(100, 23);
        label1.TabIndex = 1;
        label1.Text = "Enter your name: ";
        // 
        // panel1
        // 
        panel1.BackColor = System.Drawing.Color.LightGray;
        panel1.Controls.Add(password_res);
        panel1.Controls.Add(checkPassword);
        panel1.Controls.Add(userPassword);
        panel1.Controls.Add(label2);
        panel1.Controls.Add(username_placeholder);
        panel1.Controls.Add(username_input);
        panel1.Controls.Add(button1);
        panel1.Controls.Add(label1);
        panel1.Location = new System.Drawing.Point(27, 43);
        panel1.Name = "panel1";
        panel1.Size = new System.Drawing.Size(490, 283);
        panel1.TabIndex = 2;
        // 
        // password_res
        // 
        password_res.Font = new System.Drawing.Font("Lucida Calligraphy", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        password_res.Location = new System.Drawing.Point(114, 193);
        password_res.Name = "password_res";
        password_res.Size = new System.Drawing.Size(193, 24);
        password_res.TabIndex = 7;
        password_res.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // checkPassword
        // 
        checkPassword.Cursor = System.Windows.Forms.Cursors.Hand;
        checkPassword.Location = new System.Drawing.Point(173, 155);
        checkPassword.Name = "checkPassword";
        checkPassword.Size = new System.Drawing.Size(96, 26);
        checkPassword.TabIndex = 6;
        checkPassword.Text = "Check";
        checkPassword.UseVisualStyleBackColor = true;
        checkPassword.Click += checkPassword_Click;
        // 
        // userPassword
        // 
        userPassword.Location = new System.Drawing.Point(146, 126);
        userPassword.Name = "userPassword";
        userPassword.PasswordChar = '*';
        userPassword.Size = new System.Drawing.Size(161, 23);
        userPassword.TabIndex = 5;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(23, 126);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(117, 23);
        label2.TabIndex = 4;
        label2.Text = "Enter your password:";
        // 
        // username_placeholder
        // 
        username_placeholder.Font = new System.Drawing.Font("Lucida Calligraphy", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        username_placeholder.Location = new System.Drawing.Point(97, 91);
        username_placeholder.Name = "username_placeholder";
        username_placeholder.Size = new System.Drawing.Size(193, 24);
        username_placeholder.TabIndex = 3;
        username_placeholder.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // username_input
        // 
        username_input.Location = new System.Drawing.Point(129, 33);
        username_input.Name = "username_input";
        username_input.Size = new System.Drawing.Size(161, 23);
        username_input.TabIndex = 2;
        // 
        // panel2
        // 
        panel2.BackColor = System.Drawing.SystemColors.ButtonShadow;
        panel2.Controls.Add(result);
        panel2.Controls.Add(button5);
        panel2.Controls.Add(button4);
        panel2.Controls.Add(button3);
        panel2.Controls.Add(label4);
        panel2.Controls.Add(secondNum);
        panel2.Controls.Add(firstNum);
        panel2.Controls.Add(label3);
        panel2.Controls.Add(add);
        panel2.Location = new System.Drawing.Point(372, 405);
        panel2.Name = "panel2";
        panel2.Size = new System.Drawing.Size(661, 364);
        panel2.TabIndex = 3;
        // 
        // result
        // 
        result.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        result.Location = new System.Drawing.Point(202, 289);
        result.Name = "result";
        result.Size = new System.Drawing.Size(248, 43);
        result.TabIndex = 14;
        result.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // button5
        // 
        button5.Location = new System.Drawing.Point(425, 246);
        button5.Name = "button5";
        button5.Size = new System.Drawing.Size(75, 23);
        button5.TabIndex = 13;
        button5.Text = "Divide";
        button5.UseVisualStyleBackColor = true;
        button5.Click += button5_Click;
        // 
        // button4
        // 
        button4.Location = new System.Drawing.Point(320, 246);
        button4.Name = "button4";
        button4.Size = new System.Drawing.Size(75, 23);
        button4.TabIndex = 12;
        button4.Text = "Multiply";
        button4.UseVisualStyleBackColor = true;
        button4.Click += button4_Click;
        // 
        // button3
        // 
        button3.Location = new System.Drawing.Point(220, 246);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(75, 23);
        button3.TabIndex = 11;
        button3.Text = "Subtract";
        button3.UseVisualStyleBackColor = true;
        button3.Click += button3_Click;
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(79, 171);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(150, 23);
        label4.TabIndex = 10;
        label4.Text = "Enter Second Number:";
        label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // secondNum
        // 
        secondNum.Location = new System.Drawing.Point(235, 171);
        secondNum.Name = "secondNum";
        secondNum.Size = new System.Drawing.Size(184, 23);
        secondNum.TabIndex = 9;
        // 
        // firstNum
        // 
        firstNum.Location = new System.Drawing.Point(235, 124);
        firstNum.Name = "firstNum";
        firstNum.Size = new System.Drawing.Size(184, 23);
        firstNum.TabIndex = 8;
        // 
        // label3
        // 
        label3.Location = new System.Drawing.Point(79, 124);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(150, 23);
        label3.TabIndex = 4;
        label3.Text = "Enter First Number:";
        label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // add
        // 
        add.Location = new System.Drawing.Point(117, 246);
        add.Name = "add";
        add.Size = new System.Drawing.Size(75, 23);
        add.TabIndex = 5;
        add.Text = "Add";
        add.UseVisualStyleBackColor = true;
        add.Click += add_Click;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(((int)((byte)245)), ((int)((byte)247)), ((int)((byte)250)));
        ClientSize = new System.Drawing.Size(1063, 819);
        Controls.Add(panel2);
        Controls.Add(panel1);
        ForeColor = System.Drawing.Color.FromArgb(((int)((byte)45)), ((int)((byte)52)), ((int)((byte)54)));
        Text = "Lab3";
        panel1.ResumeLayout(false);
        panel1.PerformLayout();
        panel2.ResumeLayout(false);
        panel2.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label result;

    private System.Windows.Forms.TextBox firstNum;
    private System.Windows.Forms.TextBox secondNum;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Button button3;
    private System.Windows.Forms.Button button4;
    private System.Windows.Forms.Button button5;

    private System.Windows.Forms.Panel panel2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Button add;

    private System.Windows.Forms.TextBox userPassword;
    private System.Windows.Forms.Button checkPassword;
    private System.Windows.Forms.Label password_res;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.Label username_placeholder;

    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.TextBox username_input;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.Button button1;

    #endregion
}