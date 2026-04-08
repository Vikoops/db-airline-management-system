namespace AccessMenu
{
	partial class AccessListForm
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
			this.button3 = new System.Windows.Forms.Button();
			this.button2 = new System.Windows.Forms.Button();
			this.button1 = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.MenuName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.User = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.ReadA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.WriteA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.EditA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			this.DeleteA = new System.Windows.Forms.DataGridViewCheckBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.SuspendLayout();
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(215, 12);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(97, 34);
			this.button3.TabIndex = 7;
			this.button3.Text = "Удалить";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.Delete);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(112, 12);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(97, 34);
			this.button2.TabIndex = 6;
			this.button2.Text = "Редактировать";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.Edit);
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(12, 12);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(94, 34);
			this.button1.TabIndex = 5;
			this.button1.Text = "Добавить";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Create);
			// 
			// dataGridView1
			// 
			this.dataGridView1.AllowUserToAddRows = false;
			this.dataGridView1.AllowUserToDeleteRows = false;
			this.dataGridView1.AllowUserToResizeColumns = false;
			this.dataGridView1.AllowUserToResizeRows = false;
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.MenuName,
            this.User,
            this.ReadA,
            this.WriteA,
            this.EditA,
            this.DeleteA});
			this.dataGridView1.Location = new System.Drawing.Point(12, 62);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dataGridView1.Size = new System.Drawing.Size(709, 392);
			this.dataGridView1.TabIndex = 8;
			this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
			// 
			// id
			// 
			this.id.HeaderText = "#";
			this.id.Name = "id";
			this.id.ReadOnly = true;
			this.id.Width = 30;
			// 
			// MenuName
			// 
			this.MenuName.HeaderText = "Меню";
			this.MenuName.Name = "MenuName";
			this.MenuName.ReadOnly = true;
			this.MenuName.Width = 150;
			// 
			// User
			// 
			this.User.HeaderText = "Пользователи";
			this.User.Name = "User";
			this.User.ReadOnly = true;
			this.User.Width = 160;
			// 
			// ReadA
			// 
			this.ReadA.HeaderText = "Чтение";
			this.ReadA.Name = "ReadA";
			this.ReadA.ReadOnly = true;
			this.ReadA.Width = 60;
			// 
			// WriteA
			// 
			this.WriteA.HeaderText = "Добавление";
			this.WriteA.Name = "WriteA";
			this.WriteA.ReadOnly = true;
			this.WriteA.Width = 80;
			// 
			// EditA
			// 
			this.EditA.HeaderText = "Редактирование";
			this.EditA.Name = "EditA";
			this.EditA.ReadOnly = true;
			// 
			// DeleteA
			// 
			this.DeleteA.HeaderText = "Удаление";
			this.DeleteA.Name = "DeleteA";
			this.DeleteA.ReadOnly = true;
			this.DeleteA.Width = 126;
			// 
			// AccessListForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(733, 466);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.button1);
			this.MaximumSize = new System.Drawing.Size(749, 505);
			this.MinimumSize = new System.Drawing.Size(749, 505);
			this.Name = "AccessListForm";
			this.Text = "Доступ к меню";
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.DataGridViewTextBoxColumn id;
		private System.Windows.Forms.DataGridViewTextBoxColumn MenuName;
		private System.Windows.Forms.DataGridViewTextBoxColumn User;
		private System.Windows.Forms.DataGridViewCheckBoxColumn ReadA;
		private System.Windows.Forms.DataGridViewCheckBoxColumn WriteA;
		private System.Windows.Forms.DataGridViewCheckBoxColumn EditA;
		private System.Windows.Forms.DataGridViewCheckBoxColumn DeleteA;
	}
}