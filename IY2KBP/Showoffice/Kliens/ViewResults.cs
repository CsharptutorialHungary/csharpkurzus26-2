using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using Event;

namespace Kliens;

public partial class ViewResults : Form
{
    public ViewResults()
    {
        InitializeComponent();
    }

    private void ViewResults_Load(object sender, EventArgs e)
    {
        if (ApplicationState.Current.CompetitionNumber is CompetitionNumber cn)
        {
            dataGridView.DataSource = cn.Sort();
        }    
    }
}
