using System.Reflection;
using Event;
using Kliens.SubForms;

namespace Kliens;

public partial class ViewStartList : Form
{
    private Competitor? _startListSelected = null;
    public ViewStartList()
    {
        InitializeComponent();
    }

    private void ViewStartList_Load(object sender, EventArgs e)
    {
        if (ApplicationState.Current.CompetitionNumber is CompetitionNumber cn)
        {
            CompetitorGridHelper.Setup(dataGridView, cn);
        }
        
    }

    private void Add_Click(object sender, EventArgs e)
    {
        using AddCompetitor form = new();
        if (form.ShowDialog() == DialogResult.OK)
        {
            dataGridView.DataSource = null;
            if (ApplicationState.Current.CompetitionNumber is CompetitionNumber cn)
            {
                CompetitorGridHelper.Setup(dataGridView, cn);
            }
        }

    }

    private void Delete_Click(object sender, EventArgs e)
    {
        if (_startListSelected == null) return;
        DialogResult res = MessageBox.Show(
            "Biztos törlöd " + _startListSelected.Name.ToString().ToUpper() + " és " + _startListSelected.Horse +
            " startját?", "Biztos?", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (res == DialogResult.Yes)
        {
            if (ApplicationState.Current.CompetitionNumber is CompetitionNumber cn)
            {
                if (cn.Competitors.Remove(_startListSelected))
                {
                    dataGridView.DataSource = cn.Competitors;
                }
            }

        }
        else if (res == DialogResult.No) return;
    }

    private void dataGridView_RowEnter(object sender, DataGridViewCellEventArgs e)
    {
        if (dataGridView.DataSource == null) return;
        if (dataGridView.Rows[e.RowIndex].DataBoundItem is Competitor item)
        {
            _startListSelected = item;
        }
    }

    private void MoveUp_Click(object sender, EventArgs e)
    {
        if (_startListSelected == null) return;
        if (ApplicationState.Current.CompetitionNumber is CompetitionNumber cn)
        {
            int index = 0;
            Competitor selected = _startListSelected;

            for (int i = 0; i < cn.Competitors.Count(); i++)
            {
                if (cn.Competitors[i] == selected)
                {
                    index = i; break;
                }
            }

            if (index == 0)
            {
                MessageBox.Show("Nem lehet fentebb mozgatni.", "Mozgatás", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            dataGridView.DataSource = null;
            cn.Competitors.Remove(selected);
            cn.Competitors.Insert(index - 1, selected);
            index--;
            dataGridView.DataSource = cn.Competitors;
            dataGridView.ClearSelection();
            dataGridView.Rows[index].Cells[2].Selected = true;
            _startListSelected = selected;
        }
    }

    private void MoveDown_Click(object sender, EventArgs e)
    {
        if (_startListSelected == null) return;
        if (ApplicationState.Current.CompetitionNumber is CompetitionNumber cn)
        {
            Competitor selected = _startListSelected;
            int index = 0;

            for (int i = 0; i < cn.Competitors.Count(); i++)
            {
                if (cn.Competitors[i] == selected)
                {
                    index = i; break;
                }
            }

            if (index == cn.Competitors.Count - 1)
            {
                MessageBox.Show("Nem lehet lentebb mozgatni.", "Mozgatás", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            dataGridView.DataSource = null;
            cn.Competitors.Remove(selected);
            cn.Competitors.Insert(index + 1, selected);
            index++;
            dataGridView.DataSource = cn.Competitors;
            dataGridView.ClearSelection();
            dataGridView.Rows[index].Cells[2].Selected = true;
            _startListSelected = selected;
        }
    }
}
