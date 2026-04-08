namespace AirlinersMenu
{
	partial class AirlinersListForm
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
			this.CheckDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Place = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.CDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Document = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.TypeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			this.SuspendLayout();
			// 
			// button3
			// 
			this.button3.Location = new System.Drawing.Point(215, 12);
			this.button3.Name = "button3";
			this.button3.Size = new System.Drawing.Size(97, 34);
			this.button3.TabIndex = 15;
			this.button3.Text = "Удалить";
			this.button3.UseVisualStyleBackColor = true;
			this.button3.Click += new System.EventHandler(this.Delete);
			// 
			// button2
			// 
			this.button2.Location = new System.Drawing.Point(112, 12);
			this.button2.Name = "button2";
			this.button2.Size = new System.Drawing.Size(97, 34);
			this.button2.TabIndex = 14;
			this.button2.Text = "Редактировать";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new System.EventHandler(this.Edit);
			// 
			// button1
			// 
			this.button1.Location = new System.Drawing.Point(12, 12);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(94, 34);
			this.button1.TabIndex = 13;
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
            this.TypeName,
            this.Document,
            this.CDate,
            this.Place,
            this.CheckDate});
			this.dataGridView1.Location = new System.Drawing.Point(12, 52);
			this.dataGridView1.MultiSelect = false;
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dataGridView1.Size = new System.Drawing.Size(866, 386);
			this.dataGridView1.TabIndex = 16;
			// 
			// CheckDate
			// 
			this.CheckDate.Frozen = true;
			this.CheckDate.HeaderText = "Последний тех. осмотр";
			this.CheckDate.Name = "CheckDate";
			this.CheckDate.ReadOnly = true;
			this.CheckDate.Width = 135;
			// 
			// Place
			// 
			this.Place.Frozen = true;
			this.Place.HeaderText = "Текущий город";
			this.Place.Name = "Place";
			this.Place.ReadOnly = true;
			this.Place.Width = 130;
			// 
			// CDate
			// 
			this.CDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.CDate.Frozen = true;
			this.CDate.HeaderText = "Дата";
			this.CDate.Name = "CDate";
			this.CDate.ReadOnly = true;
			// 
			// Document
			// 
			this.Document.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.Document.Frozen = true;
			this.Document.HeaderText = "Аэропорт";
			this.Document.Name = "Document";
			this.Document.ReadOnly = true;
			this.Document.Width = 230;
			// 
			// TypeName
			// 
			this.TypeName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
			this.TypeName.Frozen = true;
			this.TypeName.HeaderText = "Тип";
			this.TypeName.Name = "TypeName";
			this.TypeName.ReadOnly = true;
			this.TypeName.Width = 150;
			// 
			// id
			// 
			this.id.Frozen = true;
			this.id.HeaderText = "#";
			this.id.Name = "id";
			this.id.ReadOnly = true;
			// 
			// AirlinersListForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(890, 450);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.button3);
			this.Controls.Add(this.button2);
			this.Controls.Add(this.button1);
			this.Name = "AirlinersListForm";
			this.Text = "Самолеты";
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Button button3;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.DataGridViewTextBoxColumn id;
		private System.Windows.Forms.DataGridViewTextBoxColumn TypeName;
		private System.Windows.Forms.DataGridViewTextBoxColumn Document;
		private System.Windows.Forms.DataGridViewTextBoxColumn CDate;
		private System.Windows.Forms.DataGridViewTextBoxColumn Place;
		private System.Windows.Forms.DataGridViewTextBoxColumn CheckDate;
	}
}