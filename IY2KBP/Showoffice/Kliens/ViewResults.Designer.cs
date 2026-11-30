namespace Kliens;

partial class ViewResults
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
        components = new System.ComponentModel.Container();
        dataGridView = new DataGridView();
        placementDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        verificationNumberDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        nameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        startNumberDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        horseDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        associationDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        categoryDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        ageGroupDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        resultDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
        competitorBindingSource = new BindingSource(components);
        ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
        ((System.ComponentModel.ISupportInitialize)competitorBindingSource).BeginInit();
        SuspendLayout();
        // 
        // dataGridView
        // 
        dataGridView.AutoGenerateColumns = false;
        dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView.Columns.AddRange(new DataGridViewColumn[] { placementDataGridViewTextBoxColumn, verificationNumberDataGridViewTextBoxColumn, nameDataGridViewTextBoxColumn, startNumberDataGridViewTextBoxColumn, horseDataGridViewTextBoxColumn, associationDataGridViewTextBoxColumn, categoryDataGridViewTextBoxColumn, ageGroupDataGridViewTextBoxColumn, resultDataGridViewTextBoxColumn });
        dataGridView.DataSource = competitorBindingSource;
        dataGridView.Dock = DockStyle.Fill;
        dataGridView.Location = new Point(0, 0);
        dataGridView.Name = "dataGridView";
        dataGridView.Size = new Size(800, 450);
        dataGridView.TabIndex = 0;
        // 
        // placementDataGridViewTextBoxColumn
        // 
        placementDataGridViewTextBoxColumn.DataPropertyName = "Placement";
        placementDataGridViewTextBoxColumn.HeaderText = "Helyezés";
        placementDataGridViewTextBoxColumn.Name = "placementDataGridViewTextBoxColumn";
        // 
        // verificationNumberDataGridViewTextBoxColumn
        // 
        verificationNumberDataGridViewTextBoxColumn.DataPropertyName = "VerificationNumber";
        verificationNumberDataGridViewTextBoxColumn.HeaderText = "Ig. szám";
        verificationNumberDataGridViewTextBoxColumn.Name = "verificationNumberDataGridViewTextBoxColumn";
        // 
        // nameDataGridViewTextBoxColumn
        // 
        nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
        nameDataGridViewTextBoxColumn.HeaderText = "Név";
        nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
        // 
        // startNumberDataGridViewTextBoxColumn
        // 
        startNumberDataGridViewTextBoxColumn.DataPropertyName = "StartNumber";
        startNumberDataGridViewTextBoxColumn.HeaderText = "Start szám";
        startNumberDataGridViewTextBoxColumn.Name = "startNumberDataGridViewTextBoxColumn";
        // 
        // horseDataGridViewTextBoxColumn
        // 
        horseDataGridViewTextBoxColumn.DataPropertyName = "Horse";
        horseDataGridViewTextBoxColumn.HeaderText = "Ló";
        horseDataGridViewTextBoxColumn.Name = "horseDataGridViewTextBoxColumn";
        // 
        // associationDataGridViewTextBoxColumn
        // 
        associationDataGridViewTextBoxColumn.DataPropertyName = "Association";
        associationDataGridViewTextBoxColumn.HeaderText = "Egyesület";
        associationDataGridViewTextBoxColumn.Name = "associationDataGridViewTextBoxColumn";
        // 
        // categoryDataGridViewTextBoxColumn
        // 
        categoryDataGridViewTextBoxColumn.DataPropertyName = "Category";
        categoryDataGridViewTextBoxColumn.HeaderText = "Kategória";
        categoryDataGridViewTextBoxColumn.Name = "categoryDataGridViewTextBoxColumn";
        // 
        // ageGroupDataGridViewTextBoxColumn
        // 
        ageGroupDataGridViewTextBoxColumn.DataPropertyName = "AgeGroup";
        ageGroupDataGridViewTextBoxColumn.HeaderText = "Korcsoport";
        ageGroupDataGridViewTextBoxColumn.Name = "ageGroupDataGridViewTextBoxColumn";
        // 
        // resultDataGridViewTextBoxColumn
        // 
        resultDataGridViewTextBoxColumn.DataPropertyName = "Result";
        resultDataGridViewTextBoxColumn.HeaderText = "Result";
        resultDataGridViewTextBoxColumn.Name = "resultDataGridViewTextBoxColumn";
        // 
        // competitorBindingSource
        // 
        competitorBindingSource.DataSource = typeof(Event.Competitor);
        // 
        // ViewResults
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(dataGridView);
        Name = "ViewResults";
        Text = "Eredmények megtekintése";
        Load += ViewResults_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
        ((System.ComponentModel.ISupportInitialize)competitorBindingSource).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private DataGridView dataGridView;
    private DataGridViewTextBoxColumn placementDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn verificationNumberDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn startNumberDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn horseDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn associationDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn categoryDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn ageGroupDataGridViewTextBoxColumn;
    private DataGridViewTextBoxColumn resultDataGridViewTextBoxColumn;
    private BindingSource competitorBindingSource;
}