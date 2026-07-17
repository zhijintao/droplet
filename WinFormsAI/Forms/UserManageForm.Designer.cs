namespace WinFormsAI.Forms;

partial class UserManageForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        dgv = new DataGridView();
        colId = new DataGridViewTextBoxColumn();
        colUserName = new DataGridViewTextBoxColumn();
        colRealName = new DataGridViewTextBoxColumn();
        colRoleName = new DataGridViewTextBoxColumn();
        colPhone = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colLastLogin = new DataGridViewTextBoxColumn();
        panelRight = new Panel();
        grpEdit = new GroupBox();
        lblId = new Label();
        lblIdValue = new Label();
        lblUserName = new Label();
        txtUserName = new TextBox();
        lblRealName = new Label();
        txtRealName = new TextBox();
        lblRole = new Label();
        cmbRole = new ComboBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblRemark = new Label();
        txtRemark = new TextBox();
        chkStatus = new CheckBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnReset = new Button();
        btnDelete = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        panelRight.SuspendLayout();
        grpEdit.SuspendLayout();
        SuspendLayout();
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(35, 40, 60);
        dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgv.BackgroundColor = Color.FromArgb(40, 45, 65);
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(50, 60, 90);
        dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 9F);
        dataGridViewCellStyle2.ForeColor = Color.LightSkyBlue;
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colId, colUserName, colRealName, colRoleName, colPhone, colStatus, colLastLogin });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Window;
        dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 9F);
        dataGridViewCellStyle3.ForeColor = Color.White;
        dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgv.DefaultCellStyle = dataGridViewCellStyle3;
        dgv.Dock = DockStyle.Fill;
        dgv.Location = new Point(0, 0);
        dgv.Margin = new Padding(6, 5, 6, 5);
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersWidth = 72;
        dgv.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(40, 45, 65);
        dgv.RowTemplate.DefaultCellStyle.ForeColor = Color.White;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(1746, 1186);
        dgv.TabIndex = 0;
        dgv.SelectionChanged += dgv_SelectionChanged;
        // 
        // colId
        // 
        colId.DataPropertyName = "Id";
        colId.HeaderText = "ID";
        colId.MinimumWidth = 9;
        colId.Name = "colId";
        colId.ReadOnly = true;
        colId.Width = 50;
        // 
        // colUserName
        // 
        colUserName.DataPropertyName = "UserName";
        colUserName.HeaderText = "用户名";
        colUserName.MinimumWidth = 9;
        colUserName.Name = "colUserName";
        colUserName.ReadOnly = true;
        colUserName.Width = 250;
        // 
        // colRealName
        // 
        colRealName.DataPropertyName = "RealName";
        colRealName.HeaderText = "姓名";
        colRealName.MinimumWidth = 9;
        colRealName.Name = "colRealName";
        colRealName.ReadOnly = true;
        colRealName.Width = 300;
        // 
        // colRoleName
        // 
        colRoleName.DataPropertyName = "RoleName";
        colRoleName.HeaderText = "角色";
        colRoleName.MinimumWidth = 9;
        colRoleName.Name = "colRoleName";
        colRoleName.ReadOnly = true;
        colRoleName.Width = 360;
        // 
        // colPhone
        // 
        colPhone.DataPropertyName = "Phone";
        colPhone.HeaderText = "电话";
        colPhone.MinimumWidth = 9;
        colPhone.Name = "colPhone";
        colPhone.ReadOnly = true;
        colPhone.Width = 300;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "Status";
        colStatus.HeaderText = "状态";
        colStatus.MinimumWidth = 9;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        // 
        // colLastLogin
        // 
        colLastLogin.DataPropertyName = "LastLoginTime";
        colLastLogin.HeaderText = "最后登录";
        colLastLogin.MinimumWidth = 9;
        colLastLogin.Name = "colLastLogin";
        colLastLogin.ReadOnly = true;
        colLastLogin.Width = 250;
        // 
        // panelRight
        // 
        panelRight.BackColor = Color.FromArgb(35, 40, 60);
        panelRight.Controls.Add(grpEdit);
        panelRight.Dock = DockStyle.Right;
        panelRight.Location = new Point(1746, 0);
        panelRight.Margin = new Padding(6, 5, 6, 5);
        panelRight.Name = "panelRight";
        panelRight.Size = new Size(631, 1186);
        panelRight.TabIndex = 1;
        // 
        // grpEdit
        // 
        grpEdit.BackColor = Color.FromArgb(35, 40, 60);
        grpEdit.Controls.Add(lblId);
        grpEdit.Controls.Add(lblIdValue);
        grpEdit.Controls.Add(lblUserName);
        grpEdit.Controls.Add(txtUserName);
        grpEdit.Controls.Add(lblRealName);
        grpEdit.Controls.Add(txtRealName);
        grpEdit.Controls.Add(lblRole);
        grpEdit.Controls.Add(cmbRole);
        grpEdit.Controls.Add(lblPhone);
        grpEdit.Controls.Add(txtPhone);
        grpEdit.Controls.Add(lblEmail);
        grpEdit.Controls.Add(txtEmail);
        grpEdit.Controls.Add(lblRemark);
        grpEdit.Controls.Add(txtRemark);
        grpEdit.Controls.Add(chkStatus);
        grpEdit.Controls.Add(btnAdd);
        grpEdit.Controls.Add(btnUpdate);
        grpEdit.Controls.Add(btnReset);
        grpEdit.Controls.Add(btnDelete);
        grpEdit.Dock = DockStyle.Fill;
        grpEdit.Font = new Font("微软雅黑", 11F, FontStyle.Bold);
        grpEdit.ForeColor = Color.LightSkyBlue;
        grpEdit.Location = new Point(0, 0);
        grpEdit.Margin = new Padding(6, 5, 6, 5);
        grpEdit.Name = "grpEdit";
        grpEdit.Padding = new Padding(28, 25, 28, 25);
        grpEdit.Size = new Size(631, 1186);
        grpEdit.TabIndex = 0;
        grpEdit.TabStop = false;
        grpEdit.Text = "用户编辑";
        // 
        // lblId
        // 
        lblId.AutoSize = true;
        lblId.Font = new Font("微软雅黑", 10.5F);
        lblId.ForeColor = Color.LightGray;
        lblId.Location = new Point(37, 53);
        lblId.Margin = new Padding(6, 0, 6, 0);
        lblId.Name = "lblId";
        lblId.Size = new Size(46, 32);
        lblId.TabIndex = 0;
        lblId.Text = "ID:";
        // 
        // lblIdValue
        // 
        lblIdValue.AutoSize = true;
        lblIdValue.Font = new Font("微软雅黑", 10.5F);
        lblIdValue.ForeColor = Color.LightGray;
        lblIdValue.Location = new Point(130, 53);
        lblIdValue.Margin = new Padding(6, 0, 6, 0);
        lblIdValue.Name = "lblIdValue";
        lblIdValue.Size = new Size(0, 32);
        lblIdValue.TabIndex = 1;
        // 
        // lblUserName
        // 
        lblUserName.AutoSize = true;
        lblUserName.Font = new Font("微软雅黑", 10.5F);
        lblUserName.ForeColor = Color.LightGray;
        lblUserName.Location = new Point(37, 115);
        lblUserName.Margin = new Padding(6, 0, 6, 0);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(95, 32);
        lblUserName.TabIndex = 2;
        lblUserName.Text = "用户名:";
        // 
        // txtUserName
        // 
        txtUserName.BackColor = Color.FromArgb(45, 50, 70);
        txtUserName.BorderStyle = BorderStyle.FixedSingle;
        txtUserName.Font = new Font("微软雅黑", 10.5F);
        txtUserName.ForeColor = Color.White;
        txtUserName.Location = new Point(176, 110);
        txtUserName.Margin = new Padding(6, 5, 6, 5);
        txtUserName.Name = "txtUserName";
        txtUserName.Size = new Size(435, 40);
        txtUserName.TabIndex = 3;
        // 
        // lblRealName
        // 
        lblRealName.AutoSize = true;
        lblRealName.Font = new Font("微软雅黑", 10.5F);
        lblRealName.ForeColor = Color.LightGray;
        lblRealName.Location = new Point(37, 184);
        lblRealName.Margin = new Padding(6, 0, 6, 0);
        lblRealName.Name = "lblRealName";
        lblRealName.Size = new Size(70, 32);
        lblRealName.TabIndex = 4;
        lblRealName.Text = "姓名:";
        // 
        // txtRealName
        // 
        txtRealName.BackColor = Color.FromArgb(45, 50, 70);
        txtRealName.BorderStyle = BorderStyle.FixedSingle;
        txtRealName.Font = new Font("微软雅黑", 10.5F);
        txtRealName.ForeColor = Color.White;
        txtRealName.Location = new Point(176, 180);
        txtRealName.Margin = new Padding(6, 5, 6, 5);
        txtRealName.Name = "txtRealName";
        txtRealName.Size = new Size(435, 40);
        txtRealName.TabIndex = 5;
        // 
        // lblRole
        // 
        lblRole.AutoSize = true;
        lblRole.Font = new Font("微软雅黑", 10.5F);
        lblRole.ForeColor = Color.LightGray;
        lblRole.Location = new Point(37, 254);
        lblRole.Margin = new Padding(6, 0, 6, 0);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(70, 32);
        lblRole.TabIndex = 6;
        lblRole.Text = "角色:";
        // 
        // cmbRole
        // 
        cmbRole.BackColor = Color.FromArgb(45, 50, 70);
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.Font = new Font("微软雅黑", 10.5F);
        cmbRole.ForeColor = Color.White;
        cmbRole.Location = new Point(176, 249);
        cmbRole.Margin = new Padding(6, 5, 6, 5);
        cmbRole.Name = "cmbRole";
        cmbRole.Size = new Size(433, 39);
        cmbRole.TabIndex = 7;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Font = new Font("微软雅黑", 10.5F);
        lblPhone.ForeColor = Color.LightGray;
        lblPhone.Location = new Point(37, 323);
        lblPhone.Margin = new Padding(6, 0, 6, 0);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(70, 32);
        lblPhone.TabIndex = 8;
        lblPhone.Text = "电话:";
        // 
        // txtPhone
        // 
        txtPhone.BackColor = Color.FromArgb(45, 50, 70);
        txtPhone.BorderStyle = BorderStyle.FixedSingle;
        txtPhone.Font = new Font("微软雅黑", 10.5F);
        txtPhone.ForeColor = Color.White;
        txtPhone.Location = new Point(176, 318);
        txtPhone.Margin = new Padding(6, 5, 6, 5);
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(435, 40);
        txtPhone.TabIndex = 9;
        // 
        // lblEmail
        // 
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("微软雅黑", 10.5F);
        lblEmail.ForeColor = Color.LightGray;
        lblEmail.Location = new Point(37, 392);
        lblEmail.Margin = new Padding(6, 0, 6, 0);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(70, 32);
        lblEmail.TabIndex = 10;
        lblEmail.Text = "邮箱:";
        // 
        // txtEmail
        // 
        txtEmail.BackColor = Color.FromArgb(45, 50, 70);
        txtEmail.BorderStyle = BorderStyle.FixedSingle;
        txtEmail.Font = new Font("微软雅黑", 10.5F);
        txtEmail.ForeColor = Color.White;
        txtEmail.Location = new Point(176, 387);
        txtEmail.Margin = new Padding(6, 5, 6, 5);
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(435, 40);
        txtEmail.TabIndex = 11;
        // 
        // lblRemark
        // 
        lblRemark.AutoSize = true;
        lblRemark.Font = new Font("微软雅黑", 10.5F);
        lblRemark.ForeColor = Color.LightGray;
        lblRemark.Location = new Point(37, 461);
        lblRemark.Margin = new Padding(6, 0, 6, 0);
        lblRemark.Name = "lblRemark";
        lblRemark.Size = new Size(70, 32);
        lblRemark.TabIndex = 12;
        lblRemark.Text = "备注:";
        // 
        // txtRemark
        // 
        txtRemark.BackColor = Color.FromArgb(45, 50, 70);
        txtRemark.BorderStyle = BorderStyle.FixedSingle;
        txtRemark.Font = new Font("微软雅黑", 10.5F);
        txtRemark.ForeColor = Color.White;
        txtRemark.Location = new Point(176, 456);
        txtRemark.Margin = new Padding(6, 5, 6, 5);
        txtRemark.Name = "txtRemark";
        txtRemark.Size = new Size(435, 40);
        txtRemark.TabIndex = 13;
        // 
        // chkStatus
        // 
        chkStatus.AutoSize = true;
        chkStatus.BackColor = Color.Transparent;
        chkStatus.Font = new Font("微软雅黑", 10.5F);
        chkStatus.ForeColor = Color.LightGray;
        chkStatus.Location = new Point(176, 524);
        chkStatus.Margin = new Padding(6, 5, 6, 5);
        chkStatus.Name = "chkStatus";
        chkStatus.Size = new Size(90, 36);
        chkStatus.TabIndex = 14;
        chkStatus.Text = "启用";
        chkStatus.UseVisualStyleBackColor = false;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(50, 150, 100);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("微软雅黑", 10.5F);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(37, 585);
        btnAdd.Margin = new Padding(6, 5, 6, 5);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(260, 59);
        btnAdd.TabIndex = 15;
        btnAdd.Text = "新增";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.BackColor = Color.FromArgb(60, 100, 180);
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Font = new Font("微软雅黑", 10.5F);
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(325, 585);
        btnUpdate.Margin = new Padding(6, 5, 6, 5);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(260, 59);
        btnUpdate.TabIndex = 16;
        btnUpdate.Text = "修改";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnReset
        // 
        btnReset.BackColor = Color.FromArgb(180, 150, 50);
        btnReset.FlatStyle = FlatStyle.Flat;
        btnReset.Font = new Font("微软雅黑", 10.5F);
        btnReset.ForeColor = Color.White;
        btnReset.Location = new Point(37, 659);
        btnReset.Margin = new Padding(6, 5, 6, 5);
        btnReset.Name = "btnReset";
        btnReset.Size = new Size(260, 59);
        btnReset.TabIndex = 17;
        btnReset.Text = "重置密码";
        btnReset.UseVisualStyleBackColor = false;
        btnReset.Click += btnReset_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(200, 80, 80);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("微软雅黑", 10.5F);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(325, 659);
        btnDelete.Margin = new Padding(6, 5, 6, 5);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(260, 59);
        btnDelete.TabIndex = 18;
        btnDelete.Text = "删除";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // UserManageForm
        // 
        AutoScaleDimensions = new SizeF(13F, 28F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(30, 35, 50);
        ClientSize = new Size(2377, 1186);
        Controls.Add(dgv);
        Controls.Add(panelRight);
        Margin = new Padding(6, 5, 6, 5);
        Name = "UserManageForm";
        Text = "液滴实验用户管理";
        Load += UserManageForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        panelRight.ResumeLayout(false);
        grpEdit.ResumeLayout(false);
        grpEdit.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.DataGridView dgv;
    private System.Windows.Forms.DataGridViewTextBoxColumn colId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUserName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRealName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRoleName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPhone;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colLastLogin;
    private System.Windows.Forms.Panel panelRight;
    private System.Windows.Forms.GroupBox grpEdit;
    private System.Windows.Forms.Label lblId;
    private System.Windows.Forms.Label lblIdValue;
    private System.Windows.Forms.Label lblUserName;
    private System.Windows.Forms.TextBox txtUserName;
    private System.Windows.Forms.Label lblRealName;
    private System.Windows.Forms.TextBox txtRealName;
    private System.Windows.Forms.Label lblRole;
    private System.Windows.Forms.ComboBox cmbRole;
    private System.Windows.Forms.Label lblPhone;
    private System.Windows.Forms.TextBox txtPhone;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblRemark;
    private System.Windows.Forms.TextBox txtRemark;
    private System.Windows.Forms.CheckBox chkStatus;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnReset;
    private System.Windows.Forms.Button btnDelete;
}