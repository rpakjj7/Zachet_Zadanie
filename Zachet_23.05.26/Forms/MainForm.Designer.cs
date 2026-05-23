namespace Zachet_23._05._26
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gridViewOfNotes = new DataGridView();
            addButton = new Button();
            changeButton = new Button();
            ButtonOfDelete = new Button();
            DeleteAllButton = new Button();
            buttonOfUpdate = new Button();
            AddFilebutton = new Button();
            ((System.ComponentModel.ISupportInitialize)gridViewOfNotes).BeginInit();
            SuspendLayout();
            // 
            // gridViewOfNotes
            // 
            gridViewOfNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridViewOfNotes.Location = new Point(-1, 0);
            gridViewOfNotes.Name = "gridViewOfNotes";
            gridViewOfNotes.ReadOnly = true;
            gridViewOfNotes.RowHeadersWidth = 62;
            gridViewOfNotes.Size = new Size(998, 410);
            gridViewOfNotes.TabIndex = 0;
            // 
            // addButton
            // 
            addButton.Location = new Point(-1, 451);
            addButton.Name = "addButton";
            addButton.Size = new Size(148, 78);
            addButton.TabIndex = 1;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // changeButton
            // 
            changeButton.Location = new Point(153, 451);
            changeButton.Name = "changeButton";
            changeButton.Size = new Size(170, 78);
            changeButton.TabIndex = 2;
            changeButton.Text = "Редактировать";
            changeButton.UseVisualStyleBackColor = true;
            // 
            // ButtonOfDelete
            // 
            ButtonOfDelete.Location = new Point(329, 451);
            ButtonOfDelete.Name = "ButtonOfDelete";
            ButtonOfDelete.Size = new Size(158, 78);
            ButtonOfDelete.TabIndex = 3;
            ButtonOfDelete.Text = "Удалить";
            ButtonOfDelete.UseVisualStyleBackColor = true;
            // 
            // DeleteAllButton
            // 
            DeleteAllButton.Location = new Point(493, 451);
            DeleteAllButton.Name = "DeleteAllButton";
            DeleteAllButton.Size = new Size(146, 78);
            DeleteAllButton.TabIndex = 4;
            DeleteAllButton.Text = "Удалить выполненное";
            DeleteAllButton.UseVisualStyleBackColor = true;
            // 
            // buttonOfUpdate
            // 
            buttonOfUpdate.Location = new Point(645, 451);
            buttonOfUpdate.Name = "buttonOfUpdate";
            buttonOfUpdate.Size = new Size(147, 78);
            buttonOfUpdate.TabIndex = 5;
            buttonOfUpdate.Text = "Обновить список";
            buttonOfUpdate.UseVisualStyleBackColor = true;
            // 
            // AddFilebutton
            // 
            AddFilebutton.Location = new Point(798, 451);
            AddFilebutton.Name = "AddFilebutton";
            AddFilebutton.Size = new Size(147, 78);
            AddFilebutton.TabIndex = 6;
            AddFilebutton.Text = "Загрузить из файла";
            AddFilebutton.UseVisualStyleBackColor = true;
            AddFilebutton.Click += AddFilebutton_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(999, 541);
            Controls.Add(AddFilebutton);
            Controls.Add(buttonOfUpdate);
            Controls.Add(DeleteAllButton);
            Controls.Add(ButtonOfDelete);
            Controls.Add(changeButton);
            Controls.Add(addButton);
            Controls.Add(gridViewOfNotes);
            Name = "MainForm";
            Text = "Менеджер заметок";
            ((System.ComponentModel.ISupportInitialize)gridViewOfNotes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView gridViewOfNotes;
        private Button addButton;
        private Button changeButton;
        private Button ButtonOfDelete;
        private Button DeleteAllButton;
        private Button buttonOfUpdate;
        private Button AddFilebutton;
    }
}
