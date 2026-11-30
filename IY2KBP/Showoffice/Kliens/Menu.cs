using System.Xml;
using System.Xml.Linq;

using Event;

using Kliens.SubForms;

namespace Kliens;

public partial class Menu : Form
{
    public Menu()
    {
        InitializeComponent();
    }
    private void ViewStartlist_Click(object sender, EventArgs e)
    {
        using ViewStartList form = new();
        form.ShowDialog();
    }
    private void CreateEvent_Click(object sender, EventArgs e)
    {
        using CreateEvent form = new();
        if (form.ShowDialog() == DialogResult.OK)
        {
            if (ApplicationState.Current.CompetitionNumber != null)
            {
                ViewStartlist.Enabled = true;
                ViewResults.Enabled = true;
                ExportResults.Enabled = true;
                SaveEvent.Enabled = true;
            }
        }
    }

    private void ViewResults_Click(object sender, EventArgs e)
    {
        using ViewResults form = new();
        form.ShowDialog();
    }

    private void SaveEvent_Click(object sender, EventArgs e)
    {
        if (saveFileDialog.ShowDialog() == DialogResult.Cancel) return;
        ApplicationState.Current.Filepath = saveFileDialog.FileName;
        Save();
    }

    private void OpenEvent_Click(object sender, EventArgs e)
    {
        if (ApplicationState.Current.CompetitionNumber is CompetitionNumber cn)
        {
            DialogResult dialog = MessageBox.Show("Jelenegleg megvan nyitva egy verseny.\nSzeretnéd menteni?", "Mentés?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (dialog == DialogResult.Cancel) return;
            if (dialog == DialogResult.Yes)
            {
                if (ApplicationState.Current.Filepath == string.Empty)
                {
                    if (saveFileDialog.ShowDialog() == DialogResult.Cancel) return;
                    ApplicationState.Current.Filepath = saveFileDialog.FileName;
                    Save();
                }
                Save();
                if (openFileDialog.ShowDialog() == DialogResult.Cancel) return;
                string filepath = openFileDialog.FileName;
                try
                {
                    XDocument doc = XDocument.Load(filepath);
                    XElement? root = doc.Element("compNumber");
                    if (root is null)
                    {
                        MessageBox.Show("A fájl nem a várt formátumot követi.", "XML formátum hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    List<XAttribute> rootAttributes = root.Attributes().ToList();
                }
                catch (XmlException)
                {
                    MessageBox.Show("A fájl nem érvényes XML fájl.");
                }
                

            }
            if (dialog == DialogResult.No)
            {
                
            }
        }

        
    }

    private void Save()
    {
        if (File.Exists(ApplicationState.Current.Filepath)) File.Delete(ApplicationState.Current.Filepath);

        if (ApplicationState.Current.CompetitionNumber is CompetitionNumber cn)
        {
            cn.CreateXmlFromSelf().Save(ApplicationState.Current.Filepath);
        }
    }
}
